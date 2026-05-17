
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class InvoicePaymentConfiguration : IEntityTypeConfiguration<InvoicePayment>
    {
        public void Configure(EntityTypeBuilder<InvoicePayment> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("invoice_payments");

            builder.HasIndex(e => e.PaymentMethodId, "payment_method_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            builder.Property(e => e.InvoiceType)
                .HasColumnType("enum('sale','purchase')")
                .HasColumnName("invoice_type");
            builder.Property(e => e.PaymentMethodId).HasColumnName("payment_method_id");

            builder.HasOne(d => d.PaymentMethod).WithMany(p => p.InvoicePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .HasConstraintName("invoice_payments_ibfk_1");
        }
    }

}
