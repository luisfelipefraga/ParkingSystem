using System.Text.RegularExpressions;
using ParkingSystem.Core.Calculators;
using ParkingSystem.Core.DTOs;
using ParkingSystem.Core.Entities;
using ParkingSystem.Core.Exceptions;
using ParkingSystem.Core.Interfaces;

namespace ParkingSystem.Core.Services;

public class ParkingService
{
    private readonly IParkingRepository _parkingRepository;
    private readonly IPriceTableRepository _priceTableRepository;
    private readonly ParkingCalculator _calculator;

    public ParkingService(
        IParkingRepository parkingRepository,
        IPriceTableRepository priceTableRepository,
        ParkingCalculator calculator)
    {
        _parkingRepository = parkingRepository;
        _priceTableRepository = priceTableRepository;
        _calculator = calculator;
    }

    public async Task<ParkingStayDto> RegisterEntryAsync(
        ParkingEntryDto dto)
    {
        string licensePlate = NormalizePlate(dto.LicensePlate);

        var activeStay = await _parkingRepository
            .GetActiveByPlateAsync(licensePlate);

        if (activeStay != null)
        {
            throw new VehicleAlreadyParkedException(
                "Este veículo já está estacionado."
            );
        }

        DateTime entryTime = DateTime.Now;

        var priceTable = await _priceTableRepository
            .GetActiveByDateAsync(
                DateOnly.FromDateTime(entryTime)
            );

        if (priceTable == null)
        {
            throw new PriceTableNotFoundException(
                "Não existe uma tabela de preços vigente."
            );
        }

        var parkingStay = new ParkingStay
        {
            LicensePlate = licensePlate,
            EntryTime = entryTime,
            PriceTableId = priceTable.Id,
            InitialPriceApplied = priceTable.InitialHourPrice,
            AdditionalPriceApplied = priceTable.AdditionalHourPrice
        };

        await _parkingRepository.AddAsync(parkingStay);

        return ToDto(parkingStay);
    }

    public async Task<ParkingStayDto> RegisterExitAsync(
        ParkingExitDto dto)
    {
        string licensePlate = NormalizePlate(dto.LicensePlate);

        var parkingStay = await _parkingRepository
            .GetActiveByPlateAsync(licensePlate);

        if (parkingStay == null)
        {
            throw new VehicleNotFoundException(
                "Não existe uma entrada em aberto para este veículo."
            );
        }

        DateTime exitTime = DateTime.Now;

        TimeSpan duration = exitTime - parkingStay.EntryTime;

        if (duration < TimeSpan.Zero)
        {
            throw new InvalidOperationException(
                "O horário de saída é anterior ao horário de entrada."
            );
        }

        int totalMinutes = (int)Math.Ceiling(
            duration.TotalMinutes
        );

        decimal totalAmount = _calculator.CalculatePrice(
            totalMinutes,
            parkingStay.InitialPriceApplied,
            parkingStay.AdditionalPriceApplied
        );

        parkingStay.ExitTime = exitTime;
        parkingStay.TotalAmount = totalAmount;

        await _parkingRepository.UpdateAsync(parkingStay);

        return ToDto(parkingStay);
    }

    public async Task<List<ParkingStayDto>> GetAllAsync()
    {
        var parkingStays = await _parkingRepository.GetAllAsync();

        return parkingStays.Select(ToDto).ToList();
    }

    public async Task<List<ParkingStayDto>> GetActiveAsync()
    {
        var parkingStays = await _parkingRepository.GetActiveAsync();

        return parkingStays.Select(ToDto).ToList();
    }

    public async Task<List<ParkingStayDto>> GetByPlateAsync(
        string licensePlate)
    {
        licensePlate = NormalizePlate(licensePlate);

        var parkingStays = await _parkingRepository
            .GetByPlateAsync(licensePlate);

        if (parkingStays.Count == 0)
        {
            throw new VehicleNotFoundException(
                "Nenhuma movimentação encontrada para esta placa."
            );
        }

        return parkingStays.Select(ToDto).ToList();
    }

    private static string NormalizePlate(string licensePlate)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
        {
            throw new ArgumentException(
                "A placa do veículo deve ser informada."
            );
        }

        string normalizedPlate = licensePlate
            .Trim()
            .ToUpperInvariant()
            .Replace("-", "")
            .Replace(" ", "");

        if (!Regex.IsMatch(
            normalizedPlate,
            @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
        {
            throw new ArgumentException(
                "A placa do veículo possui um formato inválido."
            );
        }

        return normalizedPlate;
    }

    private static ParkingStayDto ToDto(ParkingStay parkingStay)
    {
        return new ParkingStayDto
        {
            Id = parkingStay.Id,
            LicensePlate = parkingStay.LicensePlate,
            EntryTime = parkingStay.EntryTime,
            ExitTime = parkingStay.ExitTime,
            TotalAmount = parkingStay.TotalAmount,
            InitialPriceApplied = parkingStay.InitialPriceApplied,
            AdditionalPriceApplied = parkingStay.AdditionalPriceApplied
        };
    }
}