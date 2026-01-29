using Calendarbot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Calendarbot.Data.Repositories;

internal class GuildCalendarRepository(DatabaseContext context) : IGuildCalendarRepository
{
    public async Task<GuildCalendar?> GetByIdAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId)
    {
        return await context.GuildCalendars
            .FirstOrDefaultAsync(gc => gc.GuildId == guildId && gc.CalendarId == calendarId &&
                                       gc.ChannelId == channelId && gc.MessageId == messageId);
    }

    public async Task<IEnumerable<GuildCalendar>> GetByGuildIdAsync(int guildId)
    {
        return await context.GuildCalendars
            .Where(gc => gc.GuildId == guildId)
            .Include(gc => gc.Guild)
            .Include(gc => gc.Calendar)
            .ToListAsync();
    }

    public async Task<IEnumerable<GuildCalendar>> GetByCalendarIdAsync(int calendarId)
    {
        return await context.GuildCalendars
            .Where(gc => gc.CalendarId == calendarId)
            .Include(gc => gc.Guild)
            .Include(gc => gc.Calendar)
            .ToListAsync();
    }

    public async Task<GuildCalendar> CreateAsync(GuildCalendar guildCalendar)
    {
        context.GuildCalendars.Add(guildCalendar);
        await context.SaveChangesAsync();
        return guildCalendar;
    }

    public async Task<GuildCalendar> UpdateAsync(GuildCalendar guildCalendar)
    {
        context.GuildCalendars.Update(guildCalendar);
        await context.SaveChangesAsync();
        return guildCalendar;
    }

    public async Task DeleteAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId)
    {
        var guildCalendar = await GetByIdAsync(guildId, calendarId, channelId, messageId);
        if (guildCalendar != null)
        {
            context.GuildCalendars.Remove(guildCalendar);
            await context.SaveChangesAsync();
        }
    }
}