using Calendarbot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Calendarbot.Data.Repositories;

internal class CalendarRepository(DatabaseContext context) : ICalendarRepository
{
    public async Task<Calendar?> GetByIdAsync(int id)
    {
        return await context.Calendars.FindAsync(id);
    }

    public async Task<Calendar?> GetByGoogleIdAsync(string googleId)
    {
        return await context.Calendars.FirstOrDefaultAsync(c => c.GoogleId == googleId);
    }

    public async Task<IEnumerable<Calendar>> GetAllAsync()
    {
        return await context.Calendars.ToListAsync();
    }

    public async Task<Calendar> CreateAsync(Calendar calendar)
    {
        context.Calendars.Add(calendar);
        await context.SaveChangesAsync();
        return calendar;
    }

    public async Task<Calendar> UpdateAsync(Calendar calendar)
    {
        context.Calendars.Update(calendar);
        await context.SaveChangesAsync();
        return calendar;
    }

    public async Task DeleteAsync(int id)
    {
        var calendar = await GetByIdAsync(id);
        if (calendar != null)
        {
            context.Calendars.Remove(calendar);
            await context.SaveChangesAsync();
        }
    }
}