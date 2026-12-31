using EventPlatform.Api.Catalog;
using EventPlatform.Api.Inventory;
using EventPlatform.Api.Organizers;
using EventPlatform.Api.Persistence;
using EventPlatform.Api.Reservations;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddDbContext<PlatformDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Platform")));
builder.Services.AddScoped<IEventCatalog, PostgresEventCatalog>();
builder.Services.AddScoped<IOrganizerDirectory, PostgresOrganizerDirectory>();
builder.Services.AddScoped<ITicketTierCatalog, PostgresTicketTierCatalog>();
builder.Services.AddScoped<IHoldService, PostgresHoldService>();
builder.Services.AddHostedService<HoldExpirationWorker>();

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

app.MapControllers();

app.Run();
