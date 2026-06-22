# Database Design

## Current Storage: JSON Files

### Data/hotels.json

```json
[
  {
    "HotelId": 1,
    "HotelName": "Hotel Paradise",
    "Address": "123 Ocean Drive, Miami, FL 33139",
    "Image": "https://..."
  }
]
```

| Field | Type | Description |
|---|---|---|
| HotelId | int | Auto-increment primary key |
| HotelName | string | Name of the hotel (max 200) |
| Address | string | Full address (max 500) |
| Image | string | Image URL (max 1000) |

### Data/rooms.json

```json
[
  {
    "RoomId": 1,
    "HotelId": 1,
    "RoomTitle": "Ocean View Suite",
    "FromDate": "2025-01-01T00:00:00",
    "ToDate": "2025-12-31T00:00:00",
    "RentPerDay": 250.00
  }
]
```

| Field | Type | Description |
|---|---|---|
| RoomId | int | Auto-increment primary key |
| HotelId | int | Foreign key → Hotel |
| RoomTitle | string | Room name (max 200) |
| FromDate | datetime | Start of availability window |
| ToDate | datetime | End of availability window |
| RentPerDay | decimal | Cost per night |

### Relationship

```
Hotel 1 ──── ∞ Room
(One hotel has many rooms)
```

---

## Future Storage: MySQL Tables

### Hotels table

```sql
CREATE TABLE Hotels (
    HotelId   INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
    HotelName VARCHAR(200) NOT NULL,
    Address   VARCHAR(500) NOT NULL,
    Image     VARCHAR(1000) NOT NULL
);
```

### Rooms table

```sql
CREATE TABLE Rooms (
    RoomId     INT            NOT NULL AUTO_INCREMENT PRIMARY KEY,
    HotelId    INT            NOT NULL,
    RoomTitle  VARCHAR(200)   NOT NULL,
    FromDate   DATETIME       NOT NULL,
    ToDate     DATETIME       NOT NULL,
    RentPerDay DECIMAL(10,2)  NOT NULL,
    CONSTRAINT FK_Rooms_Hotels FOREIGN KEY (HotelId)
        REFERENCES Hotels(HotelId) ON DELETE CASCADE
);
```

The `AppDbContext` and EF Core entity configurations in `Data/AppDbContext.cs` match this schema exactly.
