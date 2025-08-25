using System.ComponentModel.DataAnnotations;

namespace FlightApi.Models
{

    public enum FlightStatus { Scheduled, Delayed, Cancelled, InAir, Landed }

    public class Flight
    {
        public int Id { get; set; } // PK (InMemory can accept manual IDs)

        [Required, StringLength(10)]
        public string FlightNumber { get; set; } = "";

        [Required, StringLength(60)]
        public string Airline { get; set; } = "";

        [Required, StringLength(5)]
        public string DepartureAirport { get; set; } = "";

        [Required, StringLength(5)]
        public string ArrivalAirport { get; set; } = "";

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        public FlightStatus Status { get; set; }
    }

}