using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SmartCart.Application.Common.Interfaces;
using SmartCart.Infrastructure.Services;
using System.Text;

namespace SmartCart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped(typeof(IOtpService), typeof(OtpService));
        services.AddScoped(typeof(IReturnTokenService), typeof(ReturnTokenService));
        services.AddScoped(typeof(ISmsSender), typeof(SmsSender));
        services.AddScoped(typeof(ICurrentUserService), typeof(CurrentUserService));
        services.AddScoped(typeof(IAuditService), typeof(AuditService));

        var jwtAccessSecret = configuration["Jwt:AccessSecret"]
            ?? Environment.GetEnvironmentVariable("JWT_ACCESS_SECRET")
            ?? "your-super-secret-access-key-change-in-production-12345";

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtAccessSecret)),
                ValidateIssuer = true,
                ValidIssuer = "SmartCart",
                ValidateAudience = true,
                ValidAudience = "SmartCart",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            options.AddPolicy("CustomerOnly", policy => policy.RequireRole("Customer"));
        });

        return services;
    }
}
