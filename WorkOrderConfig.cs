using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Infrastructure.EF.Configurations;

public sealed class WorkOrderConfig : IEntityTypeConfiguration<WorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkOrder> builder)
    {
        builder.ToTable("WorkOrders");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Number).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.Number).IsUnique();

        builder.Property(x => x.Title).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        // 1-N: Customer -> WorkOrders
        builder.HasOne<RepairDesk.Domain.Customers.Customer>()
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Owned collections
        builder.OwnsMany(x => x.Items, b =>
        {
            b.ToTable("WorkOrderItems");
            b.HasKey(x => x.Id);
            b.Property(x => x.Note).HasMaxLength(400).IsRequired();
            b.Property(x => x.AssetId).IsRequired();
            b.WithOwner().HasForeignKey("WorkOrderId");
        });

        // N-N via join table (WorkOrderAssignment -> Technician)
        builder.OwnsMany(x => x.Assignments, b =>
        {
            b.ToTable("WorkOrderAssignments");
            b.HasKey(x => x.Id);
            b.Property(x => x.TechnicianId).IsRequired();
            b.WithOwner().HasForeignKey("WorkOrderId");
        });
    }
}

public sealed class TechnicianConfig : IEntityTypeConfiguration<Technician>
{
    public void Configure(EntityTypeBuilder<Technician> builder)
    {
        builder.ToTable("Technicians");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName).HasMaxLength(120).IsRequired();
    }
}
