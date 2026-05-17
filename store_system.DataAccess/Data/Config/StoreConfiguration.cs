
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class StoreConfiguration : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("stores");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            builder.Property(e => e.IsActive)
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            builder.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            builder.Property(e => e.SubscriptionEnd)
                .HasColumnType("date")
                .HasColumnName("subscription_end");
            builder.Property(e => e.SubscriptionPlan)
                .HasMaxLength(50)
                .HasColumnName("subscription_plan");
            builder.Property(e => e.SubscriptionStart)
                .HasColumnType("date")
                .HasColumnName("subscription_start");
        }
        }

}
