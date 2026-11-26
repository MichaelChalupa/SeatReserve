using SeatReserve.Domain.AggregatesModel.UserAggregate;
using SeatReserve.Domain.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;

namespace SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate
{
    public class Seat
    {
        public int Id { get; private set; }
        public PerformanceEvent PerformanceEvent { get; private set; }
        public int Row { get; private set; }
        public int Number { get; private set; }
        public decimal Price { get; private set; }
        public string Floor { get; private set; }
        //public SeatStatus Status { get; private set; }
        //public int? UserId { get; private set; }
        private List<PerformanceReservation> _reservations;
        public IReadOnlyCollection<PerformanceReservation> Reservations => _reservations.AsReadOnly();

        public string Label => $"Floor {Floor}, Row {Row}, Seat {Number}";

        public Seat(int row, int number, decimal price, string floor, PerformanceEvent performanceEvent)
        {
            if (price < 0)
            {
                throw new PerformanceDomainException("Seat price cannot be negative.");
            }
            if (string.IsNullOrWhiteSpace(floor))
            {
                throw new PerformanceDomainException("Seat floor cannot be empty.");
            }
            if (row <= 0)
            {
                throw new PerformanceDomainException("Seat row must be greater than zero.");
            }
            if (number <= 0)
            {
                throw new PerformanceDomainException("Seat number must be greater than zero.");
            }

            //PerformanceEventId = performanceEventId;
            Row = row;
            Number = number;
            Price = price;
            Floor = floor;
            PerformanceEvent = performanceEvent;
            _reservations = new List<PerformanceReservation>();
            //Status = SeatStatus.Available;
        }

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice < 0)
            {
                throw new PerformanceDomainException("Seat price cannot be negative.");
            }

            Price = newPrice;
        }

        //public void Reserve(int userId)
        //{
        //    if (Status != SeatStatus.Available)
        //    {
        //        throw new PerformanceDomainException("Seat is not available for reservation.");
        //    }
        //    Status = SeatStatus.Reserved;
        //    UserId = userId;
        //}
    }
}
