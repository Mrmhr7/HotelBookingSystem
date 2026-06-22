# MySQL Migration Plan

This guide covers switching the active datasource from JSON files to MySQL.

## Prerequisites

- MySQL 8.0+ running locally or in Docker
- .NET EF Core CLI: `dotnet tool install --global dotnet-ef`

## Step 1 — Configure Connection String

Open `src/backend/HotelBooking.API/appsettings.json` and set:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=HotelBookingDb;User=root;Password=yourpassword;"
  }
}
```

## Step 2 — Swap Repository Registrations

Open `src/backend/HotelBooking.API/Extensions/DependencyInjection.cs`.

Comment out the JSON lines and uncomment the MySQL lines:

```csharp
// Comment these out:
// services.AddScoped<IHotelRepository, JsonHotelRepository>();
// services.AddScoped<IRoomRepository, JsonRoomRepository>();

// Uncomment these:
services.AddScoped<IHotelRepository, MySqlHotelRepository>();
services.AddScoped<IRoomRepository, MySqlRoomRepository>();
```

## Step 3 — Create and Apply Migrations

```bash
cd src/backend/HotelBooking.API

# Create the initial migration
dotnet ef migrations add InitialCreate

# Apply to the database
dotnet ef database update
```

## Step 4 — Seed the Database

```bash
dotnet run -- seed
```

This runs `DatabaseSeeder.SeedAsync()`, which:
1. Applies any pending migrations
2. Inserts 3 sample hotels (Hotel Paradise, Hotel Royal, Hotel Grand)
3. Inserts 9 sample rooms with varied availability windows

## Step 5 — Verify

Start the API and open Swagger at http://localhost:5000/swagger.
Run `GET /api/hotel` — you should see the 3 seeded hotels.

## Rollback

To go back to JSON, reverse Step 2 (swap the repository registrations back).
The JSON files in `Data/` are untouched by the migration.
