# Gather — Event Platform

A learning project for building an event booking platform with ASP.NET Core, React + TypeScript, and PostgreSQL.

Organizers will be able to publish seated or general-admission events. Attendees will reserve seats or capacity for a short checkout window, see availability updates, and receive a digital ticket after simulated checkout.

## Project layout

```text
src/
  EventPlatform.Api/   ASP.NET Core HTTP API
  EventPlatform.Web/   React + TypeScript client
docker-compose.yml     Local PostgreSQL service
```

## Prerequisites

- .NET 10 SDK
- Node.js 22.12 or newer
- Docker Desktop (for the PostgreSQL container)

## Run the project

Start PostgreSQL and apply the initial migration:

```powershell
docker compose up -d --wait postgres
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/EventPlatform.Api
```

Start the API in a terminal:

```powershell
dotnet run --project src/EventPlatform.Api
```

The API listens at `http://localhost:5080`. Its first endpoint is `GET /api/health`.
Phase 2 also adds `GET /api/events` and `GET /api/events/{id}` using sample data.
See the [request flow walkthrough](docs/phase-02-request-flow.md) for a guided review.

Start the web app in a second terminal:

```powershell
cd src/EventPlatform.Web
npm install
npm run dev
```

Open the local address printed by Vite (normally `http://localhost:5173`). The page checks the API health endpoint and displays its connection state.

## Learning phases

1. Project foundation and local development setup.
2. ASP.NET Core request flow and API fundamentals.
3. Organizer profiles.
4. PostgreSQL persistence and event creation.
5. Ticket tiers, seats, and standing capacity.
6. Temporary holds and expiration cleanup.
7. Simulated checkout, bookings, and ticket codes.
8. Live availability updates.

We’ll keep each phase small enough to review before moving on. PostgreSQL stores organizers and events. See the [Phase 4 walkthrough](docs/phase-04-postgres-events.md) for the model, migration, and example requests.

See the [organizer profile walkthrough](docs/phase-03-organizer-profiles.md) and src/EventPlatform.Api/Organizers.http for example requests.

See the [Phase 5 walkthrough](docs/phase-05-ticket-inventory.md) and src/EventPlatform.Api/TicketTiers.http for ticket inventory examples.

Read the [Phase 6 walkthrough](docs/phase-06-temporary-holds.md) and use src/EventPlatform.Api/Holds.http to explore reservations.
