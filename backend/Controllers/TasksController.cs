using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Models;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<TaskDto>>> GetAll()
    {
        var tasks = await _db.Tasks
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .OrderByDescending(t => t.Id)
            .ToListAsync();

        return Ok(tasks.Select(MapToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _db.Tasks
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null) return NotFound();
        return Ok(MapToDto(task));
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            FullName = request.FullName,
            Telephone = request.Telephone,
            Email = request.Email
        };

        foreach (var tagId in request.TagIds.Distinct())
        {
            if (await _db.Tags.AnyAsync(t => t.Id == tagId))
                task.TaskTags.Add(new TaskTag { TagId = tagId });
        }

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        var created = await _db.Tasks
            .Include(t => t.TaskTags).ThenInclude(tt => tt.Tag)
            .FirstAsync(t => t.Id == task.Id);

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, MapToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskDto>> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var task = await _db.Tasks
            .Include(t => t.TaskTags)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null) return NotFound();

        task.Title = request.Title;
        task.Description = request.Description;
        task.DueDate = request.DueDate;
        task.Priority = request.Priority;
        task.FullName = request.FullName;
        task.Telephone = request.Telephone;
        task.Email = request.Email;

        // Re-sync tags
        task.TaskTags.Clear();
        foreach (var tagId in request.TagIds.Distinct())
        {
            if (await _db.Tags.AnyAsync(t => t.Id == tagId))
                task.TaskTags.Add(new TaskTag { TagId = tagId });
        }

        await _db.SaveChangesAsync();

        var updated = await _db.Tasks
            .Include(t => t.TaskTags).ThenInclude(tt => tt.Tag)
            .FirstAsync(t => t.Id == id);

        return Ok(MapToDto(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null) return NotFound();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        DueDate = task.DueDate,
        Priority = task.Priority,
        FullName = task.FullName,
        Telephone = task.Telephone,
        Email = task.Email,
        Tags = task.TaskTags
            .Select(tt => new TagDto(tt.Tag.Id, tt.Tag.Name))
            .ToList()
    };
}
