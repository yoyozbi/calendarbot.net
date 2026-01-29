using Calendarbot.Core;
using Calendarbot.Discord.Extensions;
using Calendarbot.Discord.Services.Commands;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace Calendarbot.Discord.Services;

internal class DiscordClientService : IDiscordClientService
{
    private readonly DiscordSocketClient _client;
    private readonly IEnumerable<ICommand> _commands;
    private readonly BotConfiguration _configuration;

    private readonly ISubject<bool> _connectionStateSubject;
    private readonly ILogger<DiscordClientService> _logger;

    public DiscordClientService(
        IOptions<BotConfiguration> configuration,
        IEnumerable<ICommand> commands,
        ILogger<DiscordClientService> logger)
    {
        _configuration = configuration.Value ??
                         throw new ArgumentNullException(nameof(configuration));
        _commands = commands ?? throw new ArgumentNullException(nameof(commands));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _client = new DiscordSocketClient();

        IsStarted = false;
        _connectionStateSubject = new BehaviorSubject<bool>(false);
        ConnectionStateObservable = _connectionStateSubject.AsObservable();
    }

    public bool IsStarted { get; private set; }
    public int CurrentLatency => _client.Latency;

    public IObservable<bool> ConnectionStateObservable { get; }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (IsStarted)
        {
            throw new InvalidOperationException("Client already started.");
        }

        _logger.LogInformation("Logging in..");
        try
        {
            await _client.LoginAsync(TokenType.Bot, _configuration.Token);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Failed to log in");
        }

        _client.Log += LogAsync;
        _client.Ready += OnReady;
        _client.SlashCommandExecuted += OnSlashCommandExecuted;

        _logger.LogInformation("Successfully logged in, starting client");
        await _client.StartAsync();

        _logger.LogInformation("Registering commands...");
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (!IsStarted)
        {
            throw new InvalidOperationException("Client not started.");
        }

        await _client.StopAsync();

        ChangeConnectionState(false);
    }

    private async Task OnReady()
    {
        _logger.LogInformation("Discord client is connected and ready.");
        ChangeConnectionState(true);
        await RegisterCommands();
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

    private async Task RegisterCommands()
    {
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

    private void ChangeConnectionState(bool newState)
    {
        IsStarted = newState;
        _connectionStateSubject.OnNext(newState);
    }
}