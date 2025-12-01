using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public class AirCraft
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }

        public Airline Airline { get; set; }
        public List<RouteAssignment> Assignments { get; set; } = new List<RouteAssignment>();
    }
}
