# Architecture

## Overview

The Hotel Booking System is a monolithic full-stack application with a clean separation of concerns inside a single Git repository.

```
HotelBookingSystem/
├── src/
│   ├── backend/HotelBooking.API/      .NET 9 Web API
│   └── frontend/hotel-booking-ui/     React 19 + Vite
├── docs/                              Documentation
├── database/                          SQL migration scripts
├── docker/                            Docker Compose
└── README.md
```

## Backend Layer Architecture

```
HTTP Request
    │
    ▼
Controllers (HTTP boundary)
    │   Validates model state, maps DTOs, returns ApiResponse<T>
    ▼
Services (business logic)
    │   Orchestrates, validates business rules, maps Entities ↔ DTOs
    ▼
Repositories (data access interface)
    │   IHotelRepository / IRoomRepository
    ▼
Implementations
    ├── JsonHotelRepository     (active — reads/writes Data/hotels.json)
    ├── JsonRoomRepository      (active — reads/writes Data/rooms.json)
    ├── MySqlHotelRepository    (ready — EF Core + Pomelo)
    └── MySqlRoomRepository     (ready — EF Core + Pomelo)
```

### Folder Map

| Folder | Purpose |
|---|---|
| `Controllers/` | HTTP entry points. Thin — only model validation and response formatting. |
| `Services/` | All business logic lives here. Never references HTTP or data format. |
| `Repositories/Interfaces/` | Contracts. Services depend only on these. |
| `Repositories/Json/` | JSON file implementation (active datasource). |
| `Repositories/MySql/` | MySQL/EF Core implementation (swap-in ready). |
| `Models/Entities/` | Plain C# classes mapped to JSON or database tables. |
| `Models/DTOs/` | Request/response shapes with validation attributes. |
| `Data/` | JSON data files + AppDbContext + DatabaseSeeder. |
| `Middleware/` | Global exception handler. |
| `Helpers/` | `ApiResponse<T>` — uniform envelope for all API responses. |
| `Extensions/` | `DependencyInjection.cs` — all DI registrations in one place. |

## Frontend Architecture

```
src/
├── services/        API clients (axios wrappers per resource)
├── components/      Reusable presentational components
└── pages/           Route-level pages (Hotels, Rooms, Search)
```

React Router handles client-side routing. Vite proxies `/api/*` to the backend during development.

## Dependency Flow

```
Page → Service → apiClient (axios) → Backend API
```

Pages never call axios directly. All HTTP logic is isolated inside the service layer.

## Data Flow (JSON mode)

```
POST /api/hotel
  → HotelController.Create()
  → HotelService.CreateHotelAsync()
  → JsonHotelRepository.AddAsync()
  → reads Data/hotels.json → appends → writes Data/hotels.json
  → returns Hotel entity
  → wrapped in ApiResponse<Hotel>
  → 201 Created
```
