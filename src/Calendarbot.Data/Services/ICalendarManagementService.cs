using Calendarbot.Data.Models;

namespace Calendarbot.Data.Services;

public interface ICalendarManagementService
{
    Task<GuildCalendar> CreateCalendarWithGuildAsync(
        string discordGuildId,
        string googleCalendarId,
        string timezone,
        int pollIntervalMinutes,
        string discordChannelId);

    Task<GuildCalendar> SetMessageIdAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId);

    Task<IEnumerable<GuildCalendar>> GetGuildCalendarsAsync(int guildId);
}