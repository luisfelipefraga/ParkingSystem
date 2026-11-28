using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Core.DTOs;
using ParkingSystem.Core.Services;

namespace ParkingSystem.API.Controllers;

[ApiController]
[Route("api/parking")]
public class ParkingController : ControllerBase
{
    private readonly ParkingService _service;

    public ParkingController(ParkingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ParkingStayDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<ParkingStayDto>>> GetActive()
    {
        return Ok(await _service.GetActiveAsync());
    }

    [HttpGet("plate/{plate}")]
    public async Task<ActionResult<List<ParkingStayDto>>> GetByPlate(
        string plate)
    {
        return Ok(await _service.GetByPlateAsync(plate));
    }

    [HttpPost("entry")]
    public async Task<ActionResult<ParkingStayDto>> RegisterEntry(
        [FromBody] ParkingEntryDto dto)
    {
        var result = await _service.RegisterEntryAsync(dto);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("exit")]
    public async Task<ActionResult<ParkingStayDto>> RegisterExit(
        [FromBody] ParkingExitDto dto)
    {
        var result = await _service.RegisterExitAsync(dto);

        return Ok(result);
    }
}