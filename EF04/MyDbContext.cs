using EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04
{
    public class MyDbContext : DbContext
    {
        public DbSet<Airline> Airlines { get; set; }
        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<RouteAssignment> RouteAssignments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=AirlineDb;Trusted_Connection=True;");
        }
    }
}
