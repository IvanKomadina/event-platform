# Phase 6 — Temporary holds

A hold reserves seats or standing capacity for eight minutes. A released or expired hold stops consuming inventory. Booking confirmation and live browser updates come in later phases.

## 1. Read the stored data

`ReservationHoldEntity` records the tier, quantity, creation time, expiry, and status. `HoldSeatEntity` links a seated hold to its seats. Standing holds have a quantity and no seat links.

`PlatformDbContext` defines the tables and indexes. The `TemporaryHolds` migration creates them.

## 2. Follow a hold request

`HoldsController` receives the request and calls `PostgresHoldService`. The service starts a transaction and locks the ticket tier row. Requests for the same tier take turns checking availability and creating holds. The service uses PostgreSQL's clock for the expiry time.

For seated tiers, the service checks that the requested seats belong to the tier and are available. For standing tiers, it compares the requested quantity with the remaining capacity. A successful request returns 201. An unavailable selection returns 409.

## 3. Understand expiration

Availability queries ignore holds whose expiry time has passed, even if cleanup has yet to run. `HoldExpirationWorker` checks every 15 seconds and marks expired holds in the database. A release changes an active hold to `Released`.

The worker runs inside the API process. If the API stops, expired holds still stop consuming availability when the API starts again.

## 4. Try the endpoints

| Method | Route | Purpose |
| --- | --- | --- |
| POST | `/api/events/{eventId}/ticket-tiers/{tierId}/holds` | Create a hold |
| GET | `/api/events/{eventId}/ticket-tiers/{tierId}/availability` | View available quantity and seat states |
| GET | `/api/holds/{holdId}` | Read a hold |
| DELETE | `/api/holds/{holdId}` | Release an active hold |

Apply the migration before starting the API.

```powershell
docker compose up -d --wait postgres
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/EventPlatform.Api
dotnet run --project src/EventPlatform.Api
```

Use `src/EventPlatform.Api/Holds.http` to try the requests. Copy the event's tier and seat IDs from the tier listing, then copy the hold ID from the creation response.
