# Phase 5 — Ticket inventory

An event can contain both seated and standing ticket tiers. A seated tier contains explicit row and seat numbers. A standing tier has a capacity entered by the organizer.

## 1. Read the model

Start with `InventoryType`, `TicketTierEntity`, and `EventSeatEntity`. Each tier belongs to an event. Each seat belongs to a tier and carries its event ID.

`PlatformDbContext` defines the relationships and indexes. The unique index on event ID, row label, and seat number prevents two tiers from using the same position in one event. Use distinct row labels such as `VIP-A` and `A` for separate sections.

Seated capacity is calculated from the number of submitted seats. Standing capacity is stored per tier. Multiple standing tiers have independent capacities, so organizers must allocate the total space across them.

## 2. Follow the request

`CreateTicketTierRequest` validates the price, currency format, and inventory fields. It requires seats for a seated tier and a capacity for a standing tier. `TicketTiersController` calls `PostgresTicketTierCatalog` to save the tier and its seats.

| Method | Route | Response |
| --- | --- | --- |
| GET | `/api/events/{eventId}/ticket-tiers` | Tiers and seats, or 404 for an unknown event |
| GET | `/api/events/{eventId}/ticket-tiers/{tierId}` | One tier or 404 |
| POST | `/api/events/{eventId}/ticket-tiers` | 201 for a new tier, 400 for invalid input, 409 for a duplicate seat position |

## 3. Apply the migration

From the repository root, start the database and apply pending migrations.

```powershell
docker compose up -d --wait postgres
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/EventPlatform.Api
dotnet run --project src/EventPlatform.Api
```

The `TicketInventory` migration creates `ticket_tiers` and `event_seats`. Refresh the tables under the public schema in pgAdmin to see them.

## 4. Try the requests

Open `src/EventPlatform.Api/TicketTiers.http` in an editor with an HTTP client. It contains seated and standing examples for the sample concert. Repeat the list request to see the saved inventory.

Reservations and sold counts will be added in a later phase. Capacity here describes the total inventory.
