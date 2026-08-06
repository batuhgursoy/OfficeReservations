using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using OfficeReservation.Application.Abstraction.Repositories;
using OfficeReservation.Domain;

namespace OfficeReservation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController : ControllerBase
    {

        private readonly IBuildingRepository _buildingRepository;

        public BuildingsController(IBuildingRepository buildingRepository)
        {
            this._buildingRepository = buildingRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var buildingList = await _buildingRepository.GetAllAsync();
            return Ok(buildingList);
        }

        [HttpPost]

        public async Task<IActionResult> AddAsync(Building building)
        {
            await _buildingRepository.AddAsync(building);
            return Ok();
        }
    }
}
