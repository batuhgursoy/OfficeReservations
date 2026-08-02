using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Domain
{
    public class Reservation
    {
        public Guid Id { get; set; }

        public Employee Employee { get; set; }

        public Guid EmployeeId { get; set; }

        public Room Room { get; set; }

        public Guid RoomId { get; set; }

        public DateTime StartDate {  get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } 
    }
}
