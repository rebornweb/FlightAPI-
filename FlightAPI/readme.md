# ✈️ Flight Information API

A .NET 8 Web API project for managing flight information.  
Implements CRUD operations, search functionality, DTO mapping, validation, logging, and automated tests.  

---

## 📌 Features
- **CRUD Endpoints** (`GET`, `POST`, `PUT`, `DELETE`) for flights.
- **Search Endpoint** with query parameters (airline, airports, date ranges).
- **Entity Framework Core** with an **InMemory database** for persistence.
- **DTO Layer** for clean API contracts, mapped to domain entities.
- **Validation** via `[Required]`, `[StringLength]`, and enum parsing.
- **Logging** using `ILogger<T>`.
- **Swagger/OpenAPI** for live documentation and testing.
- **Unit Tests** (xUnit + FluentAssertions) covering validation, DTO mapping, and service behavior.

---

## 📂 Project Structure
FlightApi/
├── Controllers/
│ └── FlightsController.cs
├── Data/
│ ├── AppDbContext.cs
│ ├── DbSeeder.cs
│ └── FlightInformation.csv
├── DTOs/
│ ├── CreateFlightDto.cs
│ ├── UpdateFlightDto.cs
│ └── FlightDto.cs
├── Extensions/
│ └── FlightMappingExtensions.cs
├── Models/
│ ├── Flight.cs
│ └── FlightStatus.cs
├── Services/
│ ├── Interfaces/
│ │ └── IFlightService.cs
│ └── FlightService.cs
└── Program.cs

FlightApi.Tests/
└── FlightDtoTests.cs


- **Models/** → EF Core entities (database schema).  
- **DTOs/** → API contracts (what clients send/receive).  
- **Extensions/** → mapping between DTOs ↔ Entities.  
- **Services/** → business logic & data access using EF Core.  
- **Tests/** → unit tests for DTOs, validation, and mappings.  

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Clone & Build

---
Evaluation Alignment

Code organization & structure → clean separation of concerns.

.NET 8 features → minimal hosting model, EF Core InMemory, nullable annotations.

RESTful principles → resource-based routes, proper HTTP verbs & status codes.

Tests → DTO validation + mapping coverage.

SOLID → service abstraction (IFlightService), lean controller, single responsibility.

Readability → clear folder structure, DTO/Entity split, extension methods for mapping.


Request:

{
  "flightNumber": "NZ123",
  "airline": "Air New Zealand",
  "departureAirport": "AKL",
  "arrivalAirport": "SYD",
  "departureTime": "2025-08-26T10:00:00Z",
  "arrivalTime": "2025-08-26T12:00:00Z",
  "status": "Scheduled"
}


Response:

{
  "id": 5,
  "flightNumber": "NZ123",
  "airline": "Air New Zealand",
  "departureAirport": "AKL",
  "arrivalAirport": "SYD",
  "departureTime": "2025-08-26T10:00:00Z",
  "arrivalTime": "2025-08-26T12:00:00Z",
  "status": "Scheduled"
}