using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Domain
{
    public class Department
    {

        public Guid Id { get; set; }
        public string Name { get; set; }

        public Building Building { get; set; }
        
        public Guid BuildingId { get; set; }
        public ICollection<Employee> Employees { get; set; }

    }
}
