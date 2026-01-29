namespace Calendarbot.Data.Models;

public class GuildCalendar
{
    public int GuildId { get; set; }
    public int CalendarId { get; set; }
    public required string ChannelId { get; set; }
    public string? MessageId { get; set; }

    public Guild Guild { get; set; } = null!;
    public Calendar Calendar { get; set; } = null!;
}