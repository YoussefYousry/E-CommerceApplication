using App.Domain.Models.Developers;
using App.Domain.Models.ECommerce;
using App.Infrastructure.Configurations.Global;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            InitializeContext();
        }

    
        protected virtual void InitializeContext()
        {
            ChangeTracker.AutoDetectChangesEnabled = false;
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            GlobalEntitySettings.ApplyGlobalQueryFilters(builder);
            foreach (var fk in builder.Model.GetEntityTypes()
                                            .SelectMany(e => e.GetForeignKeys())
                                            .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade))
            {
                fk.DeleteBehavior = DeleteBehavior.NoAction; 
            }

            
        }

        public DbSet<Developer> Developers => Set<Developer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();
    }
}
