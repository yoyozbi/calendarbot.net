using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Calendarbot.Discord.Services.Commands;

internal class PingCommand : ICommand
{
    private readonly ILogger<PingCommand> _logger;
    private readonly DiscordSocketClient _client;

    public PingCommand(
        ILogger<PingCommand> logger,
        DiscordSocketClient client)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _client = client ?? throw new ArgumentNullException(nameof(client));

        Command = new SlashCommandBuilder().WithName("ping")
            .WithDescription("Test your latency between you and the bot")
            .Build();
    }

    public SlashCommandProperties Command { get; }

    public async Task ExecuteAsync(SocketSlashCommand command)
    {
        var latency = _client.Latency;

        await command.RespondAsync($"Pong in {latency}ms !");
    }
}