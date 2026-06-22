# Hotel Booking System — Documentation Index

| Document | Description |
|---|---|
| [ARCHITECTURE.md](ARCHITECTURE.md) | Folder structure and layer responsibilities |
| [API_DOCUMENTATION.md](API_DOCUMENTATION.md) | Full REST API reference |
| [DATABASE_DESIGN.md](DATABASE_DESIGN.md) | Entity schema and relationships |
| [MYSQL_MIGRATION_PLAN.md](MYSQL_MIGRATION_PLAN.md) | Step-by-step JSON → MySQL migration |
| [SEEDING_GUIDE.md](SEEDING_GUIDE.md) | How to seed the MySQL database |
| [SETUP_GUIDE.md](SETUP_GUIDE.md) | Local development setup |

## Quick Start

```bash
# Backend (port 5000)
cd src/backend/HotelBooking.API
dotnet restore
dotnet run

# Frontend (port 5173)
cd src/frontend/hotel-booking-ui
npm install
npm run dev
```

Open http://localhost:5173 in your browser.
Swagger UI: http://localhost:5000/swagger
