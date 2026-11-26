using SeatReserve.Domain.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;

namespace SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate
{
    public class PerformanceEvent
    {
        public int Id { get; private set; }
        [Required]
        public string Name { get; private set; }
        public string? Description { get; private set; }
        private List<Seat> _seats;
        public IReadOnlyList<Seat> Seats => _seats.AsReadOnly();
        public PerformanceEventStatus PerformanceEventStatus { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public DateTime LastUpdate { get; private set; }

        public PerformanceEvent(int id, string name, string? description, DateTime startDate, DateTime endDate)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new PerformanceDomainException("Performance event name cannot be empty.");
            }
            if (startDate >= endDate)
            {
                throw new PerformanceDomainException("Start date must be before end date.");
            }

            _seats = [];
            Id = id;
            Name = name;
            Description = description;
            PerformanceEventStatus = PerformanceEventStatus.Scheduled;
            StartDate = startDate;
            EndDate = endDate;
            LastUpdate = DateTime.UtcNow;
        }

        public void AddSeats(List<Seat> seats)
        {
            _seats.AddRange(seats);
            LastUpdate = DateTime.UtcNow;
        }
    }
}
