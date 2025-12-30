using Microsoft.EntityFrameworkCore;
using RepairDesk.Application.Abstractions;
using RepairDesk.Domain.Assets;
using RepairDesk.Infrastructure.EF;

namespace RepairDesk.Infrastructure.Repositories;

public sealed class AssetRepository : IAssetRepository
{
    private readonly RepairDeskDbContext _db;
    public AssetRepository(RepairDeskDbContext db) => _db = db;

    public Task<Asset?> GetAsync(Guid id, CancellationToken ct = default) =>
        _db.Assets.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Asset>> ListAsync(CancellationToken ct = default) =>
        _db.Assets.AsNoTracking().OrderBy(x => x.AssetTag).ToListAsync(ct);

    public Task AddAsync(Asset entity, CancellationToken ct = default) =>
        _db.Assets.AddAsync(entity, ct).AsTask();

    public void Remove(Asset entity) => _db.Assets.Remove(entity);

    public async Task<List<Asset>> SearchAsync(string? text, string? type, CancellationToken ct = default)
    {
        var q = _db.Assets.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(text))
        {
            var t = text.Trim();
            q = q.Where(a => a.AssetTag.Contains(t) || a.DisplayName.Contains(t));
        }

        if (!string.IsNullOrWhiteSpace(type))
        {
            q = type switch
            {
                "Laptop" => q.Where(a => a is LaptopAsset),
                "Vehicle" => q.Where(a => a is VehicleAsset),
                _ => q
            };
        }

        return await q.OrderBy(a => a.AssetTag).ToListAsync(ct);
    }
}
