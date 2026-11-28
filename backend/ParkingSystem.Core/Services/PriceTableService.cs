using ParkingSystem.Core.DTOs;
using ParkingSystem.Core.Entities;
using ParkingSystem.Core.Exceptions;
using ParkingSystem.Core.Interfaces;

namespace ParkingSystem.Core.Services;

public class PriceTableService
{
    private readonly IPriceTableRepository _repository;

    public PriceTableService(IPriceTableRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PriceTable>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<PriceTable> CreateAsync(PriceTableDto dto)
    {
        ValidatePriceTable(dto);

        bool hasOverlap = await _repository
            .HasOverlappingPeriodAsync(
                dto.StartDate,
                dto.EndDate
            );

        if (hasOverlap)
        {
            throw new PriceTableOverlapException(
                "Já existe uma tabela de preços nesse período."
            );
        }

        var priceTable = new PriceTable
        {
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            InitialHourPrice = dto.InitialHourPrice,
            AdditionalHourPrice = dto.AdditionalHourPrice
        };

        await _repository.AddAsync(priceTable);

        return priceTable;
    }

    public async Task<PriceTable> UpdateAsync(
        int id, PriceTableDto dto)
    {
        ValidatePriceTable(dto);

        var priceTable = await _repository.GetByIdAsync(id);

        if (priceTable == null)
        {
            throw new PriceTableNotFoundException(
                "Tabela de preços não encontrada."
            );
        }

        bool hasOverlap = await _repository
            .HasOverlappingPeriodAsync(
                dto.StartDate,
                dto.EndDate,
                id
            );

        if (hasOverlap)
        {
            throw new PriceTableOverlapException(
                "Já existe outra tabela de preços nesse período."
            );
        }

        priceTable.StartDate = dto.StartDate;
        priceTable.EndDate = dto.EndDate;
        priceTable.InitialHourPrice = dto.InitialHourPrice;
        priceTable.AdditionalHourPrice = dto.AdditionalHourPrice;

        await _repository.UpdateAsync(priceTable);

        return priceTable;
    }

    private static void ValidatePriceTable(PriceTableDto dto)
    {
        if (dto.StartDate == default || dto.EndDate == default)
        {
            throw new ArgumentException(
                "As datas de início e fim devem ser informadas."
            );
        }

        if (dto.StartDate > dto.EndDate)
        {
            throw new ArgumentException(
                "A data inicial não pode ser posterior à data final."
            );
        }

        if (dto.InitialHourPrice < 0)
        {
            throw new ArgumentException(
                "O preço da hora inicial não pode ser negativo."
            );
        }

        if (dto.AdditionalHourPrice < 0)
        {
            throw new ArgumentException(
                "O preço da hora adicional não pode ser negativo."
            );
        }
    }
}