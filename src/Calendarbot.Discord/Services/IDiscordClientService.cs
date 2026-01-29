namespace Calendarbot.Discord.Services;

internal interface IDiscordClientService
{
    bool IsStarted { get; }

    int CurrentLatency { get; }

    IObservable<bool> ConnectionStateObservable { get; }

    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
}