using Microsoft.EntityFrameworkCore;
using Shared.Data;

namespace backend.Tests.Helpers;

public static class DbHelper
{
    public static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
