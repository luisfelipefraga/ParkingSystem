using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Core.DTOs;
using ParkingSystem.Core.Entities;
using ParkingSystem.Core.Services;

namespace ParkingSystem.API.Controllers;

[ApiController]
[Route("api/prices")]
public class PriceTableController : ControllerBase
{
    private readonly PriceTableService _service;

    public PriceTableController(PriceTableService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PriceTable>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<PriceTable>> Create(
        [FromBody] PriceTableDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PriceTable>> Update(
        int id,
        [FromBody] PriceTableDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return Ok(result);
    }
}