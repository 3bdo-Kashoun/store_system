
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class CustodyTransactionConfiguration : IEntityTypeConfiguration<CustodyTransaction>
    {
        public void Configure(EntityTypeBuilder<CustodyTransaction> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("custody_transactions");

            builder.HasIndex(e => e.CustodyId, "custody_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.CustodyId).HasColumnName("custody_id");
            builder.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            builder.Property(e => e.TransactionType)
                .HasColumnType("enum('issue','settlement','return')")
                .HasColumnName("transaction_type");

            builder.HasOne(d => d.Custody).WithMany(p => p.CustodyTransactions)
                .HasForeignKey(d => d.CustodyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custody_transactions_ibfk_1");
        }
    }

}
