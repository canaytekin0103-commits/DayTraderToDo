// Tasks CRUD endpoint'leri
// Route: /api/tasks
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraderToDo.Api.Data;
using TraderToDo.Api.Models;

namespace TraderToDo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(AppDbContext context) : ControllerBase
{
    // GET /api/tasks - Tüm görevleri listele
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
    {
        var tasks = await context.Tasks
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedDate)
            .ToListAsync();

        return Ok(tasks);
    }

    // GET /api/tasks/{id} - Tek bir görev getir
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var task = await context.Tasks.FindAsync(id);

        if (task is null)
            return NotFound();

        return Ok(task);
    }

    // POST /api/tasks - Yeni görev oluştur
    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskItem task)
    {
        task.Id = 0;
        task.CreatedDate = DateTime.UtcNow;

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        // 201 Created + yeni kaydın URL'i döner
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    // PUT /api/tasks/{id} - Mevcut görevi güncelle
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskItem updatedTask)
    {
        if (id != updatedTask.Id)
            return BadRequest("URL'deki id ile gövdedeki id eşleşmiyor.");

        var existingTask = await context.Tasks.FindAsync(id);

        if (existingTask is null)
            return NotFound();

        existingTask.Title = updatedTask.Title;
        existingTask.Description = updatedTask.Description;
        existingTask.Status = updatedTask.Status;

        await context.SaveChangesAsync();

        return NoContent(); // 204 - başarılı, içerik yok
    }

    // DELETE /api/tasks/{id} - Görevi sil
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await context.Tasks.FindAsync(id);

        if (task is null)
            return NotFound();

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();

        return NoContent();
    }
}
