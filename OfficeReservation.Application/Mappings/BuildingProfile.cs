using AutoMapper;
using OfficeReservation.Application.DTOs;
using OfficeReservation.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Application.Mappings
{
    public class BuildingProfile : Profile 
    {
        public BuildingProfile()
        {
            CreateMap<Building, BuildingDto>().ReverseMap();
            CreateMap<Building, CreateBuildingDto>().ReverseMap();
        }
    }
}
