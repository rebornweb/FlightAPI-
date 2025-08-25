using FlightApi.DTOs;
using FlightApi.Models;

namespace FlightApi.Extensions;

public static class FlightMappingExtensions
{
    public static FlightDto ToDto(this Flight f) => new()
    {
        Id = f.Id,
        FlightNumber = f.FlightNumber,
        Airline = f.Airline,
        DepartureAirport = f.DepartureAirport,
        ArrivalAirport = f.ArrivalAirport,
        DepartureTime = f.DepartureTime,
        ArrivalTime = f.ArrivalTime,
        Status = f.Status.ToString()
    };

    public static Flight ToEntity(this CreateFlightDto d) => new()
    {
        FlightNumber = d.FlightNumber,
        Airline = d.Airline,
        DepartureAirport = d.DepartureAirport,
        ArrivalAirport = d.ArrivalAirport,
        DepartureTime = d.DepartureTime,
        ArrivalTime = d.ArrivalTime,
        Status = Enum.Parse<FlightStatus>(d.Status, true)
    };

    public static void ApplyToEntity(this UpdateFlightDto d, Flight f)
    {
        f.FlightNumber = d.FlightNumber;
        f.Airline = d.Airline;
        f.DepartureAirport = d.DepartureAirport;
        f.ArrivalAirport = d.ArrivalAirport;
        f.DepartureTime = d.DepartureTime;
        f.ArrivalTime = d.ArrivalTime;
        f.Status = Enum.Parse<FlightStatus>(d.Status, true);
    }
}
