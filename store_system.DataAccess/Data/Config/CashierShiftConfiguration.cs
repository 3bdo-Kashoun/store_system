
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace store_system.DataAccess.Data.Config
{
    public class CashierShiftConfiguration : IEntityTypeConfiguration<CashierShift>
    {
        public void Configure(EntityTypeBuilder<CashierShift> builder)
        {
             builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("cashier_shifts");

            builder.HasIndex(e => e.CashierId, "cashier_id");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.CashierId).HasColumnName("cashier_id");
            builder.Property(e => e.EndTime)
                .HasColumnType("datetime")
                .HasColumnName("end_time");
            builder.Property(e => e.IsClosed)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_closed");
            builder.Property(e => e.StartTime)
                .HasColumnType("datetime")
                .HasColumnName("start_time");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.TotalCard)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_card");
            builder.Property(e => e.TotalCash)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_cash");
            builder.Property(e => e.TotalSales)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_sales");
            builder.Property(e => e.TotalTransfer)
                .HasPrecision(12)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("total_transfer");

            builder.HasOne(d => d.Cashier).WithMany(p => p.CashierShifts)
                .HasForeignKey(d => d.CashierId)
                .HasConstraintName("cashier_shifts_ibfk_2");

            builder.HasOne(d => d.Store).WithMany(p => p.CashierShifts)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("cashier_shifts_ibfk_1");
        }
    }

}
