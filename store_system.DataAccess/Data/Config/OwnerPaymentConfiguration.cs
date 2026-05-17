
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class OwnerPaymentConfiguration : IEntityTypeConfiguration<OwnerPayment>
    {
        public void Configure(EntityTypeBuilder<OwnerPayment> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("owner_payments");

            builder.HasIndex(e => e.OwnerInvoiceId, "owner_invoice_id");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.OwnerInvoiceId).HasColumnName("owner_invoice_id");
            builder.Property(e => e.PaidAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("paid_at");
            builder.Property(e => e.PaymentMethod)
                .HasColumnType("enum('cash','transfer','card')")
                .HasColumnName("payment_method");
            builder.Property(e => e.StoreId).HasColumnName("store_id");

            builder.HasOne(d => d.OwnerInvoice).WithMany(p => p.OwnerPayments)
                .HasForeignKey(d => d.OwnerInvoiceId)
                .HasConstraintName("owner_payments_ibfk_2");

            builder.HasOne(d => d.Store).WithMany(p => p.OwnerPayments)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("owner_payments_ibfk_1");
        }
    }

}
