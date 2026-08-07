using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using OfficeReservation.Application.Abstraction.Repositories;
using OfficeReservation.Application.DTOs;
using OfficeReservation.Domain;

namespace OfficeReservation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuildingsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IBuildingRepository _buildingRepository;

        public BuildingsController(IBuildingRepository buildingRepository, IMapper mapper)
        {
            this._buildingRepository = buildingRepository;
            this._mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var buildingList = await _buildingRepository.GetAllAsync();

            var dtoList = _mapper.Map<List<BuildingDto>>(buildingList);

            return Ok(dtoList);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync(CreateBuildingDto createBuildingDto)
        {
            var createdBuilding = _mapper.Map<Building>(createBuildingDto);

            await _buildingRepository.AddAsync(createdBuilding);

            return Ok(createBuildingDto);
        }

    }
}
