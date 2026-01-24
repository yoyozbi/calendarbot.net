namespace Calendarbot.Discord.Services;

internal interface IDiscordClientService
{
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
}

