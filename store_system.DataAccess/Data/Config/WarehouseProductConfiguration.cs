
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class WarehouseProductConfiguration : IEntityTypeConfiguration<WarehouseProduct>
    {
        public void Configure(EntityTypeBuilder<WarehouseProduct> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("warehouse_products");

            builder.HasIndex(e => e.ProductId, "product_id");

            builder.HasIndex(e => new { e.WarehouseId, e.ProductId, e.ExpiryDate }, "warehouse_id").IsUnique();

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.DamagedQuantity)
                .HasDefaultValueSql("'0'")
                .HasColumnName("damaged_quantity");
            builder.Property(e => e.ExpiryDate)
                .HasColumnType("date")
                .HasColumnName("expiry_date");
            builder.Property(e => e.MinQuantity)
                .HasDefaultValueSql("'0'")
                .HasColumnName("min_quantity");
            builder.Property(e => e.ProductId).HasColumnName("product_id");
            builder.Property(e => e.ProductionDate)
                .HasColumnType("date")
                .HasColumnName("production_date");
            builder.Property(e => e.Quantity)
                .HasDefaultValueSql("'0'")
                .HasColumnName("quantity");
            builder.Property(e => e.WarehouseId).HasColumnName("warehouse_id");

            builder.HasOne(d => d.Product).WithMany(p => p.WarehouseProducts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("warehouse_products_ibfk_2");

            builder.HasOne(d => d.Warehouse).WithMany(p => p.WarehouseProducts)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("warehouse_products_ibfk_1");
        }
    }

}
