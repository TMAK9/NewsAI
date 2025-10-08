using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Caching.Distributed;
using Serilog;
using Serilog.Extensions.Hosting; // Ensure this namespace is included for Serilog integration
using Serilog.Settings.Configuration; // Add this namespace for 'ReadFrom.Configuration' to work
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Host.UseSerilog((context, config) => config.ReadFrom.Configuration(context.Configuration));

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddHangfire(x => x.UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddStackExchangeRedisCache(options =>
 // Add this namespace for 'AddStackExchangeRedisCache' to work

// Ensure the following NuGet package is installed in your project:
// Microsoft.Extensions.Caching.StackExchangeRedis
//Install - Package Microsoft.Extensions.Caching.StackExchangeRedis
{
    options.Configuration = builder.Configuration["ConnectionStrings:Redis"];
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseHangfireDashboard();
app.MapControllers();

// Background job to fetch news every 6 hours
//RecurringJob.AddOrUpdate<NewsFetchJob>("fetch-latest-news", job => job.FetchAndSummarize(), Cron.HourInterval(6));

app.Run();
