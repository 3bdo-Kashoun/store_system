
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("expenses");

            builder.HasIndex(e => e.CategoryId, "category_id");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.CategoryId).HasColumnName("category_id");
            builder.Property(e => e.ExpenseDate)
                .HasColumnType("datetime")
                .HasColumnName("expense_date");
            builder.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            builder.Property(e => e.StoreId).HasColumnName("store_id");

            builder.HasOne(d => d.Category).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("expenses_ibfk_2");

            builder.HasOne(d => d.Store).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("expenses_ibfk_1");
        }
    }

}
