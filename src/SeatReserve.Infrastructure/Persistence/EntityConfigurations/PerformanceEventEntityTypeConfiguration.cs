using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatReserve.Domain.AggregatesModel.PerformanceEventAggregate;

namespace SeatReserve.Infrastructure.Persistence.EntityConfigurations
{
    public class PerformanceEventEntityTypeConfiguration : IEntityTypeConfiguration<PerformanceEvent>
    {
        public void Configure(EntityTypeBuilder<PerformanceEvent> builder)
        {
            builder.ToTable("PerformanceEvents");

            builder.HasKey(performanceEvent => performanceEvent.Id);

            builder.Property(performanceEvent => performanceEvent.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            builder.Property(performanceEvent => performanceEvent.Name)
                .HasColumnName("name")
                .IsRequired();

            builder.Property(performanceEvent => performanceEvent.Description)
                .HasColumnName("description");

            builder.Property(performanceEvent => performanceEvent.PerformanceEventStatus)
                .HasColumnName("performance_event_status")
                .HasConversion<string>()
                .IsRequired();

            builder.Property(performanceEvent => performanceEvent.StartDate)
                .HasColumnName("start_date")
                .IsRequired();

            builder.Property(performanceEvent => performanceEvent.EndDate)
                .HasColumnName("end_date")
                .IsRequired();

            builder.Property(performanceEvent => performanceEvent.LastUpdate)
                .HasColumnName("last_update")
                .IsRequired();

            builder.Navigation(performanceEvent => performanceEvent.Seats)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
