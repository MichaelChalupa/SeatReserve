using Microsoft.EntityFrameworkCore;
using SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate;
using SeatReserve.Domain.AggregatesModel.UserAggregate;
using System;

namespace SeatReserve.Infrastructure.Persistence
{
    public class SeatReserveContext : DbContext
    {
        DbSet<User> Users { get; set; }
        DbSet<PerformanceReservation> PerformanceReservations { get; set; }
        DbSet<PerformanceEvent> PerformanceEvents { get; set; }
        DbSet<Seat> Seats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeatReserveContext).Assembly);
        }
    }
}
