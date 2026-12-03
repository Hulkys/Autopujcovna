using Autopujcovna.Entities;
using Autopujcovna.Services;
using Microsoft.AspNetCore.Mvc;

namespace Autopujcovna.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController : ControllerBase
{
    private readonly CarService _service;

    public CarsController(CarService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Car>>> GetAll()
    {
        List<Car> items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Car>> GetById(int id)
    {
        Car? item = await _service.GetByIdAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(item);
    }
}
