
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<SalesInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("sales_invoice_items");

            builder.HasIndex(e => e.InvoiceId, "invoice_id");

            builder.HasIndex(e => e.ProductId, "product_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            builder.Property(e => e.Price)
                .HasPrecision(12)
                .HasColumnName("price");
            builder.Property(e => e.ProductId).HasColumnName("product_id");
            builder.Property(e => e.Quantity).HasColumnName("quantity");

            builder.HasOne(d => d.Invoice).WithMany(p => p.SalesInvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("sales_invoice_items_ibfk_1");

            builder.HasOne(d => d.Product).WithMany(p => p.SalesInvoiceItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("sales_invoice_items_ibfk_2");
        }
    }

}
