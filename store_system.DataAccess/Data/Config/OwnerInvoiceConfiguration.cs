
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class OwnerInvoiceConfiguration : IEntityTypeConfiguration<OwnerInvoice>
    {
        public void Configure(EntityTypeBuilder<OwnerInvoice> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("owner_invoices");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.InvoiceType)
                .HasColumnType("enum('subscription','extra_feature','commission')")
                .HasColumnName("invoice_type");
            builder.Property(e => e.PeriodEnd)
                .HasColumnType("date")
                .HasColumnName("period_end");
            builder.Property(e => e.PeriodStart)
                .HasColumnType("date")
                .HasColumnName("period_start");
            builder.Property(e => e.RemainingAmount)
                .HasPrecision(12)
                .HasColumnName("remaining_amount");
            builder.Property(e => e.Status)
                .HasDefaultValueSql("'unpaid'")
                .HasColumnType("enum('unpaid','partially_paid','paid')")
                .HasColumnName("status");
            builder.Property(e => e.StoreId).HasColumnName("store_id");

            builder.HasOne(d => d.Store).WithMany(p => p.OwnerInvoices)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("owner_invoices_ibfk_1");
        }
    }

}
