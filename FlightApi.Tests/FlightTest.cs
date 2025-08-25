using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using FlightApi.DTOs;
using FlightApi.Extensions;
using FlightApi.Models;
using Xunit;

namespace FlightApi.Tests
{
    public class FlightDtoTests
    {
        // ---- Helpers ----
        private static IList<ValidationResult> Validate(object instance)
        {
            var ctx = new ValidationContext(instance);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(instance, ctx, results, validateAllProperties: true);
            return results;
        }

        // ---------- Create DTO validation ----------

        [Fact]
        public void CreateFlightDto_WithValidFields_PassesValidation()
        {
            var dto = new CreateFlightDto
            {
                FlightNumber = "NZ123",
                Airline = "Air New Zealand",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = new DateTime(2025, 8, 26, 10, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2025, 8, 26, 12, 0, 0, DateTimeKind.Utc),
                Status = "Scheduled" // expecting string-based status per your current DTO
            };

            var results = Validate(dto);

            Assert.Empty(results);
        }

        [Fact]
        public void CreateFlightDto_MissingRequiredFields_FailsValidation()
        {
            var dto = new CreateFlightDto(); // everything missing
            var results = Validate(dto);

            Assert.NotEmpty(results);
            // quick sanity on a couple of
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.ArrivalAirport)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.DepartureAirport)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.FlightNumber)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.Airline)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.DepartureTime)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.ArrivalTime)));
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.Status)));
        }

        [Theory]
        [InlineData("ABCDEFGHIJKLMNOP")] // > 10 chars for FlightNumber
        public void CreateFlightDto_StringLength_ValidationTriggers(string tooLongFlightNumber)
        {
            var dto = new CreateFlightDto
            {
                FlightNumber = tooLongFlightNumber, // [StringLength(10)]
                Airline = "Demo",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = DateTime.UtcNow,
                ArrivalTime = DateTime.UtcNow.AddHours(3),
                Status = "Scheduled"
            };

            var results = Validate(dto);

            Assert.Contains(results, r => r.MemberNames.Contains(nameof(CreateFlightDto.FlightNumber)));
        }

        // ---------- Mapping: DTO -> Entity ----------

        [Fact]
        public void ToEntity_ParsesEnumString_IgnoresCase()
        {
            var dto = new CreateFlightDto
            {
                FlightNumber = "NZ123",
                Airline = "Air NZ",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = DateTime.UtcNow,
                ArrivalTime = DateTime.UtcNow.AddHours(3),
                Status = "inair" // lower-case; mapping uses Enum.Parse(..., ignoreCase: true)
            };

            var entity = dto.ToEntity();

            Assert.Equal(FlightStatus.InAir, entity.Status);
            Assert.Equal(dto.FlightNumber, entity.FlightNumber);
            Assert.Equal(dto.Airline, entity.Airline);
        }

        [Fact]
        public void ToEntity_InvalidEnumString_ThrowsByDefault()
        {
            var dto = new CreateFlightDto
            {
                FlightNumber = "NZ123",
                Airline = "Air NZ",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = DateTime.UtcNow,
                ArrivalTime = DateTime.UtcNow.AddHours(3),
                Status = "Active" // not in {Scheduled, Delayed, Cancelled, InAir, Landed}
            };

            Assert.Throws<ArgumentException>(() => dto.ToEntity());
        }

        // ---------- Mapping: Entity -> DTO ----------

        [Fact]
        public void ToDto_MapsEnum_ToString()
        {
            var entity = new Flight
            {
                Id = 42,
                FlightNumber = "NZ042",
                Airline = "Air NZ",
                DepartureAirport = "AKL",
                ArrivalAirport = "SYD",
                DepartureTime = new DateTime(2025, 6, 1, 8, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2025, 6, 1, 10, 0, 0, DateTimeKind.Utc),
                Status = FlightStatus.Scheduled
            };

            var dto = entity.ToDto();

            Assert.Equal("Scheduled", dto.Status);
            Assert.Equal(entity.Id, dto.Id);
            Assert.Equal(entity.FlightNumber, dto.FlightNumber);
        }

        // ---------- Mapping: Update DTO -> existing Entity ----------

        [Fact]
        public void ApplyToEntity_Overwrites_AllRelevantFields()
        {
            var entity = new Flight
            {
                Id = 7,
                FlightNumber = "OLD1",
                Airline = "OldAir",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = DateTime.UtcNow,
                ArrivalTime = DateTime.UtcNow.AddHours(3),
                Status = FlightStatus.Delayed
            };

            var dto = new UpdateFlightDto
            {
                FlightNumber = "NEW1",
                Airline = "NewAir",
                DepartureAirport = "CHC",
                ArrivalAirport = "SYD",
                DepartureTime = entity.DepartureTime.AddHours(1),
                ArrivalTime = entity.ArrivalTime.AddHours(1),
                Status = "Landed"
            };

            // act
            dto.ApplyToEntity(entity);

            Assert.Equal("NEW1", entity.FlightNumber);
            Assert.Equal("NewAir", entity.Airline);
            Assert.Equal("CHC", entity.DepartureAirport);
            Assert.Equal("SYD", entity.ArrivalAirport);
            Assert.Equal(FlightStatus.Landed, entity.Status);
        }

        [Fact]
        public void ApplyToEntity_InvalidStatus_Throws()
        {
            var entity = new Flight { Status = FlightStatus.Scheduled };
            var dto = new UpdateFlightDto
            {
                FlightNumber = "X",
                Airline = "Y",
                DepartureAirport = "AKL",
                ArrivalAirport = "BNE",
                DepartureTime = DateTime.UtcNow,
                ArrivalTime = DateTime.UtcNow.AddHours(3),
                Status = "Active" // invalid
            };

            Assert.Throws<ArgumentException>(() => dto.ApplyToEntity(entity));
        }

        // ---------- OPTIONAL: If you switch DTO.Status to FlightStatus enum ----------

        [Fact]
        public void WhenDtoStatusIsEnum_ModelBindingWouldLimitValues()
        {
            // This test documents intention: if DTO uses FlightStatus (enum) instead of string,
            // invalid values are blocked at model binding time (400), not in mapper.
            // Nothing to assert here—keep for reference or switch to integration tests.
            Assert.True(true);
        }
    }
}
