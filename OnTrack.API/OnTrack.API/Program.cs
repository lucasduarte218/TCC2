using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnTrack.API.Configuration;
using OnTrack.API.Extensions;
using OnTrack.API.Middlewares;
using OnTrack.API.Services;
using OnTrack.API.Validators;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.CrossCutting;
using OnTrack.Infrastructure;
using OnTrack.Infrastructure.Authentication;
using OnTrack.Infrastructure.Integration.Settings;
using OnTrack.Infrastructure.Persistence;
using OnTrack.Infrastructure.Services.Settings;
using OnTrack.Infrastructure.Telemetry;
using QuestPDF.Infrastructure;
using System.Text.Json.Serialization;
using HC = OnTrack.API.Extensions.HealthCheckExtensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add OpenTelemetry
builder.AddOpenTelemetry();

builder.AddSwagger();
builder.AddJwtAuthentication();
builder.AddVersioning();

// Using the health check from Extensions namespace
HC.AddHealthChecks(builder);

builder.Services
       .AddControllers()
       .AddJsonOptions(options =>
       {
           options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
           options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
           options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
           options.JsonSerializerOptions.WriteIndented = true;
       });
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors();
builder.Services.AddTransient(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
QuestPDF.Settings.License = LicenseType.Community;

// Register settings
builder.Services.Configure<GoogleMapSettings>(builder.Configuration.GetSection("GoogleMapSettings"));
builder.Services.Configure<MailTrapSettings>(builder.Configuration.GetSection("MailTrapSettings"));
builder.Services.Configure<OpenTelemetrySettings>(builder.Configuration.GetSection("OpenTelemetrySettings"));

builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("VaiVuado")));
builder.Services.AddSingleton<IUserContextService, HttpUserContext>();
builder.Services.AddScoped<IRandomTokenGenerator, RefreshTokenGenerator>();

builder.Services.AddDatabaseErrorHandling();

builder.Services.AddServiceInjection();

#if DEBUG
// Register mock services in debug mode only
builder.Services.AddMockServices();
#endif

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddHttpClient();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors(corsBuilder => corsBuilder
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(_ => true)
                .AllowCredentials()
                );

    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseCors(corsBuilder => corsBuilder
               .SetIsOriginAllowed(origin => CorsValidator.AllowOrigin(origin))
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials()
               .SetPreflightMaxAge(TimeSpan.FromMinutes(10)));
}

app.UseMiddleware<ExceptionHandlerMiddleware>();

// Using the health check from Extensions namespace
HC.MapCustomHealthChecks(app);

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
