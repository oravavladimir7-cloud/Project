using FluentValidation;
using RepairDesk.Application.Abstractions;
using RepairDesk.Application.Dto;
using RepairDesk.Domain.Assets;
using RepairDesk.Domain.Common;

namespace RepairDesk.Application.UseCases;

public sealed class AssetService
{
    private readonly IAssetRepository _assets;
    private readonly IUnitOfWork _uow;
    private readonly IValidator<AssetEditDto> _validator;

    public AssetService(IAssetRepository assets, IUnitOfWork uow, IValidator<AssetEditDto> validator)
    {
        _assets = assets;
        _uow = uow;
        _validator = validator;
    }

    public async Task<List<AssetListItemDto>> SearchAsync(string? text, string? type, CancellationToken ct = default)
    {
        var list = await _assets.SearchAsync(text, type, ct);
        return list.Select(a => new AssetListItemDto(a.Id, a.AssetTag, a.DisplayName, a.GetType().Name)).ToList();
    }

    public async Task<AssetEditDto?> GetForEditAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _assets.GetAsync(id, ct);
        if (a is null) return null;

        return a switch
        {
            LaptopAsset l => new AssetEditDto(l.Id, "Laptop", l.AssetTag, l.DisplayName, l.SerialNumber, null),
            VehicleAsset v => new AssetEditDto(v.Id, "Vehicle", v.AssetTag, v.DisplayName, null, v.Vin),
            _ => new AssetEditDto(a.Id, a.GetType().Name, a.AssetTag, a.DisplayName, null, null)
        };
    }

    public async Task<Guid> SaveAsync(AssetEditDto dto, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(dto, ct);

        if (dto.Id is null)
        {
            Asset created = dto.Type switch
            {
                "Laptop" => new LaptopAsset(dto.AssetTag, dto.DisplayName, dto.SerialNumber!),
                "Vehicle" => new VehicleAsset(dto.AssetTag, dto.DisplayName, dto.Vin!),
                _ => throw new DomainException("Tundmatu asset type.")
            };
            await _assets.AddAsync(created, ct);
            await _uow.SaveChangesAsync(ct);
            return created.Id;
        }

        var existing = await _assets.GetAsync(dto.Id.Value, ct) ?? throw new DomainException("Assetit ei leitud.");
        // Lihtsustus: type muutmist ei luba MVP-s
        existing.UpdateCommon(dto.AssetTag, dto.DisplayName);
        switch (existing)
        {
            case LaptopAsset l: l.UpdateSerial(dto.SerialNumber!); break;
            case VehicleAsset v: v.UpdateVin(dto.Vin!); break;
        }
        await _uow.SaveChangesAsync(ct);
        return existing.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var a = await _assets.GetAsync(id, ct) ?? throw new DomainException("Assetit ei leitud.");
        _assets.Remove(a);
        await _uow.SaveChangesAsync(ct);
    }
}
