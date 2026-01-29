using Calendarbot.Data.Models;

namespace Calendarbot.Data.Repositories;

internal interface IGuildRepository
{
    Task<Guild?> GetByIdAsync(int id);
    Task<Guild?> GetByDiscordIdAsync(string discordId);
    Task<IEnumerable<Guild>> GetAllAsync();
    Task<Guild> CreateAsync(Guild guild);
    Task<Guild> UpdateAsync(Guild guild);
    Task DeleteAsync(int id);
}