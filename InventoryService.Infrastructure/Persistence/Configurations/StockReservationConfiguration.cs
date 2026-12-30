using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryService.Infrastructure.Persistence.Configurations
{
    public class StockReservationConfiguration
        : IEntityTypeConfiguration<StockReservation>
    {
        public void Configure(EntityTypeBuilder<StockReservation> builder)
        {
            // Table name
            builder.ToTable("StockReservations");

            // Primary key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            // OrderId
            builder.Property(x => x.OrderId)
                .IsRequired();

            // ProductId
            builder.Property(x => x.ProductId)
                .IsRequired();

            // Quantity
            builder.Property(x => x.Quantity)
                .IsRequired();

            // ReservedAt
            builder.Property(x => x.ReservedAt)
                .HasColumnType("timestamp without time zone")
                .IsRequired();

            // ReleasedAt
            builder.Property(x => x.ReleasedAt)
                .HasColumnType("timestamp without time zone")
                .IsRequired(false);

            // Reservation status
            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            // Index for retrieving reservations by OrderId
            builder.HasIndex(x => x.OrderId);

            // Composite index for finding a reservation by OrderId and ProductId
            // Unique constraint: one reservation per OrderId and ProductId.
            builder.HasIndex(x => new { x.OrderId, x.ProductId })
                .IsUnique();
        }
    }
}
