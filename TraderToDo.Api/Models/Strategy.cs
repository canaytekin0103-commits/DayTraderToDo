// Strategy (strateji) entity'si - trading stratejilerini tanımlar
namespace TraderToDo.Api.Models;

public class Strategy
{
    public int Id { get; set; }

    // Strateji adı
    public string Name { get; set; } = string.Empty;

    // Strateji açıklaması
    public string? Description { get; set; }

    // Giriş kuralları
    public string? EntryRules { get; set; }

    // Çıkış kuralları
    public string? ExitRules { get; set; }

    // Risk yönetimi kuralları
    public string? RiskManagementRules { get; set; }
}
