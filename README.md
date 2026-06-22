# Hotel Booking System

A full-stack hotel booking application built with .NET 9 Web API and React 19.

## Tech Stack

**Backend:** .NET 9 · C# · REST API · Swagger · Clean Architecture · JSON storage (MySQL-ready)  
**Frontend:** React 19 · TypeScript · Vite · React Router · Axios · Tailwind CSS

## Quick Start

### Backend

```bash
cd src/backend/HotelBooking.API
dotnet restore
dotnet run
```

API runs at **http://localhost:5000**  
Swagger UI: **http://localhost:5000/swagger**

### Frontend

```bash
cd src/frontend/hotel-booking-ui
npm install
npm run dev
```

UI runs at **http://localhost:5173**

## Features

**Hotels**
- View all hotels with images
- Add, edit, delete hotels

**Rooms**
- View all rooms or filter by hotel
- Add, edit, delete rooms with date range and pricing

**Search**
- Enter check-in / check-out dates
- Returns hotels with available rooms and total booking cost

## Project Structure

```
HotelBookingSystem/
├── src/
│   ├── backend/HotelBooking.API/       .NET 9 Web API
│   │   ├── Controllers/                HTTP endpoints
│   │   ├── Services/                   Business logic
│   │   ├── Repositories/               Data access (JSON + MySQL)
│   │   ├── Models/                     Entities + DTOs
│   │   ├── Data/                       JSON files + EF DbContext
│   │   ├── Middleware/                 Global exception handler
│   │   ├── Helpers/                    ApiResponse<T> envelope
│   │   └── Extensions/                 DI registrations
│   └── frontend/hotel-booking-ui/      React app
│       └── src/
│           ├── pages/                  Hotels, Rooms, Search
│           ├── components/             HotelCard, RoomCard, Forms
│           └── services/               API client wrappers
├── docs/                               Full documentation
├── docker/                             docker-compose.yml
└── .gitignore
```

## Switching to MySQL

See [docs/MYSQL_MIGRATION_PLAN.md](docs/MYSQL_MIGRATION_PLAN.md) for the step-by-step guide.

Short version:
1. Set connection string in `appsettings.json`
2. Swap repository registrations in `Extensions/DependencyInjection.cs`
3. Run `dotnet ef migrations add InitialCreate && dotnet ef database update`
4. Run `dotnet run -- seed`

## API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | /api/hotel | List all hotels |
| POST | /api/hotel | Create hotel |
| PUT | /api/hotel/{id} | Update hotel |
| DELETE | /api/hotel/{id} | Delete hotel |
| GET | /api/room | List all rooms |
| GET | /api/room/hotel/{hotelId} | Rooms by hotel |
| POST | /api/room | Create room |
| PUT | /api/room/{id} | Update room |
| DELETE | /api/room/{id} | Delete room |
| GET | /api/search?fromDate=&toDate= | Search available rooms |

## Documentation

Full docs in the [docs/](docs/) folder:
- [Architecture](docs/ARCHITECTURE.md)
- [API Reference](docs/API_DOCUMENTATION.md)
- [Database Design](docs/DATABASE_DESIGN.md)
- [MySQL Migration](docs/MYSQL_MIGRATION_PLAN.md)
- [Seeding Guide](docs/SEEDING_GUIDE.md)
- [Setup Guide](docs/SETUP_GUIDE.md)
