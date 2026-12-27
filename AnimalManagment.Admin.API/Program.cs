using AnimalManagment.Admin.API.Settings;
using AnimalManagment.Application.Interfaces;
using AnimalManagment.Infrastructure.Settings;
using AnimalManagment.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using Serilog.Events;
using AnimalManagment.Admin.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/AdminApi/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Settings
builder.Services.Configure<ApiUrlsSettings>(
    builder.Configuration.GetSection("ApiUrls"));

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(
    JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
    {
        var settings = jwtOptions.Value;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = settings.Issuer,
            ValidAudience = settings.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(settings.Key)),

            ClockSkew = TimeSpan.Zero
        };
    });

// Authorization
builder.Services.AddAuthorization();

// Admin Service
builder.Services.AddScoped<IAdminService, AdminService>();

// HttpClients
builder.Services.AddHttpClient("AnimalApi", (serviceProvider, client) =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<ApiUrlsSettings>>()
        .Value;

    client.BaseAddress = new Uri(settings.AnimalApi);
});

builder.Services.AddHttpClient("UserApi", (serviceProvider, client) =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<ApiUrlsSettings>>()
        .Value;

    client.BaseAddress = new Uri(settings.UserApi);
});

builder.Services.AddHttpClient("EnumTranslationApi", (serviceProvider, client) =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<ApiUrlsSettings>>()
        .Value;

    client.BaseAddress = new Uri(settings.EnumTranslationApi);
});


var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

try
{
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Admin API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}