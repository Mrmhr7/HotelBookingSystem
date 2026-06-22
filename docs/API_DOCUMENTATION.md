# API Documentation

Base URL: `http://localhost:5000/api`

All responses follow the envelope:
```json
{
  "success": true,
  "message": "Human readable message",
  "data": { ... }
}
```

---

## Hotels

### GET /api/hotel
Returns all hotels.

**Response 200**
```json
{
  "success": true,
  "message": "Hotels retrieved successfully.",
  "data": [
    { "hotelId": 1, "hotelName": "Hotel Paradise", "address": "...", "image": "..." }
  ]
}
```

### GET /api/hotel/{id}
Returns a single hotel.

**Response 200** — hotel object  
**Response 404** — not found

### POST /api/hotel
Creates a hotel.

**Request Body**
```json
{
  "hotelName": "Hotel Paradise",
  "address": "123 Ocean Drive, Miami, FL",
  "image": "https://example.com/image.jpg"
}
```

**Response 201** — created hotel  
**Response 400** — validation error

### PUT /api/hotel/{id}
Updates a hotel. Same body as POST.

**Response 200** — updated hotel  
**Response 404** — not found  
**Response 400** — validation error

### DELETE /api/hotel/{id}
Deletes a hotel.

**Response 200** — success  
**Response 404** — not found

---

## Rooms

### GET /api/room
Returns all rooms.

### GET /api/room/hotel/{hotelId}
Returns all rooms for a specific hotel.

### GET /api/room/{id}
Returns a single room.

### POST /api/room
Creates a room.

**Request Body**
```json
{
  "hotelId": 1,
  "roomTitle": "Ocean View Suite",
  "fromDate": "2025-01-01T00:00:00",
  "toDate": "2025-12-31T00:00:00",
  "rentPerDay": 250.00
}
```

**Response 201** — created room  
**Response 400** — validation error or toDate ≤ fromDate  
**Response 404** — hotel not found

### PUT /api/room/{id}
Updates a room. Same body as POST.

### DELETE /api/room/{id}
Deletes a room.

---

## Search

### GET /api/search?fromDate=&toDate=

Search for hotels that have rooms available for the entire requested date range.

**Availability rule:**
```
requestedFromDate >= room.FromDate  AND  requestedToDate <= room.ToDate
```

**Query Parameters**

| Parameter | Type | Example |
|---|---|---|
| fromDate | datetime | 2025-07-01 |
| toDate | datetime | 2025-07-10 |

**Response 200**
```json
{
  "success": true,
  "message": "Search completed successfully.",
  "data": [
    {
      "hotelId": 1,
      "hotelName": "Hotel Paradise",
      "address": "123 Ocean Drive, Miami, FL",
      "image": "https://...",
      "availableRooms": [
        {
          "roomId": 1,
          "roomTitle": "Ocean View Suite",
          "rentPerDay": 250.00,
          "numberOfDays": 9,
          "totalCost": 2250.00
        }
      ]
    }
  ]
}
```

**Response 400** — missing or invalid dates

**TotalCost formula:** `numberOfDays × rentPerDay`  
`numberOfDays` = `(toDate − fromDate).Days`
