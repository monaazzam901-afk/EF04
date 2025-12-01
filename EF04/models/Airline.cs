using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public class Airline
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public List<string> Phones { get; set; } = new List<string>();
        public string Address { get; set; }

        // Relations
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public List<AirCraft> AirCrafts { get; set; } = new List<AirCraft>();
    }
}

