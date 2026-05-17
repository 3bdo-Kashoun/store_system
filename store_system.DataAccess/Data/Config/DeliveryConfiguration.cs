
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using store_system.Moldes.Models;

namespace store_system.DataAccess.Data.Config
{
    public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
    {
        public void Configure(EntityTypeBuilder<Delivery> builder)
        {
            builder.HasKey(e => e.Id).HasName("PRIMARY");

            builder.ToTable("deliveries");

            builder.HasIndex(e => e.DeliveryPersonId, "delivery_person_id");

            builder.HasIndex(e => e.InvoiceId, "invoice_id");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.DeliveredTime)
                .HasColumnType("datetime")
                .HasColumnName("delivered_time");
            builder.Property(e => e.DeliveryPersonId).HasColumnName("delivery_person_id");
            builder.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            builder.Property(e => e.IsSettled)
                .HasDefaultValueSql("'0'")
                .HasColumnName("is_settled");
            builder.Property(e => e.PickupTime)
                .HasColumnType("datetime")
                .HasColumnName("pickup_time");

            builder.HasOne(d => d.DeliveryPerson).WithMany(p => p.Deliveries)
                .HasForeignKey(d => d.DeliveryPersonId)
                .HasConstraintName("deliveries_ibfk_2");

            builder.HasOne(d => d.Invoice).WithMany(p => p.Deliveries)
                .HasForeignKey(d => d.InvoiceId)
                .HasConstraintName("deliveries_ibfk_1");
        }
    }

}
