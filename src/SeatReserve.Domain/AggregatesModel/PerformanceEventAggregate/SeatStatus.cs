using System;

namespace SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate
{
    public enum SeatStatus
    {
        Available = 1,
        Reserved = 2,
        Sold = 3,
        Disabled = 4
    }
}
