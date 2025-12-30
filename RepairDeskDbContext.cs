using Microsoft.EntityFrameworkCore;
using RepairDesk.Domain.Assets;
using RepairDesk.Domain.Customers;
using RepairDesk.Domain.WorkOrders;

namespace RepairDesk.Infrastructure.EF;

public sealed class RepairDeskDbContext : DbContext
{
    public RepairDeskDbContext(DbContextOptions<RepairDeskDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<LaptopAsset> LaptopAssets => Set<LaptopAsset>();
    public DbSet<VehicleAsset> VehicleAssets => Set<VehicleAsset>();

    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Technician> Technicians => Set<Technician>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RepairDeskDbContext).Assembly);

        SeedData.Apply(modelBuilder);
    }
}
