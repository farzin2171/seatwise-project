using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using seatwise_admin_web.Domain;

namespace seatwise_admin_web.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.Property(b => b.UserId).IsRequired().HasMaxLength(200);
        builder.Property(b => b.TotalPrice).IsRequired().HasPrecision(10, 2);

        builder.HasOne(b => b.Event)
            .WithMany(e => e.Bookings)
            .HasForeignKey(b => b.EventId)
            .IsRequired();
    }
}
