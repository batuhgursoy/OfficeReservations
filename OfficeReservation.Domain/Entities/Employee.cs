using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Domain
{
    public class Employee
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }



        public Department Department { get; set; }

        public Guid DepartmentId { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
    }
}
