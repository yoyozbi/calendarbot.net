using Discord;
using Discord.WebSocket;

namespace Calendarbot.Discord.Services.Commands;

internal interface ICommand
{
    SlashCommandProperties Command { get; }

    Task ExecuteAsync(SocketSlashCommand command);
}
