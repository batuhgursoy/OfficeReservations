using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfficeReservation.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Infrastructure.Configurations
{
    public class BuildingConfiguration : IEntityTypeConfiguration<Building>
    {
        public void Configure(EntityTypeBuilder<Building> builder)
        {
            builder
                .Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(200);

            builder
                .HasMany(x => x.Rooms)
                .WithOne(x => x.Building)
                .HasForeignKey(x => x.BuildingId);

            builder
                .HasMany(x => x.Departments)
                .WithOne(x => x.Building)
                .HasForeignKey(x => x.BuildingId);
                

            
        }
    }
}
