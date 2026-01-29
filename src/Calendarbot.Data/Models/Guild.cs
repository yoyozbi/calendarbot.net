namespace Calendarbot.Data.Models;

public class Guild
{
    public int Id { get; set; }
    public required string DiscordId { get; set; }

    public ICollection<GuildCalendar> GuildCalendars { get; set; } = new List<GuildCalendar>();
}