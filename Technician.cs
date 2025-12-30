using RepairDesk.Domain.Common;

namespace RepairDesk.Domain.WorkOrders;

// Lihtne entiteet (mitte aggregate root) N-N seose jaoks
public sealed class Technician
{
    private Technician() { } // EF

    public Technician(string fullName)
    {
        Id = Guid.NewGuid();
        FullName = Common.Guard.NotEmpty(fullName, nameof(FullName));
    }

    public Guid Id { get; private set; }
    public string FullName { get; private set; } = null!;
}
