using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryService.Infrastructure.Persistence.Configurations
{
    public class InventoryProductConfiguration
        : IEntityTypeConfiguration<InventoryProduct>
    {
        public void Configure(EntityTypeBuilder<InventoryProduct> builder)
        {
            // Table name
            builder.ToTable("InventoryProducts");

            // Primary key
            builder.HasKey(x => x.InventoryProductId);

            // Primary key configuration
            builder.Property(x => x.InventoryProductId)
                .ValueGeneratedOnAdd();

            // ProductId
            builder.Property(x => x.ProductId)
                .IsRequired();

            // Each product should have only one inventory record.
            builder.HasIndex(x => x.ProductId)
                .IsUnique();

            // Available quantity
            builder.Property(x => x.AvailableQuantity)
                .IsRequired();

            // Reserved quantity
            builder.Property(x => x.ReservedQuantity)
                .IsRequired();
        }
    }
}
