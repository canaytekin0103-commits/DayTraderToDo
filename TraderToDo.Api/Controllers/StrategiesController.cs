// Strategies CRUD endpoint'leri
// Route: /api/strategies
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraderToDo.Api.Data;
using TraderToDo.Api.Models;

namespace TraderToDo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StrategiesController(AppDbContext context) : ControllerBase
{
    // GET /api/strategies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Strategy>>> GetAll()
    {
        var strategies = await context.Strategies
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return Ok(strategies);
    }

    // GET /api/strategies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Strategy>> GetById(int id)
    {
        var strategy = await context.Strategies.FindAsync(id);

        if (strategy is null)
            return NotFound();

        return Ok(strategy);
    }

    // POST /api/strategies
    [HttpPost]
    public async Task<ActionResult<Strategy>> Create(Strategy strategy)
    {
        strategy.Id = 0;

        context.Strategies.Add(strategy);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = strategy.Id }, strategy);
    }

    // PUT /api/strategies/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Strategy updatedStrategy)
    {
        if (id != updatedStrategy.Id)
            return BadRequest("URL'deki id ile gövdedeki id eşleşmiyor.");

        var existingStrategy = await context.Strategies.FindAsync(id);

        if (existingStrategy is null)
            return NotFound();

        existingStrategy.Name = updatedStrategy.Name;
        existingStrategy.Description = updatedStrategy.Description;
        existingStrategy.EntryRules = updatedStrategy.EntryRules;
        existingStrategy.ExitRules = updatedStrategy.ExitRules;
        existingStrategy.RiskManagementRules = updatedStrategy.RiskManagementRules;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/strategies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var strategy = await context.Strategies.FindAsync(id);

        if (strategy is null)
            return NotFound();

        context.Strategies.Remove(strategy);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
