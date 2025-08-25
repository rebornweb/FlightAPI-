using FlightApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Flight> Flights => Set<Flight>();
}
