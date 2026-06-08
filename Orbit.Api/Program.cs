using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Orbit.Api.Data;
using Orbit.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddDbContext<OrbitDbContext>(options =>
{
    var sqliteConnection = builder.Configuration.GetConnectionString("DefaultConnection")
                           ?? "Data Source=orbit.db";

    options.UseSqlite(sqliteConnection);
});

builder.Services.AddScoped<IDecisionEngineService, DecisionEngineService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Mobile", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Mobile");

app.UseAuthorization();

app.MapControllers();

// Garante a execução do Seed passando os serviços do app e as configurações do builder
await DatabaseSeeder.SeedAsync(app.Services, app.Configuration);

app.Run();