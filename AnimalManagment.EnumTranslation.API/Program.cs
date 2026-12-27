using AnimalManagment.Application.Interfaces;
using AnimalManagment.Application.Services;
using AnimalManagment.EnumTranslation.API.Settings;
using AnimalManagment.Infrastructure.Data;
using AnimalManagment.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/EnumTranslationApi/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Settings
builder.Services.Configure<ConnectionStringsSettings>(
    builder.Configuration.GetSection("ConnectionStrings"));

// Database
builder.Services.AddDbContext<AnimalDbContext>((serviceProvider, options) =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<ConnectionStringsSettings>>()
        .Value;

    options.UseSqlServer(settings.DefaultConnection);
});

// Dependency Injection
builder.Services.AddScoped<IEnumTranslationRepository, EnumTranslationRepository>();
builder.Services.AddScoped<IEnumTranslationService, EnumTranslationService>();

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("EnumTranslation API is starting.");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "EnumTranslation API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}