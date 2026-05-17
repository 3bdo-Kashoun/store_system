
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class SalesInvoiceConfiguration : IEntityTypeConfiguration<SalesInvoice>
    {
        public void Configure(EntityTypeBuilder<SalesInvoice> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("sales_invoices");

            builder.HasIndex(e => e.CashierId, "cashier_id");

            builder.HasIndex(e => e.ShiftId, "shift_id");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.HasIndex(e => e.WarehouseId, "warehouse_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.CashierId).HasColumnName("cashier_id");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.CustomerName)
                .HasMaxLength(150)
                .HasColumnName("customer_name");
            builder.Property(e => e.CustomerPhone)
                .HasMaxLength(20)
                .HasColumnName("customer_phone");
            builder.Property(e => e.Discount)
                .HasPrecision(12)
                .HasColumnName("discount");
            builder.Property(e => e.NetTotal)
                .HasPrecision(12)
                .HasColumnName("net_total");
            builder.Property(e => e.OrderType)
                .HasColumnType("enum('in_store','delivery')")
                .HasColumnName("order_type");
            builder.Property(e => e.ShiftId).HasColumnName("shift_id");
            builder.Property(e => e.Status)
                .HasColumnType("enum('completed','pending','delivering')")
                .HasColumnName("status");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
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

            builder.HasOne(d => d.Cashier).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.CashierId)
                .HasConstraintName("sales_invoices_ibfk_3");

            builder.HasOne(d => d.Shift).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.ShiftId)
                .HasConstraintName("sales_invoices_ibfk_4");

            builder.HasOne(d => d.Store).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("sales_invoices_ibfk_1");

            builder.HasOne(d => d.Warehouse).WithMany(p => p.SalesInvoices)
                .HasForeignKey(d => d.WarehouseId)
                .HasConstraintName("sales_invoices_ibfk_2");
        }
    }

}
