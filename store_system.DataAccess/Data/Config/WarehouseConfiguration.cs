
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("warehouses");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            builder.Property(e => e.StoreId).HasColumnName("store_id");

            builder.HasOne(d => d.Store).WithMany(p => p.Warehouses)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("warehouses_ibfk_1");
        }
    }

}
