using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using OnTrack.API.Middlewares;
using OnTrack.Application.Interfaces.Authentication;
using OnTrack.Domain.ValueObjects;
using OnTrack.Infrastructure.Authentication;
using System.Text;

namespace OnTrack.API.Configuration;

public static class JwtAuthenticationConfigurationExtension
{
    public static void AddJwtAuthentication(this IHostApplicationBuilder builder)
    {
        const string jwtSettingsKey = "JwtSettings";

        builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, OnTrackAuthorizationMiddlewareResultHandler>();
        builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(jwtSettingsKey));
        builder.Services.AddScoped<ITokenWriter, JwtTokenWriter>();

        JwtSettings jwtSettings = builder.Configuration.GetSection(jwtSettingsKey).Get<JwtSettings>()!;
        byte[] key = Encoding.UTF8.GetBytes(jwtSettings.Key);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ClockSkew = TimeSpan.Zero,
        });
    }
}