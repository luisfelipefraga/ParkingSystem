using Microsoft.EntityFrameworkCore;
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();