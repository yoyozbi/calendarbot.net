using System.ComponentModel.DataAnnotations;

namespace Calendarbot.Core;

public class BotConfiguration
{
    public const string ConfigurationKey = "Calendarbot";

    [Required] public required string Token { get; set; }

    [Required] public required string ClientID { get; set; }
}