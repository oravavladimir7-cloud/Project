using RepairDesk.Domain.Common;

namespace RepairDesk.Domain.Customers;

public sealed class Customer : AggregateRoot
{
    private Customer() { } // EF

    public Customer(string name, string email)
    {
        Name = Guard.NotEmpty(name, nameof(Name));
        Email = Guard.NotEmpty(email, nameof(Email));
    }

    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;

    public void Rename(string name) => Name = Guard.NotEmpty(name, nameof(Name));

    public void ChangeEmail(string email) => Email = Guard.NotEmpty(email, nameof(Email));
}
