using Microsoft.EntityFrameworkCore;
using RepairDesk.Application.Abstractions;
using RepairDesk.Application.Dto;
using RepairDesk.Domain.WorkOrders;
using RepairDesk.Infrastructure.EF;

namespace RepairDesk.Infrastructure.Repositories;

public sealed class WorkOrderRepository : IWorkOrderRepository
{
    private readonly RepairDeskDbContext _db;
    public WorkOrderRepository(RepairDeskDbContext db) => _db = db;

    public Task<WorkOrder?> GetAsync(Guid id, CancellationToken ct = default) =>
        _db.WorkOrders.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<WorkOrder>> ListAsync(CancellationToken ct = default) =>
        _db.WorkOrders.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public Task AddAsync(WorkOrder entity, CancellationToken ct = default) =>
        _db.WorkOrders.AddAsync(entity, ct).AsTask();

    public void Remove(WorkOrder entity) => _db.WorkOrders.Remove(entity);

    public Task<WorkOrder?> GetFullAsync(Guid id, CancellationToken ct = default)
    {
        // Owned collections (Items/Assignments) tulevad automaatselt, kui tracking on sees; siin jätame tracking ON
        return _db.WorkOrders.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<List<WorkOrder>> SearchAsync(WorkOrderSearchCriteria c, CancellationToken ct = default)
    {
        var q = _db.WorkOrders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(c.Text))
        {
            var t = c.Text.Trim();
            q = q.Where(x => x.Number.Contains(t) || x.Title.Contains(t) || x.Description.Contains(t));
        }

        if (c.Status.HasValue)
            q = q.Where(x => x.Status == c.Status.Value);

        if (c.CustomerId.HasValue)
            q = q.Where(x => x.CustomerId == c.CustomerId.Value);

        if (c.From.HasValue)
            q = q.Where(x => x.CreatedAt >= c.From.Value);

        if (c.To.HasValue)
            q = q.Where(x => x.CreatedAt <= c.To.Value);

        return await q.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }
}
