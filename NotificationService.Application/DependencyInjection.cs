using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Features.Notifications.GetNotifications;
using NotificationService.Application.Features.Notifications.GetUnreadNotifications;
using NotificationService.Application.Features.Notifications.MarkAsRead;

namespace NotificationService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<GetNotificationsHandler>();
            services.AddScoped<GetUnreadNotificationsHandler>();
            services.AddScoped<MarkAsReadHandler>();
            return services;
        }
    }
}
