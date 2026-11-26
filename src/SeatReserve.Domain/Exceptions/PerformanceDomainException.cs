using System;

namespace SeatReserve.Domain.Exceptions
{
    public class PerformanceDomainException : Exception
    {
        public PerformanceDomainException(string message) : base(message)
        { }

        public PerformanceDomainException(string message, Exception innerException) : base(message, innerException)
        { }

        public PerformanceDomainException()
        { }
    }
}
