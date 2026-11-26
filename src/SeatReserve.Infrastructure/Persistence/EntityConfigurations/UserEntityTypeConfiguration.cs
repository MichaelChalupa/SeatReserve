using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatReserve.Domain.AggregatesModel.UserAggregate;
using System;

namespace SeatReserve.Infrastructure.Persistence.EntityConfigurations
{
    public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");

            builder.Property(u => u.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(u => u.Email)
                .HasColumnName("email")
                .HasColumnType("citext")
                .IsRequired();

            builder.HasIndex(u => u.Email, "users_email_key")
                .IsUnique();

            builder.Property(u => u.Role)
                .HasColumnName("role")
                .HasConversion<string>()   // alternatively store the enum as int
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            builder.HasMany(u => u.Reservations)
                .WithOne(r => r.User)
                .HasForeignKey("UserId")   // shadow FK; add UserId to PerformanceReservation if preferred
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.Navigation(u => u.Reservations)
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
