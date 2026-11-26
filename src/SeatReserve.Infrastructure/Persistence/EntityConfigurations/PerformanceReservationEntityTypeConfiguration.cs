using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate;
using SeatReserve.Domain.AggregatesModel.UserAggregate;

namespace SeatReserve.Infrastructure.Persistence.EntityConfigurations
{
    public class PerformanceReservationEntityTypeConfiguration : IEntityTypeConfiguration<PerformanceReservation>
    {
        public void Configure(EntityTypeBuilder<PerformanceReservation> builder)
        {
            builder.ToTable("PerformanceReservations");

            builder.HasKey(reservation => reservation.Id);

            builder.Property(reservation => reservation.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            builder.Property<int>("PerformanceEventId")
                .HasColumnName("performance_event_id")
                .IsRequired();

            builder.Property<int>("UserId")
                .HasColumnName("user_id")
                .IsRequired();

            builder.Property(reservation => reservation.Status)
                .HasColumnName("status")
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(reservation => reservation.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            builder.Property(reservation => reservation.ExpiresAt)
                .HasColumnName("expires_at")
                .IsRequired();

            builder.Property(reservation => reservation.CancelledAt)
                .HasColumnName("cancelled_at");

            builder.Property(reservation => reservation.ConfirmedAt)
                .HasColumnName("confirmed_at");

            builder.HasOne(reservation => reservation.User)
                .WithMany(user => user.Reservations)
                .HasForeignKey("UserId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(reservation => reservation.PerformanceEvent)
                .WithMany()
                .HasForeignKey("PerformanceEventId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Both foreign keys from the join table include PerformanceEventId.
            // The alternate key makes each pair a valid principal key and prevents
            // a reservation from being linked to a seat from another event.
            builder.HasAlternateKey("Id", "PerformanceEventId");

            builder.HasMany(reservation => reservation.Seats)
                .WithMany(seat => seat.Reservations)
                .UsingEntity<Dictionary<string, object>>(
                    "PerformanceReservationSeatMap",
                    right => right.HasOne<Seat>()
                        .WithMany()
                        .HasForeignKey("seat_id", "performance_event_id")
                        .HasPrincipalKey("Id", "PerformanceEventId")
                        .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne<PerformanceReservation>()
                        .WithMany()
                        .HasForeignKey("performance_reservation_id", "performance_event_id")
                        .HasPrincipalKey("Id", "PerformanceEventId")
                        .OnDelete(DeleteBehavior.Cascade),
                    join =>
                    {
                        join.ToTable("PerformanceReservationSeatMap");
                        join.HasKey("performance_reservation_id", "seat_id");
                    });

            builder.Navigation(reservation => reservation.Seats)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
