using RepairDesk.Domain.Assets;

namespace RepairDesk.Application.Abstractions;

public interface IAssetRepository : IRepository<Asset>
{
    Task<List<Asset>> SearchAsync(string? text, string? type, CancellationToken ct = default);
}
