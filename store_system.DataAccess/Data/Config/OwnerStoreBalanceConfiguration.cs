
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class OwnerStoreBalanceConfiguration : IEntityTypeConfiguration<OwnerStoreBalance>
    {
        public void Configure(EntityTypeBuilder<OwnerStoreBalance> builder)
        {
            builder.HasKey(e => e.StoreId).HasName("PRIMARY");

            builder.ToTable("owner_store_balances");

            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.Balance)
                .HasPrecision(14)
                .HasColumnName("balance");
            builder.Property(e => e.TotalDue)
                .HasPrecision(14)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_due");
            builder.Property(e => e.TotalPaid)
                .HasPrecision(14)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_paid");

            builder.HasOne(d => d.Store).WithOne(p => p.OwnerStoreBalance)
                .HasForeignKey<OwnerStoreBalance>(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("owner_store_balances_ibfk_1");
        }
    }

}
