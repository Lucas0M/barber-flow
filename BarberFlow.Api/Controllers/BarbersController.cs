using BarberFlow.Api.Data;
using BarberFlow.Api.DTOs.Barbers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarberFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BarbersController : ControllerBase
{
    private readonly BarberFlowDbContext _context;

    public BarbersController(BarberFlowDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<BarberResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var barbers = await _context.Barbers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new BarberResponse
            {
                Id = x.Id,
                Name = x.Name,
                Active = x.Active
            })
            .ToListAsync(cancellationToken);

        return Ok(barbers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BarberResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var barber = await _context.Barbers
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new BarberResponse
            {
                Id = x.Id,
                Name = x.Name,
                Active = x.Active
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (barber == null)
        {
            return NotFound();
        }

        return Ok(barber);
    }
}