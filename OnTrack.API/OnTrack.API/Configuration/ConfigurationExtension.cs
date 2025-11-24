using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.OpenApi.Models;

namespace OnTrack.API.Configuration;

public static class ConfigurationExtension
{
    public static IServiceCollection AddSwagger(this IHostApplicationBuilder builder)
    {
        return builder.Services.AddSwaggerGen(static c => c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme()
        {
            Name = "Token JWT",
            Type = SecuritySchemeType.Http,
            Description = "Auth JWT",
            In = ParameterLocation.Header,
            Scheme = JwtBearerDefaults.AuthenticationScheme,
        }));
    }



    public static IServiceCollection AddVersioning(this IHostApplicationBuilder builder)
    {
        return builder.Services.AddApiVersioning(static config =>
        {
            config.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
            config.AssumeDefaultVersionWhenUnspecified = true;
            config.ReportApiVersions = true;
            config.ApiVersionReader = new HeaderApiVersionReader("api-version");
        });
    }
}