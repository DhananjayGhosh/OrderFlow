using Microsoft.EntityFrameworkCore;
using OrderService.Application.Persistance;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Persistence.Context
{
    public class OrderDbContext : DbContext, IUnitOfWork
    {
        public OrderDbContext(
            DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public async Task BeginTransactionAsync(
           CancellationToken cancellationToken = default)
        {
            await Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (Database.CurrentTransaction != null)
            {
                await Database.CurrentTransaction.CommitAsync(cancellationToken);
            }
        }

        public async Task RollbackTransactionAsync(
            CancellationToken cancellationToken = default)
        {
            if (Database.CurrentTransaction != null)
            {
                await Database.CurrentTransaction.RollbackAsync(cancellationToken);
            }
        }

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public DbSet<OutboxMessage> OutboxMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(OrderDbContext).Assembly);
        }
    }
}
