using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OfficeReservation.Application.Abstraction.Repositories;
using OfficeReservation.Application.Mappings;
using OfficeReservation.Infrastructure.Context;
using OfficeReservation.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
                   this IServiceCollection services,
                   IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IBuildingRepository, BuildingRepository>();

            
            return services;
        }
    }
}
