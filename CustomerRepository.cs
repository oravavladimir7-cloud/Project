using Microsoft.EntityFrameworkCore;
using RepairDesk.Application.Abstractions;
using RepairDesk.Domain.Customers;
using RepairDesk.Infrastructure.EF;

namespace RepairDesk.Infrastructure.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly RepairDeskDbContext _db;
    public CustomerRepository(RepairDeskDbContext db) => _db = db;

    public Task<Customer?> GetAsync(Guid id, CancellationToken ct = default) =>
        _db.Customers.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Customer>> ListAsync(CancellationToken ct = default) =>
        _db.Customers.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);

    public Task AddAsync(Customer entity, CancellationToken ct = default) =>
        _db.Customers.AddAsync(entity, ct).AsTask();

    public void Remove(Customer entity) => _db.Customers.Remove(entity);

    public Task<Customer?> FindByEmailAsync(string email, CancellationToken ct = default) =>
        _db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);
}
