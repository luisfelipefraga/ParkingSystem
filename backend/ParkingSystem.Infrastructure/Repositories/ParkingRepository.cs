using Microsoft.EntityFrameworkCore;
using ParkingSystem.Core.Entities;
using ParkingSystem.Core.Interfaces;
using ParkingSystem.Infrastructure.Data;

namespace ParkingSystem.Infrastructure.Repositories;

public class ParkingRepository : IParkingRepository
{
    private readonly ParkingDbContext _context;

    public ParkingRepository(ParkingDbContext context)
    {
        _context = context;
    }

    public async Task<ParkingStay?> GetActiveByPlateAsync(
        string licensePlate)
    {
        return await _context.ParkingStays
            .FirstOrDefaultAsync(p =>
                p.LicensePlate == licensePlate &&
                p.ExitTime == null);
    }

    public async Task<List<ParkingStay>> GetAllAsync()
    {
        return await _context.ParkingStays
            .AsNoTracking()
            .OrderByDescending(p => p.EntryTime)
            .ToListAsync();
    }

    public async Task<List<ParkingStay>> GetActiveAsync()
    {
        return await _context.ParkingStays
            .AsNoTracking()
            .Where(p => p.ExitTime == null)
            .OrderByDescending(p => p.EntryTime)
            .ToListAsync();
    }

    public async Task<List<ParkingStay>> GetByPlateAsync(
        string licensePlate)
    {
        return await _context.ParkingStays
            .AsNoTracking()
            .Where(p => p.LicensePlate == licensePlate)
            .OrderByDescending(p => p.EntryTime)
            .ToListAsync();
    }

    public async Task AddAsync(ParkingStay parkingStay)
    {
        await _context.ParkingStays.AddAsync(parkingStay);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ParkingStay parkingStay)
    {
        _context.ParkingStays.Update(parkingStay);
        await _context.SaveChangesAsync();
    }
}