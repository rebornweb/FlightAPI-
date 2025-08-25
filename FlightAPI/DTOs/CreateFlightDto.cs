using System.ComponentModel.DataAnnotations;

namespace FlightApi.DTOs;

public class CreateFlightDto
{
    [Required, StringLength(10)] public string FlightNumber { get; set; } = "";
    [Required, StringLength(60)] public string Airline { get; set; } = "";
    [Required, StringLength(5)] public string DepartureAirport { get; set; } = "";
    [Required, StringLength(5)] public string ArrivalAirport { get; set; } = "";

    //IATA Codes
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    [Required, StringLength(10)] public string Status { get; set; } = ""; // Scheduled/Delayed/...
}
