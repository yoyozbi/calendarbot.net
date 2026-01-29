using Calendarbot.Data.Models;

namespace Calendarbot.Data.Repositories;

internal interface ICalendarRepository
{
    Task<Calendar?> GetByIdAsync(int id);
    Task<Calendar?> GetByGoogleIdAsync(string googleId);
    Task<IEnumerable<Calendar>> GetAllAsync();
    Task<Calendar> CreateAsync(Calendar calendar);
    Task<Calendar> UpdateAsync(Calendar calendar);
    Task DeleteAsync(int id);
}