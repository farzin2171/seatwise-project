using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using seatwise_admin_web.Domain;

namespace seatwise_admin_web.Data.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).IsRequired().HasMaxLength(2000);
        builder.Property(e => e.EventDate).IsRequired();

        builder.HasOne(e => e.Venue)
            .WithMany(v => v.Events)
            .HasForeignKey(e => e.VenueId)
            .IsRequired();

        builder.HasOne(e => e.Performer)
            .WithMany(p => p.Events)
            .HasForeignKey(e => e.PerformerId)
            .IsRequired();

        builder.HasIndex(e => e.EventDate);
        builder.HasIndex(e => e.Name);
    }
}
