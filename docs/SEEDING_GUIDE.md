# Seeding Guide

## JSON Mode (default — no seeding needed)

The JSON data files ship pre-populated with sample data:

- `src/backend/HotelBooking.API/Data/hotels.json` — 3 hotels
- `src/backend/HotelBooking.API/Data/rooms.json` — 9 rooms

No action required. Run `dotnet run` and the data is available immediately.

## MySQL Mode

After completing the MySQL migration (see `MYSQL_MIGRATION_PLAN.md`):

```bash
cd src/backend/HotelBooking.API
dotnet run -- seed
```

### What the seeder does

1. Calls `context.Database.MigrateAsync()` — creates the database and applies all pending migrations.
2. Checks if data already exists. If so, it exits without duplicating.
3. Inserts three hotels:
   - Hotel Paradise — Miami, FL
   - Hotel Royal — New York, NY
   - Hotel Grand — Los Angeles, CA
4. Inserts nine rooms across the three hotels with varied date ranges and prices.

### Sample room availability windows

| Room | Hotel | From | To | $/day |
|---|---|---|---|---|
| Ocean View Suite | Paradise | Jan 1 | Dec 31 | $250 |
| Deluxe Double Room | Paradise | Mar 1 | Nov 30 | $150 |
| Family Suite | Paradise | Jun 1 | Aug 31 | $350 |
| Executive Suite | Royal | Jan 1 | Dec 31 | $400 |
| Standard Room | Royal | Apr 1 | Oct 31 | $120 |
| Penthouse Suite | Royal | Jul 1 | Sep 30 | $750 |
| Hollywood Suite | Grand | Jan 1 | Dec 31 | $300 |
| Classic Room | Grand | Feb 1 | Nov 30 | $100 |
| Poolside Cabana | Grand | May 1 | Sep 30 | $200 |

### Re-seeding

The seeder skips if data exists. To re-seed, truncate the tables first:

```sql
DELETE FROM Rooms;
DELETE FROM Hotels;
```

Then run `dotnet run -- seed` again.
