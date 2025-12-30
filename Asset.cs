using RepairDesk.Domain.Common;

namespace RepairDesk.Domain.Assets;

// Pärilus (TPH): Asset -> LaptopAsset / VehicleAsset
public abstract class Asset : AggregateRoot
{
    protected Asset() { } // EF

    protected Asset(string assetTag, string displayName)
    {
        AssetTag = Guard.NotEmpty(assetTag, nameof(AssetTag));
        DisplayName = Guard.NotEmpty(displayName, nameof(DisplayName));
    }

    public string AssetTag { get; private set; } = null!; // unikaalne
    public string DisplayName { get; private set; } = null!;

    public void UpdateCommon(string assetTag, string displayName)
    {
        AssetTag = Guard.NotEmpty(assetTag, nameof(AssetTag));
        DisplayName = Guard.NotEmpty(displayName, nameof(DisplayName));
    }
}

public sealed class LaptopAsset : Asset
{
    private LaptopAsset() { } // EF
    public LaptopAsset(string assetTag, string displayName, string serialNumber)
        : base(assetTag, displayName)
    {
        SerialNumber = Guard.NotEmpty(serialNumber, nameof(SerialNumber));
    }

    public string SerialNumber { get; private set; } = null!;
    public void UpdateSerial(string serialNumber) => SerialNumber = Guard.NotEmpty(serialNumber, nameof(SerialNumber));
}

public sealed class VehicleAsset : Asset
{
    private VehicleAsset() { } // EF
    public VehicleAsset(string assetTag, string displayName, string vin)
        : base(assetTag, displayName)
    {
        Vin = Guard.NotEmpty(vin, nameof(Vin));
    }

    public string Vin { get; private set; } = null!;
    public void UpdateVin(string vin) => Vin = Guard.NotEmpty(vin, nameof(Vin));
}
