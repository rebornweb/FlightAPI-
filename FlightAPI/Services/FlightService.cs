using System;
using FlightApi.Data;
using FlightApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightApi.Services;

public class FlightService : IFlightService
{
    private readonly AppDbContext _db;
    private readonly ILogger<FlightService> _logger;

    public FlightService(AppDbContext db, ILogger<FlightService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IEnumerable<Flight>> GetAllAsync() =>
        await _db.Flights.AsNoTracking().ToListAsync();

    public Task<Flight?> GetByIdAsync(int id) =>
        _db.Flights.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);

    public async Task<Flight> CreateAsync(Flight flight)
    {
        _db.Flights.Add(flight);
        await _db.SaveChangesAsync();
        return flight;
    }

    public async Task<bool> UpdateAsync(int id, Flight updated)
    {
        var entity = await _db.Flights.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return false;

        entity.FlightNumber = updated.FlightNumber;
        entity.Airline = updated.Airline;
        entity.DepartureAirport = updated.DepartureAirport;
        entity.ArrivalAirport = updated.ArrivalAirport;
        entity.DepartureTime = updated.DepartureTime;
        entity.ArrivalTime = updated.ArrivalTime;
        entity.Status = updated.Status;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Flights.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return false;

        _db.Flights.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Flight>> SearchAsync(
        string? airline,
        string? departureAirport,
        string? arrivalAirport,
        DateTime? fromDate,
        DateTime? toDate)
    {
        IQueryable<Flight> q = _db.Flights.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(airline))
            q = q.Where(f => f.Airline == airline);

        if (!string.IsNullOrWhiteSpace(departureAirport))
            q = q.Where(f => f.DepartureAirport == departureAirport);

        if (!string.IsNullOrWhiteSpace(arrivalAirport))
            q = q.Where(f => f.ArrivalAirport == arrivalAirport);

        if (fromDate.HasValue)
            q = q.Where(f => f.DepartureTime >= fromDate.Value);

        if (toDate.HasValue)
            q = q.Where(f => f.DepartureTime <= toDate.Value);

        return await q.ToListAsync();
    }
}
