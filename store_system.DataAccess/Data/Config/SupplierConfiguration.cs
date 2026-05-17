
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("suppliers");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Address)
                .HasColumnType("text")
                .HasColumnName("address");
            builder.Property(e => e.Balance)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasComment("موجب: له | سالب: عليه")
                .HasColumnName("balance");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            builder.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            builder.Property(e => e.StoreId).HasColumnName("store_id");

            builder.HasOne(d => d.Store).WithMany(p => p.Suppliers)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("suppliers_ibfk_1");
        }
    }

}
