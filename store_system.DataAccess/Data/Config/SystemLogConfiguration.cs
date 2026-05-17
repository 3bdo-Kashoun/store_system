
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class SystemLogConfiguration : IEntityTypeConfiguration<SystemLog>
    {
        public void Configure(EntityTypeBuilder<SystemLog> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("system_logs");

            builder.HasIndex(e => e.StoreId, "store_id");

            builder.HasIndex(e => e.UserId, "user_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Action)
                .HasMaxLength(255)
                .HasColumnName("action");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.RecordId).HasColumnName("record_id");
            builder.Property(e => e.StoreId).HasColumnName("store_id");
            builder.Property(e => e.TableName)
                .HasMaxLength(100)
                .HasColumnName("table_name");
            builder.Property(e => e.UserId).HasColumnName("user_id");

            builder.HasOne(d => d.Store).WithMany(p => p.SystemLogs)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("system_logs_ibfk_1");

            builder.HasOne(d => d.User).WithMany(p => p.SystemLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("system_logs_ibfk_2");
        }
    }

}
