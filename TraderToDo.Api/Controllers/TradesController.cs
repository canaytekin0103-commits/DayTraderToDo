// Trades CRUD endpoint'leri
// Route: /api/trades
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraderToDo.Api.Data;
using TraderToDo.Api.Models;

namespace TraderToDo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController(AppDbContext context) : ControllerBase
{
    // GET /api/trades - Tüm işlemleri listele
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Trade>>> GetAll()
    {
        var trades = await context.Trades
            .AsNoTracking()
            .OrderByDescending(t => t.TradeDate)
            .ToListAsync();

        return Ok(trades);
    }

    // GET /api/trades/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Trade>> GetById(int id)
    {
        var trade = await context.Trades.FindAsync(id);

        if (trade is null)
            return NotFound();

        return Ok(trade);
    }

    // POST /api/trades
    [HttpPost]
    public async Task<ActionResult<Trade>> Create(Trade trade)
    {
        trade.Id = 0;

        context.Trades.Add(trade);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = trade.Id }, trade);
    }

    // PUT /api/trades/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Trade updatedTrade)
    {
        if (id != updatedTrade.Id)
            return BadRequest("URL'deki id ile gövdedeki id eşleşmiyor.");

        var existingTrade = await context.Trades.FindAsync(id);

        if (existingTrade is null)
            return NotFound();

        existingTrade.TradeDate = updatedTrade.TradeDate;
        existingTrade.Pair = updatedTrade.Pair;
        existingTrade.Direction = updatedTrade.Direction;
        existingTrade.RiskReward = updatedTrade.RiskReward;
        existingTrade.Result = updatedTrade.Result;
        existingTrade.Notes = updatedTrade.Notes;

        await context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE /api/trades/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var trade = await context.Trades.FindAsync(id);

        if (trade is null)
            return NotFound();

        context.Trades.Remove(trade);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
