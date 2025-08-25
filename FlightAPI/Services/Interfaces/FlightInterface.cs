using FlightApi.Models;

namespace FlightApi.Services;

public interface IFlightService
{
    Task<IEnumerable<Flight>> GetAllAsync();
    Task<Flight?> GetByIdAsync(int id);
    Task<Flight> CreateAsync(Flight flight);
    Task<bool> UpdateAsync(int id, Flight updated);
    Task<bool> DeleteAsync(int id);

    Task<IEnumerable<Flight>> SearchAsync(
        string? airline,
        string? departureAirport,
        string? arrivalAirport,
        DateTime? fromDate,
        DateTime? toDate);
}
