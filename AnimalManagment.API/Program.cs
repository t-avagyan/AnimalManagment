using AnimalManagment.API.Middlewares;
using AnimalManagment.API.Settings;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Application.Mappings;
using AnimalManagment.Application.Services;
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
        "Logs/AnimalApi/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// AutoMapper
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(AnimalMappingProfile).Assembly);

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
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();

builder.Services.AddScoped<IEnumTranslationService, EnumTranslationService>();
builder.Services.AddScoped<IEnumTranslationRepository, EnumTranslationRepository>();

var app = builder.Build();

// Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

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
    Log.Information("Animal API is starting.");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Animal API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}