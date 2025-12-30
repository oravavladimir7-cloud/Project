using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Application.Abstractions;

public interface IWorkOrderRepository : IRepository<WorkOrder>
{
    Task<WorkOrder?> GetFullAsync(Guid id, CancellationToken ct = default);
    Task<List<WorkOrder>> SearchAsync(WorkOrderSearchCriteria criteria, CancellationToken ct = default);
}
