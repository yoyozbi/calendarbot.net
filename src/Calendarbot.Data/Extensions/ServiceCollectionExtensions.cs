using Calendarbot.Data.Repositories;
using Calendarbot.Data.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Calendarbot.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<DatabaseContext>();

        // Register repositories
        services.AddScoped<IGuildRepository, GuildRepository>();
        services.AddScoped<ICalendarRepository, CalendarRepository>();
        services.AddScoped<IGuildCalendarRepository, GuildCalendarRepository>();

        // Register services
        services.AddScoped<ICalendarManagementService, CalendarManagementService>();

        return services;
    }
}