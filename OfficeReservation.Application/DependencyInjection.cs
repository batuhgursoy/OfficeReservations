using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OfficeReservation.Application.Abstraction.Repositories;
using OfficeReservation.Application.Mappings;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
                   this IServiceCollection services,
                   IConfiguration configuration)
        {


            services.AddAutoMapper(cfg => { }, typeof(BuildingProfile));


            return services;
        }
    }
}
