using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Application.Dto;

public sealed record WorkOrderListItemDto(
    Guid Id,
    string Number,
    string Title,
    WorkOrderStatus Status,
    DateTimeOffset CreatedAt,
    string CustomerName);

public sealed record WorkOrderDetailsDto(
    Guid Id,
    string Number,
    string Title,
    string Description,
    WorkOrderStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt,
    Guid CustomerId,
    IReadOnlyList<WorkOrderItemDto> Items,
    IReadOnlyList<TechnicianDto> Technicians);

public sealed record WorkOrderItemDto(Guid ItemId, Guid AssetId, string AssetTag, string DisplayName, string Note);

public sealed record TechnicianDto(Guid TechnicianId, string FullName);

public sealed record WorkOrderSearchCriteria(
    string? Text,
    WorkOrderStatus? Status,
    DateTimeOffset? From,
    DateTimeOffset? To,
    Guid? CustomerId);
