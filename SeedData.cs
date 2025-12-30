using Microsoft.EntityFrameworkCore;
using RepairDesk.Domain.Assets;
using RepairDesk.Domain.Customers;
using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Infrastructure.EF;

internal static class SeedData
{
    // Fikseeritud ID-d (migratsioonid/seed peab töötama puhtal masinal)
    internal static readonly Guid Customer1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
    internal static readonly Guid Customer2 = Guid.Parse("22222222-2222-2222-2222-222222222222");

    internal static readonly Guid Asset1 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    internal static readonly Guid Asset2 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    internal static readonly Guid Asset3 = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    internal static readonly Guid Tech1 = Guid.Parse("99999999-9999-9999-9999-999999999991");
    internal static readonly Guid Tech2 = Guid.Parse("99999999-9999-9999-9999-999999999992");

    internal static readonly Guid WorkOrder1 = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    internal static readonly Guid WorkOrder2 = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new { Id = Customer1, Name = "Narva Gymnasium", Email = "info@narvagym.ee" },
            new { Id = Customer2, Name = "Kullerkupp Studio", Email = "contact@kullerkupp.ee" }
        );

        // TPH Seed: Asset + Discriminator
        modelBuilder.Entity<Asset>().HasData(
            new { Id = Asset1, AssetTag = "LAP-001", DisplayName = "Dell Latitude", Discriminator = "LaptopAsset" },
            new { Id = Asset2, AssetTag = "VEH-010", DisplayName = "Ford Transit", Discriminator = "VehicleAsset" },
            new { Id = Asset3, AssetTag = "LAP-002", DisplayName = "Lenovo ThinkPad", Discriminator = "LaptopAsset" }
        );

        modelBuilder.Entity<LaptopAsset>().HasData(
            new { Id = Asset1, SerialNumber = "SN-DELL-123" },
            new { Id = Asset3, SerialNumber = "SN-LEN-777" }
        );

        modelBuilder.Entity<VehicleAsset>().HasData(
            new { Id = Asset2, Vin = "VIN-TRANSIT-999" }
        );

        modelBuilder.Entity<Technician>().HasData(
            new { Id = Tech1, FullName = "Mari Tamm" },
            new { Id = Tech2, FullName = "Jaan Saar" }
        );

        modelBuilder.Entity<WorkOrder>().HasData(
            new
            {
                Id = WorkOrder1,
                Number = "WO-2025-0001",
                CustomerId = Customer1,
                Title = "Projektor ei tööta",
                Description = "Kontrollida HDMI ja lamp.",
                Status = WorkOrderStatus.Submitted,
                CreatedAt = DateTimeOffset.Parse("2025-12-01T10:00:00Z"),
                CompletedAt = (DateTimeOffset?)null
            },
            new
            {
                Id = WorkOrder2,
                Number = "WO-2025-0002",
                CustomerId = Customer2,
                Title = "Bussi tehniline ülevaatus",
                Description = "Õlivahetus ja pidurid.",
                Status = WorkOrderStatus.Draft,
                CreatedAt = DateTimeOffset.Parse("2025-12-05T12:30:00Z"),
                CompletedAt = (DateTimeOffset?)null
            }
        );

        // Owned collections seed: WorkOrderItem + Assignment
        modelBuilder.Entity<WorkOrder>().OwnsMany(x => x.Items).HasData(
            new { Id = Guid.Parse("f0000000-0000-0000-0000-000000000001"), WorkOrderId = WorkOrder1, AssetId = Asset1, Note = "Kontrollida draiverid" },
            new { Id = Guid.Parse("f0000000-0000-0000-0000-000000000002"), WorkOrderId = WorkOrder2, AssetId = Asset2, Note = "Piduriklotsid" }
        );

        modelBuilder.Entity<WorkOrder>().OwnsMany(x => x.Assignments).HasData(
            new { Id = Guid.Parse("f1000000-0000-0000-0000-000000000001"), WorkOrderId = WorkOrder1, TechnicianId = Tech1 }
        );
    }
}
