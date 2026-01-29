using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Calendarbot.Discord.Services.Commands;

internal class PingCommand : ICommand
{
    private readonly ILogger<PingCommand> _logger;
    private readonly IServiceProvider _serviceProvider;

    public PingCommand(
        ILogger<PingCommand> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ??
                           throw new ArgumentNullException(nameof(serviceProvider));

        Command = new SlashCommandBuilder().WithName("ping")
            .WithDescription("Test your latency between you and the bot")
            .Build();
    }

    public SlashCommandProperties Command { get; }

    public async Task ExecuteAsync(SocketSlashCommand command)
    {
        var client = _serviceProvider.GetRequiredService<IDiscordClientService>();
        var latency = client.CurrentLatency;

        await command.RespondAsync($"Pong in {latency}ms !");
    }
}