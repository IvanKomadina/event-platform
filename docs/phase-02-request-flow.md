# Phase 2 — ASP.NET Core request flow

This phase introduces controllers and dependency injection using a read-only event catalog. The catalog contains sample data in memory. PostgreSQL persistence comes later.

## 1. Start with `Program.cs`

`WebApplication.CreateBuilder(args)` creates the application builder and loads configuration. `AddControllers()` registers the services needed by controllers. `AddSingleton<IEventCatalog, SampleEventCatalog>()` tells the dependency injection container which implementation to provide for `IEventCatalog`.

`builder.Build()` creates the app. `UseCors()` applies the existing local frontend policy and `MapControllers()` maps controller routes. `Run()` starts the host and waits for requests.

The host reads `appsettings.json` for logging levels. The local URL in `Properties/launchSettings.json` is used by `dotnet run` with the development launch profile.

## 2. Follow a request

For `GET /api/events`, ASP.NET Core matches the route on `EventsController`, creates the controller, and supplies its `IEventCatalog` dependency. `GetAll()` calls the catalog and returns `200 OK` with JSON.

For `GET /api/events/{id}`, the route accepts a GUID. `GetById()` asks the catalog for that ID. A matching event returns `200 OK` and an unknown ID returns `404 Not Found`.

## 3. Read the types

- `EventSummary` defines the response fields sent to the client.
- `IEventCatalog` defines the operations the controller needs.
- `SampleEventCatalog` supplies the temporary in-memory implementation. Its read-only collection can be shared by the singleton service.
- `HealthController` preserves the health endpoint used by the React page.

## 4. Try the endpoints

From the repository root, start the API with `dotnet run --project src/EventPlatform.Api`.

Open `http://localhost:5080/api/events` in a browser. Copy an ID from the response into `http://localhost:5080/api/events/{id}`. Use a different valid GUID to see the 404 response.

The `src/EventPlatform.Api/EventPlatform.Api.http` file contains the same requests for editors with an HTTP client.

## 5. What changes later

The controller depends on the interface, so a database implementation can replace the sample catalog when persistence is introduced. Event creation and organizer management will be added in later phases.
