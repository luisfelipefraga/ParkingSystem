using Microsoft.EntityFrameworkCore;
using ParkingSystem.API.Middlewares;
using ParkingSystem.Core.Calculators;
using ParkingSystem.Core.Interfaces;
using ParkingSystem.Core.Services;
using ParkingSystem.Infrastructure.Data;
using ParkingSystem.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ParkingDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IParkingRepository, ParkingRepository>();
builder.Services.AddScoped<IPriceTableRepository, PriceTableRepository>();

builder.Services.AddScoped<ParkingService>();
builder.Services.AddScoped<PriceTableService>();

builder.Services.AddSingleton<ParkingCalculator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");

app.MapControllers();

app.Run();