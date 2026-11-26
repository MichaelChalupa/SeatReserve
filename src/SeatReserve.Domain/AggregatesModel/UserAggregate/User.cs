using System;
using System.ComponentModel.DataAnnotations;

namespace SeatReserve.Domain.AggregatesModel.UserAggregate
{
    public class User
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public UserRole Role { get; private set; }
        private List<PerformanceReservation> _reservations;
        public IReadOnlyCollection<PerformanceReservation> Reservations => _reservations.AsReadOnly();

        public User(string name, string email, UserRole userRole)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("User name cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("User email cannot be empty.");
            }

            Name = name;
            Email = email;
            Role = userRole;
            _reservations = [];
            CreatedAt = DateTimeOffset.UtcNow;
        }

    }
}
