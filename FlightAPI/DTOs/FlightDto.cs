namespace FlightApi.DTOs;

public class FlightDto
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } = "";
    public string Airline { get; set; } = "";

    //IATA Codes
    public string DepartureAirport { get; set; } = "";
    public string ArrivalAirport { get; set; } = "";
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public string Status { get; set; } = ""; // expose as string for readability
}
