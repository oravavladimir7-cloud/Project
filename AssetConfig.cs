using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairDesk.Domain.Assets;

namespace RepairDesk.Infrastructure.EF.Configurations;

public sealed class AssetConfig : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("Assets");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.AssetTag).HasMaxLength(30).IsRequired();
        builder.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();

        builder.HasIndex(x => x.AssetTag).IsUnique();

        // TPH pärilus (Discriminator)
        builder
            .HasDiscriminator<string>("Discriminator")
            .HasValue<LaptopAsset>("LaptopAsset")
            .HasValue<VehicleAsset>("VehicleAsset");

        builder.Property<string>("Discriminator").HasMaxLength(40);
    }
}

public sealed class LaptopAssetConfig : IEntityTypeConfiguration<LaptopAsset>
{
    public void Configure(EntityTypeBuilder<LaptopAsset> builder)
    {
        builder.Property(x => x.SerialNumber).HasMaxLength(60).IsRequired();
    }
}

public sealed class VehicleAssetConfig : IEntityTypeConfiguration<VehicleAsset>
{
    public void Configure(EntityTypeBuilder<VehicleAsset> builder)
    {
        builder.Property(x => x.Vin).HasMaxLength(60).IsRequired();
    }
}
