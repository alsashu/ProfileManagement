using Microsoft.AspNetCore.Authorization;

namespace UMS.API.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddUmsAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("UMSAccess", policy =>
                policy.RequireRole("Admin", "SuperAdmin"))
            .AddPolicy("SuperAdminOnly", policy =>
                policy.RequireRole("SuperAdmin"));

        return services;
    }
}
