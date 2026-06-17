using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using seatwise_admin_web.Domain;

namespace seatwise_admin_web.Data.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(t => t.Section).IsRequired().HasMaxLength(50);
        builder.Property(t => t.Row).IsRequired().HasMaxLength(10);
        builder.Property(t => t.SeatNumber).IsRequired().HasMaxLength(10);
        builder.Property(t => t.Price).IsRequired().HasPrecision(10, 2).HasDefaultValue(0m);
        builder.Property(t => t.Status).IsRequired().HasDefaultValue(TicketStatus.Available);

        builder.HasOne(t => t.Event)
            .WithMany(e => e.Tickets)
            .HasForeignKey(t => t.EventId)
            .IsRequired();

        builder.HasOne(t => t.Booking)
            .WithMany(b => b.Tickets)
            .HasForeignKey(t => t.BookingId)
            .IsRequired(false);

        builder.HasIndex(t => new { t.EventId, t.Status });
        builder.HasIndex(t => t.BookingId);
    }
}
