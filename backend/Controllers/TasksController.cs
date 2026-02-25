using AutoMapper;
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
    private readonly IMapper _mapper;

    public TasksController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 6,
        [FromQuery] string? priority = null)
    {
        var query = _db.Tasks
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .OrderByDescending(t => t.Id)
            .AsQueryable();

        if (!string.IsNullOrEmpty(priority) &&
            Enum.TryParse<Priority>(priority, ignoreCase: true, out var parsedPriority))
            query = query.Where(t => t.Priority == parsedPriority);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<TaskDto>
        {
            Items = _mapper.Map<List<TaskDto>>(items),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _db.Tasks
            .Include(t => t.TaskTags)
                .ThenInclude(tt => tt.Tag)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null) return NotFound();
        return Ok(_mapper.Map<TaskDto>(task));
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

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, _mapper.Map<TaskDto>(created));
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

        return Ok(_mapper.Map<TaskDto>(updated));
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
}
