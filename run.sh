#!/bin/bash

# ==========================================
# HotelBookingSystem — Run Script
# Starts .NET 9 Backend + React Frontend
# ==========================================

# Do NOT use set -e here — background processes would trigger early exit

BACKEND_PORT=5000
FRONTEND_PORT=5173

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
BACKEND_PATH="$ROOT_DIR/src/backend/HotelBooking.API"
FRONTEND_PATH="$ROOT_DIR/src/frontend/hotel-booking-ui"

BACKEND_PID=""
FRONTEND_PID=""

# ==========================================
# Cleanup — kills both processes on exit
# ==========================================
cleanup() {
    echo ""
    echo "Stopping services..."

    if [ -n "$BACKEND_PID" ] && kill -0 "$BACKEND_PID" 2>/dev/null; then
        kill "$BACKEND_PID"
        echo "  Backend stopped (PID $BACKEND_PID)"
    fi

    if [ -n "$FRONTEND_PID" ] && kill -0 "$FRONTEND_PID" 2>/dev/null; then
        kill "$FRONTEND_PID"
        echo "  Frontend stopped (PID $FRONTEND_PID)"
    fi

    echo "Done."
}

trap cleanup EXIT INT TERM

# ==========================================
# Validate paths
# ==========================================
if [ ! -d "$BACKEND_PATH" ]; then
    echo "ERROR: Backend folder not found: $BACKEND_PATH"
    exit 1
fi

if [ ! -d "$FRONTEND_PATH" ]; then
    echo "ERROR: Frontend folder not found: $FRONTEND_PATH"
    exit 1
fi

echo "=========================================="
echo "  HotelBookingSystem"
echo "=========================================="

# ==========================================
# Backend
# ==========================================
echo ""
echo "[Backend] Restoring packages..."
cd "$BACKEND_PATH"
dotnet restore --nologo -v q

echo "[Backend] Building..."
dotnet build --no-restore --nologo -v q

echo "[Backend] Starting on http://localhost:$BACKEND_PORT ..."
dotnet run --no-build --no-launch-profile --urls="http://localhost:$BACKEND_PORT" &
BACKEND_PID=$!

# Wait until backend is accepting connections (up to 20 seconds)
echo "[Backend] Waiting for API to be ready..."
for i in $(seq 1 20); do
    if curl -s -o /dev/null -w "%{http_code}" "http://localhost:$BACKEND_PORT/swagger/index.html" 2>/dev/null | grep -qE "^(200|301|302)$"; then
        echo "[Backend] Ready."
        break
    fi
    sleep 1
done

# ==========================================
# Frontend
# ==========================================
echo ""
echo "[Frontend] Setting up..."
cd "$FRONTEND_PATH"

if [ ! -d "node_modules" ]; then
    echo "[Frontend] Installing dependencies..."
    npm install --silent
fi

echo "[Frontend] Starting on http://localhost:$FRONTEND_PORT ..."
npm run dev &
FRONTEND_PID=$!

# ==========================================
# Ready
# ==========================================
echo ""
echo "=========================================="
echo "  Application Running"
echo ""
echo "  Backend  ->  http://localhost:$BACKEND_PORT"
echo "  Swagger  ->  http://localhost:$BACKEND_PORT/swagger"
echo "  Frontend ->  http://localhost:$FRONTEND_PORT"
echo ""
echo "  Press CTRL+C to stop both servers"
echo "=========================================="

# Keep script alive — wait for both background jobs
wait
