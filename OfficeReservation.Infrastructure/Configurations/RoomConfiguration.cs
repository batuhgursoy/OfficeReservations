using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfficeReservation.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Infrastructure.Configurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(x => x.Capacity)
                   .IsRequired();

            builder.Property(x => x.Floor)
                   .IsRequired();

            builder.HasMany(x => x.Reservations)
                   .WithOne(x => x.Room)
                   .HasForeignKey(x => x.RoomId)
                   .OnDelete(DeleteBehavior.Restrict);
            
        }
    }
}
