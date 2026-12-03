using Autopujcovna.Entities;
using Autopujcovna.Services;
using Microsoft.AspNetCore.Mvc;

namespace Autopujcovna.Controllers;

[ApiController]
[Route("api/branches")]
public class BranchesController : ControllerBase
{
    private readonly BranchService _service;

    public BranchesController(BranchService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Branch>>> GetAll()
    {
        List<Branch> items = await _service.GetAllAsync();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Branch>> GetById(int id)
    {
        Branch? item = await _service.GetByIdAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(item);
    }
}
