using Calendarbot.Core;
using Microsoft.Extensions.Options;

namespace Calendarbot.Discord;

[OptionsValidator]
internal partial class ValidateBotConfiguration : IValidateOptions<BotConfiguration>
{
}