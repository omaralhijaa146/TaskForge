using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskForge.Domain.Shared;
using TaskForge.EntityFrameworkCore.Shared;
using TaskForge.Identity.Roles;
using TaskForge.Identity.Users;

namespace TaskForge.Identity;

public static class IdentityServiceRegistration
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration,bool isDevelopment=false)
    {
        var connectionString = configuration.GetConnectionString("DbConnectionString");
        services.AddDbContext<ApplicationIdentityDbContext>((sp,options) =>
            options.UseTaskForgeSqlServer(connectionString, "__IdentityMigrationsHistory").UseTaskForgeInterceptors(sp));

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationIdentityDbContext>();
        
        return services;
    }
}