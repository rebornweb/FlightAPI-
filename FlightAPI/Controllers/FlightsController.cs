using Microsoft.AspNetCore.Mvc;
using FlightApi.Services;
using FlightApi.DTOs;
using FlightApi.Extensions;

namespace FlightApi.Controllers // <- keep consistent casing
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _service;
        private readonly ILogger<FlightsController> _logger;

        public FlightsController(IFlightService service, ILogger<FlightsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // GET: api/flights *All Flights
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var flights = await _service.GetAllAsync();
            return Ok(flights.Select(f => f.ToDto()));
        }

        // GET: api/flights/{id} *Single Flight by id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var flight = await _service.GetByIdAsync(id);
            if (flight == null) return NotFound();
            return Ok(flight.ToDto());
        }

        // POST: api/flights *Create Flight
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFlightDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var entity = dto.ToEntity();
            var created = await _service.CreateAsync(entity);

            _logger.LogInformation("Created new flight {FlightNumber}", created.FlightNumber);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created.ToDto());
        }

        // PUT: api/flights/{id} Update Flight data object
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFlightDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var current = await _service.GetByIdAsync(id);
            if (current is null) return NotFound();

            dto.ApplyToEntity(current);
            var ok = await _service.UpdateAsync(id, current);
            if (!ok) return NotFound(); // defensive

            _logger.LogInformation("Updated flight {Id}", id);
            return NoContent();
        }

        // DELETE: api/flights/{id} *Remove Flight from in memory DB
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();

            _logger.LogInformation("Deleted flight {Id}", id);
            return NoContent();
        }

        // GET: api/flights/search?airline=Qantas&departureAirport=AKL&fromDate=2025-06-01
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string? airline,
            [FromQuery] string? departureAirport,
            [FromQuery] string? arrivalAirport,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var results = await _service.SearchAsync(airline, departureAirport, arrivalAirport, fromDate, toDate);
            return Ok(results.Select(f => f.ToDto()));
        }
    }
}
