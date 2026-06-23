// Trade (işlem) entity'si - günlük trade kayıtlarını tutar
using TraderToDo.Api.Models.Enums;

namespace TraderToDo.Api.Models;

public class Trade
{
    public int Id { get; set; }

    // İşlemin yapıldığı tarih
    public DateTime TradeDate { get; set; }

    // İşlem çifti (örn: EURUSD, BTCUSDT)
    public string Pair { get; set; } = string.Empty;

    // Alış mı satış mı
    public TradeDirection Direction { get; set; }

    // Risk/Ödül oranı (örn: 2.0 = 1:2 RR)
    public decimal RiskReward { get; set; }

    // İşlem sonucu: Win, Loss veya Breakeven
    public TradeResult Result { get; set; }

    // Ek notlar
    public string? Notes { get; set; }
}
