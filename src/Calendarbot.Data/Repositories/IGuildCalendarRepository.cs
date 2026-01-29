using Calendarbot.Data.Models;

namespace Calendarbot.Data.Repositories;

internal interface IGuildCalendarRepository
{
    Task<GuildCalendar?> GetByIdAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId);

    Task<IEnumerable<GuildCalendar>> GetByGuildIdAsync(int guildId);
    Task<IEnumerable<GuildCalendar>> GetByCalendarIdAsync(int calendarId);
    Task<GuildCalendar> CreateAsync(GuildCalendar guildCalendar);
    Task<GuildCalendar> UpdateAsync(GuildCalendar guildCalendar);

    Task DeleteAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId);
}