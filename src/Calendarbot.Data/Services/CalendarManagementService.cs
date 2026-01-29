using Calendarbot.Data.Models;
using Calendarbot.Data.Repositories;

namespace Calendarbot.Data.Services;

internal class CalendarManagementService(
    IGuildRepository guildRepository,
    ICalendarRepository calendarRepository,
    IGuildCalendarRepository guildCalendarRepository,
    DatabaseContext context) : ICalendarManagementService
{
    public async Task<GuildCalendar> CreateCalendarWithGuildAsync(
        string discordGuildId,
        string googleCalendarId,
        string timezone,
        int pollIntervalMinutes,
        string discordChannelId)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // Get or create guild
            var guild = await guildRepository.GetByDiscordIdAsync(discordGuildId);
            guild ??= await guildRepository.CreateAsync(new Guild { DiscordId = discordGuildId });

            // Get or create calendar
            var calendar = await calendarRepository.GetByGoogleIdAsync(googleCalendarId);
            calendar ??= await calendarRepository.CreateAsync(new Calendar
            {
                GoogleId = googleCalendarId, Timezone = timezone, PollIntervalMinutes = pollIntervalMinutes
            });

            // Create GuildCalendar without messageId (will be set later)
            var guildCalendar = new GuildCalendar
            {
                GuildId = guild.Id, CalendarId = calendar.Id, ChannelId = discordChannelId, MessageId = string.Empty
            };

            await guildCalendarRepository.CreateAsync(guildCalendar);
            await transaction.CommitAsync();

            return guildCalendar;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<GuildCalendar> SetMessageIdAsync(
        int guildId,
        int calendarId,
        string channelId,
        string messageId)
    {
        var guildCalendar = await guildCalendarRepository.GetByIdAsync(guildId, calendarId, channelId, string.Empty);

        if (guildCalendar == null)
        {
            throw new InvalidOperationException(
                $"GuildCalendar not found for Guild {guildId}, Calendar {calendarId}, Channel {channelId}");
        }

        guildCalendar.MessageId = messageId;
        return await guildCalendarRepository.UpdateAsync(guildCalendar);
    }

    public async Task<IEnumerable<GuildCalendar>> GetGuildCalendarsAsync(int guildId)
    {
        return await guildCalendarRepository.GetByGuildIdAsync(guildId);
    }
}