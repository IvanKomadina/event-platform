# Phase 4 — PostgreSQL and events

Organizer profiles and events now live in PostgreSQL. The initial migration creates both tables and adds a sample organizer and two events.

## 1. Follow the data model

`OrganizerEntity` and `EventEntity` describe the stored rows. Each event has an `OrganizerId` that refers to an organizer. `PlatformDbContext` configures the tables, field lengths, and relationship.

The API still returns contract types such as `EventSummary`. The catalog projects database rows into these response types.

## 2. Follow the request

For `POST /api/events`, the controller receives a `CreateEventRequest` and calls `PostgresEventCatalog`. The catalog checks that the organizer exists, creates an event row, and calls `SaveChangesAsync`. The controller returns 201 with the new event location. An unknown organizer receives 400.

The catalog and directory are scoped services. Each request gets a database context for its work. Queries use `AsNoTracking` when they only read data.

## 3. Understand migrations

The files in `Persistence/Migrations` describe the initial schema and its model snapshot. Entity Framework records applied migrations in the database. Review the migration's `Up` method to see table creation, sample rows, and the relationship index.

## 4. Run locally

From the repository root in PowerShell, start PostgreSQL and apply the migration.

```powershell
docker compose up -d --wait postgres
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/EventPlatform.Api
dotnet run --project src/EventPlatform.Api
```

The project container uses host port 55432. The development connection is in `appsettings.Development.json` and matches the Compose settings. The Docker volume retains rows across container restarts.

Open `http://localhost:5080/api/events` to see the sample events. Use `Events.http` to create an event and `Organizers.http` to create an organizer. Copy an organizer ID into the event request when using a new organizer.

Ticket tiers, seats, and standing capacity will be modeled in the next phase.
