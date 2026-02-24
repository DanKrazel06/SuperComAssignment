using Microsoft.EntityFrameworkCore;
using Shared.Data;
using worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHostedService<ReminderPublisherWorker>();
builder.Services.AddHostedService<ReminderConsumerWorker>();

var host = builder.Build();
host.Run();
