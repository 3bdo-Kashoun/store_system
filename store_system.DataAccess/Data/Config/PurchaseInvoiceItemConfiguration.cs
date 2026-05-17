
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class PurchaseInvoiceItemConfiguration : IEntityTypeConfiguration<PurchaseInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoiceItem> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("purchase_invoice_items");

            builder.HasIndex(e => e.InvoiceId, "invoice_id");

            builder.HasIndex(e => e.ProductId, "product_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.CostPrice)
                .HasPrecision(12)
                .HasColumnName("cost_price");
            builder.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            builder.Property(e => e.ProductId).HasColumnName("product_id");
            builder.Property(e => e.Quantity).HasColumnName("quantity");
            builder.Property(e => e.SalePrice)
                .HasPrecision(12)
                .HasColumnName("sale_price");

            builder.HasOne(d => d.Invoice).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("purchase_invoice_items_ibfk_1");

            builder.HasOne(d => d.Product).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("purchase_invoice_items_ibfk_2");
        }
    }

}
