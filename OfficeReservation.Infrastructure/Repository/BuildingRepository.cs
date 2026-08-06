using Microsoft.EntityFrameworkCore;
using OfficeReservation.Application.Abstraction.Repositories;
using OfficeReservation.Domain;
using OfficeReservation.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Infrastructure.Repository
{
    public class BuildingRepository : IBuildingRepository
    {

        private readonly AppDbContext _context;

        public BuildingRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task AddAsync(Building building)
        {

            await _context.Buildings.AddAsync(building);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Building>> GetAllAsync()
        {

            return await _context.Buildings
                .AsNoTracking()
                .ToListAsync();

        }
    }
}
