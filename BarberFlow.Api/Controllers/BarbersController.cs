using BarberFlow.Api.Data;
using BarberFlow.Api.DTOs.Barbers;
using BarberFlow.Api.Entities;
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
    public async Task<ActionResult<BarberResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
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

    [HttpPost]
    public async Task<ActionResult<BarberResponse>> Create(
        [FromBody] CreateBarberRequest createBarberRequest,
        CancellationToken cancellationToken)
    {
        var barber = new Barber
        {
            Name = createBarberRequest.Name.Trim()
        };

        _context.Barbers.Add(barber);
        await _context.SaveChangesAsync(cancellationToken);

        var barberResponse = new BarberResponse
        {
            Id = barber.Id,
            Name = barber.Name,
            Active = barber.Active
        };

        return CreatedAtAction(nameof(GetById), new { Id = barber.Id }, barberResponse);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateBarberRequest updateBarberRequest,
        CancellationToken cancellationToken)
    {
        var barber = await _context.Barbers
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (barber == null)
        {
            return NotFound();
        }

        barber.Name = updateBarberRequest.Name.Trim();
        await _context.SaveChangesAsync(cancellationToken);
        
        return NoContent();
    }
    
    [HttpPatch("{id:guid}/activate")]
    public async Task<ActionResult> Activate(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var barber = await _context.Barbers
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (barber == null)
        {
            return NotFound();
        }

        barber.Activate();
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<ActionResult> Deactivate(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var barber = await _context.Barbers
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (barber == null)
        {
            return NotFound();
        }

        barber.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}