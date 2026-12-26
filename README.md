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

Start PostgreSQL:

```powershell
docker compose up -d postgres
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
4. Event creation, ticket tiers, seats, and standing capacity.
5. Temporary holds, simulated checkout, bookings, and ticket codes.
6. Expiration, concurrency protection, and live availability updates.

We’ll keep each phase small enough to review before moving on. The PostgreSQL container is included now so the development environment is ready; database tables and application persistence will be introduced in a later phase.

See the [organizer profile walkthrough](docs/phase-03-organizer-profiles.md) and src/EventPlatform.Api/Organizers.http for example requests.
