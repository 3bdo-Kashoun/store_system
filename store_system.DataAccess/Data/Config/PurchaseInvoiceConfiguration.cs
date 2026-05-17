
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("purchase_invoices");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.HasIndex(e => e.SupplierId, "supplier_id");

            builder.HasIndex(e => e.WarehouseId, "warehouse_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.Paid)
                .HasPrecision(12)
                .HasColumnName("paid");
            builder.Property(e => e.Remaining)
                .HasPrecision(12)
                .HasColumnName("remaining");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.SupplierId).HasColumnName("supplier_id");
            builder.Property(e => e.TaxAmount)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tax_amount");
            builder.Property(e => e.TaxRate)
                .HasPrecision(5)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("tax_rate");
            builder.Property(e => e.Total)
                .HasPrecision(12)
                .HasColumnName("total");
            builder.Property(e => e.WarehouseId).HasColumnName("warehouse_id");

            builder.HasOne(d => d.Store).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("purchase_invoices_ibfk_1");

            builder.HasOne(d => d.Supplier).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("purchase_invoices_ibfk_2");

            builder.HasOne(d => d.Warehouse).WithMany(p => p.PurchaseInvoices)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("purchase_invoices_ibfk_3");
        }
    }

}
