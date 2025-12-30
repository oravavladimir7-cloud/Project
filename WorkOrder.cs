using RepairDesk.Domain.Common;
using RepairDesk.Domain.Customers;

namespace RepairDesk.Domain.WorkOrders;

public sealed class WorkOrder : AggregateRoot
{
    private readonly List<WorkOrderItem> _items = new();
    private readonly List<WorkOrderAssignment> _assignments = new();

    private WorkOrder() { } // EF

    public WorkOrder(string number, Guid customerId, string title, string description)
    {
        Number = Guard.NotEmpty(number, nameof(Number));
        CustomerId = customerId;
        Title = Guard.NotEmpty(title, nameof(Title));
        Description = Guard.NotEmpty(description, nameof(Description));
        Status = WorkOrderStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Number { get; private set; } = null!; // unikaalne
    public Guid CustomerId { get; private set; }
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public WorkOrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public IReadOnlyCollection<WorkOrderItem> Items => _items;
    public IReadOnlyCollection<WorkOrderAssignment> Assignments => _assignments;

    public void UpdateBasics(string number, string title, string description)
    {
        Guard.Against(Status != WorkOrderStatus.Draft, "Muuta saab ainult Draft staatuses töid.");
        Number = Guard.NotEmpty(number, nameof(Number));
        Title = Guard.NotEmpty(title, nameof(Title));
        Description = Guard.NotEmpty(description, nameof(Description));
    }

    public void AddItem(Guid assetId, string note)
    {
        Guard.Against(Status != WorkOrderStatus.Draft, "Items saab lisada ainult Draft staatuses.");
        _items.Add(new WorkOrderItem(assetId, note));
    }

    public void RemoveItem(Guid itemId)
    {
        Guard.Against(Status != WorkOrderStatus.Draft, "Items saab eemaldada ainult Draft staatuses.");
        var item = _items.SingleOrDefault(x => x.Id == itemId);
        Guard.Against(item is null, "Itemi ei leitud.");
        _items.Remove(item!);
    }

    public void AssignTechnician(Guid technicianId)
    {
        Guard.Against(Status == WorkOrderStatus.Done || Status == WorkOrderStatus.Cancelled, "Lõpetatud/tühistatud tööd ei saa muuta.");
        if (_assignments.Any(a => a.TechnicianId == technicianId)) return;
        _assignments.Add(new WorkOrderAssignment(technicianId));
    }

    public void UnassignTechnician(Guid technicianId)
    {
        Guard.Against(Status == WorkOrderStatus.Done || Status == WorkOrderStatus.Cancelled, "Lõpetatud/tühistatud tööd ei saa muuta.");
        _assignments.RemoveAll(a => a.TechnicianId == technicianId);
    }

    // Workflow / staatuseloogika
    public void Submit()
    {
        Guard.Against(Status != WorkOrderStatus.Draft, "Submit on lubatud ainult Draft -> Submitted.");
        Guard.Against(_items.Count == 0, "Enne Submit'i lisa vähemalt 1 asset.");
        Status = WorkOrderStatus.Submitted;
    }

    public void Start()
    {
        Guard.Against(Status != WorkOrderStatus.Submitted, "Start on lubatud ainult Submitted -> InProgress.");
        Guard.Against(_assignments.Count == 0, "Enne Start'i määra vähemalt 1 tehnik.");
        Status = WorkOrderStatus.InProgress;
    }

    public void Complete()
    {
        Guard.Against(Status != WorkOrderStatus.InProgress, "Complete on lubatud ainult InProgress -> Done.");
        Status = WorkOrderStatus.Done;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel(string reason)
    {
        Guard.Against(Status == WorkOrderStatus.Done, "Done tööd ei saa tühistada.");
        Guard.Against(string.IsNullOrWhiteSpace(reason), "Tühistamise põhjus on kohustuslik.");
        Status = WorkOrderStatus.Cancelled;
    }
}

public sealed class WorkOrderItem
{
    private WorkOrderItem() { } // EF

    public WorkOrderItem(Guid assetId, string note)
    {
        Id = Guid.NewGuid();
        AssetId = assetId;
        Note = Common.Guard.NotEmpty(note, nameof(Note));
    }

    public Guid Id { get; private set; }
    public Guid AssetId { get; private set; }
    public string Note { get; private set; } = null!;
}

public sealed class WorkOrderAssignment
{
    private WorkOrderAssignment() { } // EF

    public WorkOrderAssignment(Guid technicianId)
    {
        Id = Guid.NewGuid();
        TechnicianId = technicianId;
    }

    public Guid Id { get; private set; }
    public Guid TechnicianId { get; private set; }
}
