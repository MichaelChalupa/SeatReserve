using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate;

namespace SeatReserve.Infrastructure.Persistence.EntityConfigurations
{
    public class SeatEntityTypeConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            builder.ToTable("Seats");

            builder.HasKey(seat => seat.Id);

            builder.Property(seat => seat.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            builder.Property<int>("PerformanceEventId")
                .HasColumnName("performance_event_id")
                .IsRequired();

            builder.Property(seat => seat.Row)
                .HasColumnName("row")
                .IsRequired();

            builder.Property(seat => seat.Number)
                .HasColumnName("number")
                .IsRequired();

            builder.Property(seat => seat.Price)
                .HasColumnName("price")
                .IsRequired();

            builder.Property(seat => seat.Floor)
                .HasColumnName("floor")
                .IsRequired();

            builder.HasOne(seat => seat.PerformanceEvent)
                .WithMany(performanceEvent => performanceEvent.Seats)
                .HasForeignKey("PerformanceEventId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // This is the principal key used by PerformanceReservationSeatMap.
            builder.HasAlternateKey("Id", "PerformanceEventId");

            builder.Navigation(seat => seat.Reservations)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
