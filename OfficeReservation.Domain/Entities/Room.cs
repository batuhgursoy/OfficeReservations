using System;
using System.Collections.Generic;
using System.Text;

namespace OfficeReservation.Domain
{
    public class Room
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public int Capacity { get; set; }

        public int Floor { get; set; }

        public Building Building { get; set; }
        public Guid BuildingId { get; set; }

        public ICollection<Reservation> Reservations { get; set; }
    }
}
