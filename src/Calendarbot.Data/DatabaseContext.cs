using Calendarbot.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Calendarbot.Data;

internal class DatabaseContext : DbContext
{
    private readonly ILoggerFactory _loggerFactory;

    public DatabaseContext(ILoggerFactory loggerFactory)
    {
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = Path.Join(path, "CalendarDatabase.db");
    }

    public DbSet<Calendar> Calendars { get; set; }
    public DbSet<Guild> Guilds { get; set; }
    public DbSet<GuildCalendar> GuildCalendars { get; set; }

    public string DbPath { get; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}")
            .UseLoggerFactory(_loggerFactory)
            .EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Guild
        modelBuilder.Entity<Guild>(entity =>
        {
            entity.HasKey(g => g.Id);
            entity.HasIndex(g => g.DiscordId).IsUnique();
            entity.Property<string>(nameof(Guild.DiscordId))
                .HasMaxLength(20);
        });

        // Configure Calendar
        modelBuilder.Entity<Calendar>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.GoogleId).IsUnique();
            entity.Property<string>(nameof(Calendar.GoogleId))
                .HasMaxLength(20);
        });

        // Configure GuildCalendar
        modelBuilder.Entity<GuildCalendar>(entity =>
        {
            entity.HasKey(gc => new { gc.GuildId, gc.CalendarId, gc.ChannelId, gc.MessageId });

            entity.HasOne(gc => gc.Guild)
                .WithMany(g => g.GuildCalendars)
                .HasForeignKey(gc => gc.GuildId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(gc => gc.Calendar)
                .WithMany(c => c.GuildCalendars)
                .HasForeignKey(gc => gc.CalendarId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property<string>(nameof(GuildCalendar.MessageId))
                .HasMaxLength(20);

            entity.Property<string>(nameof(GuildCalendar.ChannelId))
                .HasMaxLength(20);

            entity.Property<string>(nameof(Calendar.Timezone))
                .HasMaxLength(35);
        });
    }
}