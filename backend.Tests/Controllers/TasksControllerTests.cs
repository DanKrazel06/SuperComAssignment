using backend.Controllers;
using backend.DTOs;
using backend.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace backend.Tests.Controllers;

public class TasksControllerTests
{
    private static CreateTaskRequest ValidRequest(List<int>? tagIds = null) => new()
    {
        Title = "Test Task",
        Description = "A description",
        DueDate = DateTime.UtcNow.AddDays(7),
        Priority = Priority.Medium,
        FullName = "John Doe",
        Telephone = "+1234567890",
        Email = "john@example.com",
        TagIds = tagIds ?? new List<int>()
    };

    // ── GET ALL ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoTasksExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var tasks = Assert.IsType<List<TaskDto>>(ok.Value);
        Assert.Empty(tasks);
    }

    [Fact]
    public async Task GetAll_ReturnsTasks_WhenTasksExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        db.Tasks.Add(new TaskItem
        {
            Title = "Task A", DueDate = DateTime.UtcNow, Priority = Priority.Low,
            FullName = "Alice", Telephone = "123", Email = "a@a.com"
        });
        await db.SaveChangesAsync();
        var controller = new TasksController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var tasks = Assert.IsType<List<TaskDto>>(ok.Value);
        Assert.Single(tasks);
        Assert.Equal("Task A", tasks[0].Title);
    }

    // ── GET BY ID ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ReturnsTask_WhenExists()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var task = new TaskItem
        {
            Title = "Found", DueDate = DateTime.UtcNow, Priority = Priority.High,
            FullName = "Bob", Telephone = "456", Email = "b@b.com"
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var controller = new TasksController(db);

        var result = await controller.GetById(task.Id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<TaskDto>(ok.Value);
        Assert.Equal("Found", dto.Title);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // ── CREATE ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ReturnsCreatedTask_WithValidRequest()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.Create(ValidRequest());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<TaskDto>(created.Value);
        Assert.Equal("Test Task", dto.Title);
        Assert.Equal("john@example.com", dto.Email);
        Assert.True(dto.Id > 0);
    }

    [Fact]
    public async Task Create_AssignsTags_WhenTagIdsProvided()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var tag = new Tag { Name = "Urgent" };
        db.Tags.Add(tag);
        await db.SaveChangesAsync();
        var controller = new TasksController(db);

        var result = await controller.Create(ValidRequest(new List<int> { tag.Id }));

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<TaskDto>(created.Value);
        Assert.Single(dto.Tags);
        Assert.Equal("Urgent", dto.Tags[0].Name);
    }

    [Fact]
    public async Task Create_IgnoresNonExistentTagIds()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.Create(ValidRequest(new List<int> { 9999 }));

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<TaskDto>(created.Value);
        Assert.Empty(dto.Tags);
    }

    // ── UPDATE ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ReturnsUpdatedTask_WhenExists()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var task = new TaskItem
        {
            Title = "Old Title", DueDate = DateTime.UtcNow, Priority = Priority.Low,
            FullName = "Carol", Telephone = "789", Email = "c@c.com"
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var controller = new TasksController(db);

        var request = new UpdateTaskRequest
        {
            Title = "New Title", DueDate = DateTime.UtcNow.AddDays(1),
            Priority = Priority.Critical, FullName = "Carol Updated",
            Telephone = "789", Email = "c@c.com", TagIds = new List<int>()
        };

        var result = await controller.Update(task.Id, request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<TaskDto>(ok.Value);
        Assert.Equal("New Title", dto.Title);
        Assert.Equal(Priority.Critical, dto.Priority);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.Update(999, new UpdateTaskRequest
        {
            Title = "X", DueDate = DateTime.UtcNow, Priority = Priority.Low,
            FullName = "X", Telephone = "0", Email = "x@x.com", TagIds = new List<int>()
        });

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // ── DELETE ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenExists()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var task = new TaskItem
        {
            Title = "To Delete", DueDate = DateTime.UtcNow, Priority = Priority.Low,
            FullName = "Dave", Telephone = "111", Email = "d@d.com"
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        var controller = new TasksController(db);

        var result = await controller.Delete(task.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal(0, db.Tasks.Count());
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenTaskDoesNotExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TasksController(db);

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
