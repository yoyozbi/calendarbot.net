namespace Calendarbot.Data.Models;

public class Calendar
{
    public int Id { get; set; }
    public required string GoogleId { get; set; }
    public required string Timezone { get; set; }
    public int PollIntervalMinutes { get; set; }

    public ICollection<GuildCalendar> GuildCalendars { get; set; } = new List<GuildCalendar>();
}