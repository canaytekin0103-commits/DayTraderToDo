// İstatistik endpoint'i için dönüş modeli (DTO)
// Veritabanı tablosu değil, sadece API yanıtı için kullanılır
namespace TraderToDo.Api.Models;

public class TradeStats
{
    public int TotalTrades { get; set; }
    public int WinningTrades { get; set; }
    public int LosingTrades { get; set; }

    // Kazanma oranı yüzde olarak (örn: 65.5)
    public double WinRate { get; set; }

    // Ortalama Risk/Reward oranı
    public decimal AverageRR { get; set; }
}
