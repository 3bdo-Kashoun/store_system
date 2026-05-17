
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class FinancialSummaryConfiguration : IEntityTypeConfiguration<FinancialSummary>
    {
        public void Configure(EntityTypeBuilder<FinancialSummary> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("financial_summary");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.TotalExpenses)
                .HasPrecision(14)
                .HasColumnName("total_expenses");
            builder.Property(e => e.TotalProfit)
                .HasPrecision(14)
                .HasColumnName("total_profit");
            builder.Property(e => e.TotalPurchases)
                .HasPrecision(14)
                .HasColumnName("total_purchases");
            builder.Property(e => e.TotalSales)
                .HasPrecision(14)
                .HasColumnName("total_sales");
            builder.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            builder.HasOne(d => d.Store).WithMany(p => p.FinancialSummaries)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("financial_summary_ibfk_1");
        }
    }

}
