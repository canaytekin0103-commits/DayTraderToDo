// Trade istatistikleri endpoint'i
// Route: GET /api/stats
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraderToDo.Api.Data;
using TraderToDo.Api.Models;
using TraderToDo.Api.Models.Enums;

namespace TraderToDo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<TradeStats>> GetStats()
    {
        // Tüm trade'leri belleğe almadan sadece sayıları hesapla
        var totalTrades = await context.Trades.CountAsync();
        var winningTrades = await context.Trades.CountAsync(t => t.Result == TradeResult.Win);
        var losingTrades = await context.Trades.CountAsync(t => t.Result == TradeResult.Loss);

        // WinRate = (Kazanan / Toplam) * 100
        var winRate = totalTrades == 0
            ? 0
            : Math.Round((double)winningTrades / totalTrades * 100, 2);

        // Ortalama RR - trade yoksa 0 döner
        var averageRR = totalTrades == 0
            ? 0
            : await context.Trades.AverageAsync(t => t.RiskReward);

        var stats = new TradeStats
        {
            TotalTrades = totalTrades,
            WinningTrades = winningTrades,
            LosingTrades = losingTrades,
            WinRate = winRate,
            AverageRR = Math.Round(averageRR, 2)
        };

        return Ok(stats);
    }
}
