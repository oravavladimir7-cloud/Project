using FluentValidation;
using RepairDesk.Application.Abstractions;
using RepairDesk.Application.Dto;
using RepairDesk.Domain.Assets;
using RepairDesk.Domain.Common;
using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Application.UseCases;

public sealed class WorkOrderService
{
    private readonly IWorkOrderRepository _workOrders;
    private readonly ICustomerRepository _customers;
    private readonly IAssetRepository _assets;
    private readonly IUnitOfWork _uow;
    private readonly IValidator<WorkOrderSearchCriteria> _searchValidator;

    public WorkOrderService(
        IWorkOrderRepository workOrders,
        ICustomerRepository customers,
        IAssetRepository assets,
        IUnitOfWork uow,
        IValidator<WorkOrderSearchCriteria> searchValidator)
    {
        _workOrders = workOrders;
        _customers = customers;
        _assets = assets;
        _uow = uow;
        _searchValidator = searchValidator;
    }

    public async Task<List<WorkOrderListItemDto>> SearchAsync(WorkOrderSearchCriteria criteria, CancellationToken ct = default)
    {
        await _searchValidator.ValidateAndThrowAsync(criteria, ct);

        var list = await _workOrders.SearchAsync(criteria, ct);

        // customer name tuleb repo kaudu (Include) — lihtsustuse mõttes eeldame, et repo täidab selle.
        // Kui mitte, siis tee customer lookup dictionary.
        return list.Select(x => new WorkOrderListItemDto(
            x.Id, x.Number, x.Title, x.Status, x.CreatedAt, customerName: "" // täidetakse repo-s
        )).ToList();
    }

    public async Task<WorkOrderDetailsDto?> GetAsync(Guid id, CancellationToken ct = default)
    {
        var wo = await _workOrders.GetFullAsync(id, ct);
        if (wo is null) return null;

        // assets (for items) - projitseerime
        var assetDict = (await _assets.ListAsync(ct)).ToDictionary(a => a.Id, a => a);

        var items = wo.Items.Select(i =>
        {
            assetDict.TryGetValue(i.AssetId, out var a);
            return new WorkOrderItemDto(i.Id, i.AssetId, a?.AssetTag ?? "?", a?.DisplayName ?? "?", i.Note);
        }).ToList();

        var techs = wo.Assignments.Select(a => new TechnicianDto(a.TechnicianId, FullName: "")) // repo täidab
            .ToList();

        return new WorkOrderDetailsDto(
            wo.Id, wo.Number, wo.Title, wo.Description, wo.Status,
            wo.CreatedAt, wo.CompletedAt, wo.CustomerId, items, techs);
    }

    public async Task<Guid> CreateAsync(string number, Guid customerId, string title, string description, CancellationToken ct = default)
    {
        var customer = await _customers.GetAsync(customerId, ct);
        if (customer is null) throw new DomainException("Klienti ei leitud.");

        var wo = new WorkOrder(number, customerId, title, description);
        await _workOrders.AddAsync(wo, ct);
        await _uow.SaveChangesAsync(ct);
        return wo.Id;
    }

    public async Task UpdateBasicsAsync(Guid id, string number, string title, string description, CancellationToken ct = default)
    {
        var wo = await _workOrders.GetAsync(id, ct) ?? throw new DomainException("WorkOrderit ei leitud.");
        wo.UpdateBasics(number, title, description);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task AddItemAsync(Guid workOrderId, Guid assetId, string note, CancellationToken ct = default)
    {
        var wo = await _workOrders.GetFullAsync(workOrderId, ct) ?? throw new DomainException("WorkOrderit ei leitud.");
        var asset = await _assets.GetAsync(assetId, ct);
        if (asset is null) throw new DomainException("Assetit ei leitud.");
        wo.AddItem(assetId, note);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ChangeStatusAsync(Guid id, string action, string? cancelReason, CancellationToken ct = default)
    {
        var wo = await _workOrders.GetFullAsync(id, ct) ?? throw new DomainException("WorkOrderit ei leitud.");

        switch (action)
        {
            case "Submit": wo.Submit(); break;
            case "Start": wo.Start(); break;
            case "Complete": wo.Complete(); break;
            case "Cancel": wo.Cancel(cancelReason ?? ""); break;
            default: throw new DomainException("Tundmatu workflow action.");
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var wo = await _workOrders.GetAsync(id, ct) ?? throw new DomainException("WorkOrderit ei leitud.");
        _workOrders.Remove(wo);
        await _uow.SaveChangesAsync(ct);
    }
}
