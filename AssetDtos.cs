namespace RepairDesk.Application.Dto;

public sealed record AssetListItemDto(
    Guid Id,
    string AssetTag,
    string DisplayName,
    string Type);

public sealed record AssetEditDto(
    Guid? Id,
    string Type,
    string AssetTag,
    string DisplayName,
    string? SerialNumber,
    string? Vin);
