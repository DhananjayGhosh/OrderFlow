
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Interfaces;
using NotificationService.Infrastructure.Persistence.Context;
using NotificationService.Infrastructure.Persistence.Repositories;

namespace NotificationService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // PostgreSQL Database Configuration
            services.AddDbContext<NotificationDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("NotificationDb")));

            // Repository Registration
            services.AddScoped<INotificationRepository, NotificationRepository>();

            // UnitOfWork Registration
            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<NotificationDbContext>());

            return services;
        }
    }
}
