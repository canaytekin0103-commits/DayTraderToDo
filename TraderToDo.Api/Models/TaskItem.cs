// Görev (ToDo) entity'si
// Not: Sınıf adı "TaskItem" çünkü C#'ta "Task" zaten başka bir sınıf (System.Threading.Tasks.Task)
using TraderToDo.Api.Models.Enums;

namespace TraderToDo.Api.Models;

public class TaskItem
{
    // Birincil anahtar - veritabanı otomatik artan ID verir
    public int Id { get; set; }

    // Görev başlığı (zorunlu alan)
    public string Title { get; set; } = string.Empty;

    // Görev açıklaması (opsiyonel)
    public string? Description { get; set; }

    // Görev durumu: Pending veya Completed
    public TodoStatus Status { get; set; } = TodoStatus.Pending;

    // Görevin oluşturulma tarihi
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
