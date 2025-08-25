// Data/DbSeeder.cs
using FlightApi.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace FlightApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, ILogger logger, string contentRootPath)
    {
        // If you re-run in-memory during the same process it may already have data
        if (db.Flights.Any())
        {
            logger.LogInformation("Seeder: DB already has {Count} flights.", db.Flights.Count());
            return;
        }

        var csvPath = Path.Combine(contentRootPath, "Data", "FlightInformation.csv");
        logger.LogInformation("Seeder: Looking for CSV at {Path}", csvPath);

        if (!File.Exists(csvPath))
        {
            logger.LogWarning("Seeder: CSV not found. Seeding 4 fallback rows.");
            db.Flights.AddRange(new[]
            {
                new Flight{ Id=1, FlightNumber="AI101", Airline="Air New Zealand", DepartureAirport="CHC", ArrivalAirport="SYD",
                    DepartureTime=DateTime.Parse("2025-06-24T23:00:00"), ArrivalTime=DateTime.Parse("2025-06-25T11:00:00"), Status=FlightStatus.Cancelled },
                new Flight{ Id=2, FlightNumber="VI102", Airline="Virgin Australia", DepartureAirport="AKL", ArrivalAirport="DXB",
                    DepartureTime=DateTime.Parse("2025-06-20T11:00:00"), ArrivalTime=DateTime.Parse("2025-06-20T17:00:00"), Status=FlightStatus.Delayed },
                new Flight{ Id=3, FlightNumber="QA103", Airline="Qantas", DepartureAirport="NPE", ArrivalAirport="FJI",
                    DepartureTime=DateTime.Parse("2025-06-18T05:00:00"), ArrivalTime=DateTime.Parse("2025-06-18T11:00:00"), Status=FlightStatus.Landed },
                new Flight{ Id=4, FlightNumber="JE104", Airline="Jetstar", DepartureAirport="ZQN", ArrivalAirport="DXB",
                    DepartureTime=DateTime.Parse("2025-06-06T07:00:00"), ArrivalTime=DateTime.Parse("2025-06-06T09:00:00"), Status=FlightStatus.Scheduled },
            });
            db.SaveChanges();
            logger.LogInformation("Seeder: Fallback seeded {Count} flights.", db.Flights.Count());
            return;
        }

        var lines = File.ReadLines(csvPath).Skip(1);
        int added = 0;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split(',');
            if (p.Length < 8) continue;

            db.Flights.Add(new Flight
            {
                Id = int.Parse(p[0]),
                FlightNumber = p[1],
                Airline = p[2],
                DepartureAirport = p[3],
                ArrivalAirport = p[4],
                DepartureTime = DateTime.Parse(p[5]),
                ArrivalTime = DateTime.Parse(p[6]),
                Status = Enum.Parse<FlightStatus>(p[7])
            });
            added++;
        }
        db.SaveChanges();
        logger.LogInformation("Seeder: CSV seeded {Added} flights.", added);
    }
}
