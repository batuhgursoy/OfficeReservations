using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Application.DTOs
{

    public class BuildingDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }
    }
}

