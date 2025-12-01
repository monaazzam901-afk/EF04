using EF04;
using EF04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        
        using (var context = new MyDbContext())
        {
        
            var egyptAir = context.Airlines
                .Include(a => a.AirCrafts)
                    .ThenInclude(ac => ac.Assignments)
                        .ThenInclude(ra => ra.Route)
                .FirstOrDefault(a => a.Name == "EgyptAir");

            if (egyptAir != null)
            {
                Console.WriteLine($"Airline: {egyptAir.Name}");
                Console.WriteLine($"Number of Aircrafts: {egyptAir.AirCrafts.Count}");

                foreach (var ac in egyptAir.AirCrafts)
                {
                    Console.WriteLine($"\nAircraft: {ac.Model} - Capacity: {ac.Capacity}");
                    foreach (var ra in ac.Assignments)
                    {
                        Console.WriteLine($"  Route: {ra.Route.Origin} → {ra.Route.Destination}, Duration: {ra.Duration} min, Price: ${ra.Price}");
                    }
                }
            }
            else
            {
                Console.WriteLine("EgyptAir not found in the database.");
            }
        }

        Console.ReadLine();
    }
}
