using OfficeReservation.Application.DTOs;
using OfficeReservation.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Application.Abstraction.Repositories
{
    public interface IBuildingRepository
    {
        public Task<List<Building>> GetAllAsync();

        public Task AddAsync(Building building);
    }
}
