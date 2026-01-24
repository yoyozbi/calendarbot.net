using Calendarbot.Core;
using Calendarbot.Discord.Services;
using Calendarbot.Discord.Services.Commands;
using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Calendarbot.Discord;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var host = CreateHostBuilder(args);

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        var client = host.Services.GetRequiredService<IDiscordClientService>();

        var cancellationTokenSource = new CancellationTokenSource();
        try
        {
            await client.StartAsync(cancellationTokenSource.Token);
            await Task.Delay(Timeout.Infinite, cancellationTokenSource.Token);
        }
        catch (Exception e)
        {
            logger.LogCritical(e, "An unexpected exception happened");
        }
        finally
        {
            await client.StopAsync(CancellationToken.None);
        }
    }


    private static IHost CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureServices((
                hostContext,
                services) =>
            {
                ConfigureSettings(services, hostContext.Configuration);
                ConfigureServices(services);
            })
            .ConfigureLogging((
                context,
                logging) =>
            {
                logging.AddSerilog();
            })
            .ConfigureAppConfiguration((
                context,
                builder) =>
            {
                builder.AddJsonFile("appsettings.json", true, true)
                    .AddJsonFile(
                        $"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
                        true, true);
            })
            .Build();
    }

    private static IServiceCollection ConfigureServices(IServiceCollection services)
    {
        //TODO Add Data services and discord services
        return services
            .AddSingleton<IDiscordClient, DiscordSocketClient>()
            .AddSingleton<DiscordSocketClient>(provider =>
                provider.GetRequiredService<IDiscordClient>() as DiscordSocketClient ??
                throw new InvalidCastException(
                    "Cannot cast IDiscordClient into DiscordSocketClient."))
            .AddSingleton<IDiscordClientService, DiscordClientService>()
            .AddSingleton<ICommand, PingCommand>();
    }

    private static IServiceCollection ConfigureSettings(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<BotConfiguration>(
                configuration.GetSection(BotConfiguration.ConfigurationKey))
            .AddSingleton<IValidateOptions<BotConfiguration>, ValidateBotConfiguration>();

        return services;
    }
}