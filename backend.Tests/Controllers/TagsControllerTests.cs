using backend.Controllers;
using backend.DTOs;
using backend.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Shared.Models;

namespace backend.Tests.Controllers;

public class TagsControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsEmptyList_WhenNoTagsExist()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TagsController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var tags = Assert.IsType<List<TagDto>>(ok.Value);
        Assert.Empty(tags);
    }

    [Fact]
    public async Task GetAll_ReturnsTags_SortedByName()
    {
        using var db = DbHelper.CreateInMemoryDb();
        db.Tags.AddRange(new Tag { Name = "Zebra" }, new Tag { Name = "Alpha" });
        await db.SaveChangesAsync();
        var controller = new TagsController(db);

        var result = await controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var tags = Assert.IsType<List<TagDto>>(ok.Value);
        Assert.Equal(2, tags.Count);
        Assert.Equal("Alpha", tags[0].Name);
        Assert.Equal("Zebra", tags[1].Name);
    }

    [Fact]
    public async Task Create_ReturnsCreatedTag_WithValidRequest()
    {
        using var db = DbHelper.CreateInMemoryDb();
        var controller = new TagsController(db);

        var result = await controller.Create(new CreateTagRequest { Name = "Backend" });

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var tag = Assert.IsType<TagDto>(created.Value);
        Assert.Equal("Backend", tag.Name);
        Assert.True(tag.Id > 0);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenTagNameAlreadyExists()
    {
        using var db = DbHelper.CreateInMemoryDb();
        db.Tags.Add(new Tag { Name = "Duplicate" });
        await db.SaveChangesAsync();
        var controller = new TagsController(db);

        var result = await controller.Create(new CreateTagRequest { Name = "Duplicate" });

        Assert.IsType<ConflictObjectResult>(result.Result);
    }
}
