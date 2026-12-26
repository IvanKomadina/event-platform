using EventPlatform.Api.Catalog;
using EventPlatform.Api.Organizers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IEventCatalog, SampleEventCatalog>();
builder.Services.AddSingleton<IOrganizerDirectory, InMemoryOrganizerDirectory>();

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
