using RepairDesk.Application.Abstractions;
using RepairDesk.Infrastructure.EF;

namespace RepairDesk.Infrastructure.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly RepairDeskDbContext _db;
    public UnitOfWork(RepairDeskDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
