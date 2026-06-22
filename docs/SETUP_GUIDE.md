# Setup Guide

## Requirements

| Tool | Version |
|---|---|
| .NET SDK | 9.0+ |
| Node.js | 20+ |
| npm | 10+ |
| MySQL (optional) | 8.0+ |

## Running the Backend

```bash
cd src/backend/HotelBooking.API
dotnet restore
dotnet run
```

The API starts on **http://localhost:5000**.  
Swagger UI: **http://localhost:5000/swagger**

The API uses JSON file storage by default — no database setup needed.

## Running the Frontend

```bash
cd src/frontend/hotel-booking-ui
npm install
npm run dev
```

The frontend starts on **http://localhost:5173**.

Vite proxies all `/api/*` requests to `http://localhost:5000` automatically.
Make sure the backend is running before opening the UI.

## Running Both Together

Open two terminals:

**Terminal 1 — Backend**
```bash
cd src/backend/HotelBooking.API && dotnet run
```

**Terminal 2 — Frontend**
```bash
cd src/frontend/hotel-booking-ui && npm run dev
```

## Environment Configuration

### Backend — appsettings.json

| Key | Default | Description |
|---|---|---|
| `AllowedOrigins` | `http://localhost:5173` | CORS allowed origin |
| `JsonStorage:HotelsFile` | `Data/hotels.json` | Path to hotels JSON |
| `JsonStorage:RoomsFile` | `Data/rooms.json` | Path to rooms JSON |
| `ConnectionStrings:DefaultConnection` | `""` | MySQL connection string (leave empty for JSON mode) |

### Frontend — vite.config.ts

The proxy target defaults to `http://localhost:5000`.
If you change the backend port, update the `proxy.target` in `vite.config.ts`.

## Production Build

```bash
# Backend
cd src/backend/HotelBooking.API
dotnet publish -c Release -o ./publish

# Frontend
cd src/frontend/hotel-booking-ui
npm run build   # output in dist/
```
