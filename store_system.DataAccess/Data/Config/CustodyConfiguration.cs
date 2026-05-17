
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class CustodyConfiguration : IEntityTypeConfiguration<Custody>
    {
        public void Configure(EntityTypeBuilder<Custody> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("custodies");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.HasIndex(e => e.UserId, "user_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Amount)
                .HasPrecision(12)
                .HasColumnName("amount");
            builder.Property(e => e.ClosedAt)
                .HasColumnType("datetime")
                .HasColumnName("closed_at");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            builder.Property(e => e.RemainingAmount)
                .HasPrecision(12)
                .HasColumnName("remaining_amount");
            builder.Property(e => e.Status)
                .HasDefaultValueSql("'open'")
                .HasColumnType("enum('open','closed')")
                .HasColumnName("status");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.UserId).HasColumnName("user_id");

            builder.HasOne(d => d.Store).WithMany(p => p.Custodies)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custodies_ibfk_1");

            builder.HasOne(d => d.User).WithMany(p => p.Custodies)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("custodies_ibfk_2");
        }
    }

}
