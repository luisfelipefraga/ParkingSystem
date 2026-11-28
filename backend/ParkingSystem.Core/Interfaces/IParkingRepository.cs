using ParkingSystem.Core.Entities;

namespace ParkingSystem.Core.Interfaces;

public interface IParkingRepository
{
    Task<ParkingStay?> GetActiveByPlateAsync(string licensePlate);

    Task<List<ParkingStay>> GetAllAsync();

    Task<List<ParkingStay>> GetActiveAsync();

    Task<List<ParkingStay>> GetByPlateAsync(string licensePlate);

    Task AddAsync(ParkingStay parkingStay);

    Task UpdateAsync(ParkingStay parkingStay);
}