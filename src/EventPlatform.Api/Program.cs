var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

app.MapGet("/api/health", () => Results.Ok(new ApiHealthResponse(
    Status: "healthy",
    Service: "event-platform-api")));

app.Run();

internal sealed record ApiHealthResponse(string Status, string Service);
