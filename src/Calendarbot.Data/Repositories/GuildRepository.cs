using Calendarbot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Calendarbot.Data.Repositories;

internal class GuildRepository(DatabaseContext context) : IGuildRepository
{
    public async Task<Guild?> GetByIdAsync(int id)
    {
        return await context.Guilds.FindAsync(id);
    }

    public async Task<Guild?> GetByDiscordIdAsync(string discordId)
    {
        return await context.Guilds.FirstOrDefaultAsync(g => g.DiscordId == discordId);
    }

    public async Task<IEnumerable<Guild>> GetAllAsync()
    {
        return await context.Guilds.ToListAsync();
    }

    public async Task<Guild> CreateAsync(Guild guild)
    {
        context.Guilds.Add(guild);
        await context.SaveChangesAsync();
        return guild;
    }

    public async Task<Guild> UpdateAsync(Guild guild)
    {
        context.Guilds.Update(guild);
        await context.SaveChangesAsync();
        return guild;
    }

    public async Task DeleteAsync(int id)
    {
        var guild = await GetByIdAsync(id);
        if (guild != null)
        {
            context.Guilds.Remove(guild);
            await context.SaveChangesAsync();
        }
    }
}