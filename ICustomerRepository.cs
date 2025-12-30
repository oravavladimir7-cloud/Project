using RepairDesk.Domain.Customers;

namespace RepairDesk.Application.Abstractions;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> FindByEmailAsync(string email, CancellationToken ct = default);
}
