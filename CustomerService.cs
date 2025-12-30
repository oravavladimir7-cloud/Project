using RepairDesk.Application.Abstractions;
using RepairDesk.Application.Dto;
using RepairDesk.Domain.Common;
using RepairDesk.Domain.Customers;

namespace RepairDesk.Application.UseCases;

public sealed class CustomerService
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _uow;

    public CustomerService(ICustomerRepository customers, IUnitOfWork uow)
    {
        _customers = customers;
        _uow = uow;
    }

    public async Task<List<CustomerDto>> ListAsync(CancellationToken ct = default)
    {
        var list = await _customers.ListAsync(ct);
        return list.Select(x => new CustomerDto(x.Id, x.Name, x.Email)).ToList();
    }

    public async Task<Guid> CreateAsync(string name, string email, CancellationToken ct = default)
    {
        var exists = await _customers.FindByEmailAsync(email, ct);
        if (exists is not null) throw new DomainException("Email on juba kasutusel.");

        var c = new Customer(name, email);
        await _customers.AddAsync(c, ct);
        await _uow.SaveChangesAsync(ct);
        return c.Id;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var c = await _customers.GetAsync(id, ct) ?? throw new DomainException("Klienti ei leitud.");
        _customers.Remove(c);
        await _uow.SaveChangesAsync(ct);
    }
}
