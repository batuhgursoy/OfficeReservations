using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OfficeReservation.Domain
{
    public class Building
    {
        public Guid Id {  get; set; }
        
       
        public string Name { get; set; }

        
        public string Address { get; set; }

        public ICollection<Department> Departments { get; set; }

        public ICollection<Room> Rooms { get; set; }




    }
}
