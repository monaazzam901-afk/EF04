using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public class RouteAssignment
    {
        public int Id { get; set; }
        public AirCraft AirCraft { get; set; }
        public Route Route { get; set; }
        public int Duration { get; set; }
        public double Price { get; set; }
    }
}
