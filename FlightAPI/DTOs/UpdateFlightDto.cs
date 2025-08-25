using System.ComponentModel.DataAnnotations;
using FlightApi.Models;

namespace FlightApi.DTOs;

public class UpdateFlightDto
{
    [Required, StringLength(10)] public string FlightNumber { get; set; } = "";
    [Required, StringLength(60)] public string Airline { get; set; } = "";
    [Required, StringLength(5)] public string DepartureAirport { get; set; } = "";
    [Required, StringLength(5)] public string ArrivalAirport { get; set; } = "";
    [Required] public DateTime DepartureTime { get; set; }
    [Required] public DateTime ArrivalTime { get; set; }

    [Required]
    [EnumDataType(typeof(FlightStatus), ErrorMessage = "Valid values: Scheduled, Delayed, Cancelled, InAir, Landed")]
    public string Status { get; set; } = "";


}
