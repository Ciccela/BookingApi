# Booking API

A simple ASP.NET Core Web API for managing rooms and bookings.

This project was built as a portfolio project to practice:
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RESTful API design
- Swagger / OpenAPI
- validation and booking conflict handling

## Features

- Create and view rooms
- Create and view bookings
- Delete bookings
- Prevent double-booking for the same room
- Validate that booking start time is earlier than end time
- Seed initial room data automatically
- Swagger UI for testing endpoints

## Tech Stack

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger / Swashbuckle

## Project Structure

```text
BookingApi/
│
├── Controllers/
├── Data/
├── DTOs/
├── Models/
├── Services/
├── Program.cs
└── README.md
```

## API Endpoints

### Rooms
- `GET /api/rooms`
- `GET /api/rooms/{id}`
- `POST /api/rooms`

### Bookings
- `GET /api/bookings`
- `GET /api/bookings/{id}`
- `POST /api/bookings`
- `DELETE /api/bookings/{id}`

## Booking Rules

The API prevents overlapping bookings for the same room.

A booking is rejected if:
- the room does not exist
- the start time is later than or equal to the end time
- the selected room is already booked during the requested time

## Seed Data

When the application starts, it seeds the database with example rooms if none exist:

- Alpha Room
- Beta Room
- Gamma Room

## Getting Started

### 1. Clone the repository
```bash
git clone <your-repository-url>
```

### 2. Open the project in Visual Studio

Open the solution and restore NuGet packages if needed.

### 3. Update the connection string

Set your SQL Server connection string in:

`appsettings.json`

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BookingApiDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### 4. Run migrations

Use the Package Manager Console in Visual Studio:

```powershell
Add-Migration InitialCreate
Update-Database
```

### 5. Run the project

Start the application and open Swagger to test the API.

## Example Booking Request

```json
{
  "roomId": 1,
  "customerName": "Cecilia",
  "startTime": "2026-06-02T09:00:00",
  "endTime": "2026-06-02T10:00:00"
}
```

## Future Improvements

Possible next steps for the project:
- Update existing bookings
- Add unit tests
- Add filtering by date or room
- Add authentication and authorization
- Add global error handling
- Add integration tests

## Purpose

This project was created to strengthen backend development skills in C# and .NET, and to serve as a GitHub portfolio project.