using SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate;
using System;

namespace SeatReserve.Domain.AggregatesModel.UserAggregate
{
    public class PerformanceReservation
    {
        public int Id { get; private set; }
        public User User { get; private set; }
        public PerformanceReservationStatus Status { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset ExpiresAt { get; private set; }
        public DateTimeOffset? CancelledAt { get; private set; }
        public DateTimeOffset? ConfirmedAt { get; private set; }
        public PerformanceEvent PerformanceEvent { get; private set; }

        private List<Seat> _seats;
        public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();

        public PerformanceReservation(User user, List<Seat> seats, PerformanceEvent performanceEvent, TimeSpan expiration)
        {
            if (seats == null || seats.Count == 0)
            {
                throw new ArgumentException("Seats cannot be null or empty.");
            }
            if (expiration <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(expiration),
                    "Expiration must be greater than zero.");
            }

            User = user;
            _seats = seats;
            PerformanceEvent = performanceEvent;
            Status = PerformanceReservationStatus.Active;
            CreatedAt = DateTimeOffset.UtcNow;
            ExpiresAt = CreatedAt.Add(expiration);
        }
    }
}
