using Microsoft.EntityFrameworkCore;
using ParkingSystem.Core.Entities;
using ParkingSystem.Core.Interfaces;
using ParkingSystem.Infrastructure.Data;

namespace ParkingSystem.Infrastructure.Repositories;

public class PriceTableRepository : IPriceTableRepository
{
    private readonly ParkingDbContext _context;

    public PriceTableRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<PriceTable?> GetByIdAsync(int id)
    {
        return await _context.PriceTables
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PriceTable?> GetActiveByDateAsync(
        DateOnly date)
    {
        return await _context.PriceTables
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.StartDate <= date &&
                p.EndDate >= date);
    }

    public async Task<List<PriceTable>> GetAllAsync()
    {
        return await _context.PriceTables
            .AsNoTracking()
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
    }

    public async Task<bool> HasOverlappingPeriodAsync(
        DateOnly startDate,
        DateOnly endDate,
        int? excludeId = null)
    {
        return await _context.PriceTables.AnyAsync(p =>
            p.StartDate <= endDate &&
            p.EndDate >= startDate &&
            (!excludeId.HasValue || p.Id != excludeId.Value));
    }

    public async Task AddAsync(PriceTable priceTable)
    {
        await _context.PriceTables.AddAsync(priceTable);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PriceTable priceTable)
    {
        _context.PriceTables.Update(priceTable);
        await _context.SaveChangesAsync();
    }
}