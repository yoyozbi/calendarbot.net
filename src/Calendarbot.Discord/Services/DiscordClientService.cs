using Calendarbot.Core;
using Calendarbot.Discord.Extensions;
using Calendarbot.Discord.Services.Commands;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Calendarbot.Discord.Services;

internal class DiscordClientService : IDiscordClientService
{
    private readonly DiscordSocketClient _client;
    private readonly BotConfiguration _configuration;
    private readonly IEnumerable<ICommand> _commands;
    private readonly ILogger<DiscordClientService> _logger;

    public DiscordClientService(
        DiscordSocketClient client,
        IOptions<BotConfiguration> configuration,
        IEnumerable<ICommand> commands,
        ILogger<DiscordClientService> logger)
    {
        _client =
            client ?? // Wacky hack to avoid passing DiscordSocketClient everywhere
            throw new ArgumentNullException(nameof(client));
        _configuration = configuration.Value ??
                         throw new ArgumentNullException(nameof(configuration));
        _commands = commands ?? throw new ArgumentNullException(nameof(commands));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Logging in..");
        try
        {
            await _client.LoginAsync(TokenType.Bot, _configuration.Token, true);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Failed to log in");
        }

        _client.Log += LogAsync;
        _client.Ready += OnReady;

        _logger.LogInformation("Successfully logged in, starting client");
        await _client.StartAsync();

        _logger.LogInformation("Registering commands...");
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _client.StopAsync();
    }

    private async Task OnReady()
    {
        _logger.LogInformation("Discord client is connected and ready.");
        foreach (var command in _commands)
        {
            try
            {
                await _client.CreateGlobalApplicationCommandAsync(command.Command);
                _logger.LogInformation("Registered command: {CommandName}",
                    command.Command.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register command: {CommandName}",
                    command.Command.Name);
            }
        }
    }

    private async Task OnSlashCommandExecuted(SocketSlashCommand interaction)
    {
        _logger.LogInformation("Received interaction {}", interaction);

        var command =
            _commands.FirstOrDefault(t =>
                t.Command.Name.Value == interaction.CommandName);
        if (command == null)
        {
            _logger.LogWarning("No command found for interaction {InteractionName}",
                interaction.CommandName);
            return;
        }

        try
        {
            await command.ExecuteAsync(interaction);
            _logger.LogInformation("Executed command: {CommandName}",
                command.Command.Name);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing command: {CommandName}",
                command.Command.Name);
            await interaction.RespondAsync("An error occured, please try again");
        }
    }


    private Task LogAsync(LogMessage message)
    {
        var logLevel = message.Severity.ToLogLevel();
        if (!_logger.IsEnabled(logLevel))
        {
            return Task.CompletedTask;
        }

        _logger.Log(logLevel, message.Exception, "{message}", message.Message);
        return Task.CompletedTask;
    }
}

