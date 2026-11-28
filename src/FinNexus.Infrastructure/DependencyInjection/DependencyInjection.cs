using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

// Persistence
using FinNexus.Application.Common.Interfaces.Persistence;
using FinNexus.Infrastructure.Persistence.Context;

// Identity
using FinNexus.Application.Authentication.Interfaces;
using FinNexus.Infrastructure.Identity;
using FinNexus.Infrastructure.Identity.Settings;
using FinNexus.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Identity;

namespace FinNexus.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection("Jwt"))
                .Validate(
                    settings => !string.IsNullOrWhiteSpace(settings.Issuer),
                    "JWT Issuer must be provided."
                )
                .Validate(
                    settings => !string.IsNullOrWhiteSpace(settings.Audience),
                    "JWT Audience must be provided."
                )
                .Validate(
                    settings => !string.IsNullOrWhiteSpace(settings.SecretKey)
                        && settings.SecretKey.Length >= 32,
                    "JWT Secret Key must be provided and at least 32 characters long."
                )
                .Validate(
                    settings => settings.ExpirationMinutes > 0,
                    "JWT Expiration Minutes must be a positive number."
                )
                .ValidateOnStart();
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

            services.AddScoped<IIdentityService, IdentityService>();

            services.AddScoped<ITokenService, JwtTokenService>();

            return services;
        }
    }
}