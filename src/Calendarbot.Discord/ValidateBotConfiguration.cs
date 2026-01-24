using Calendarbot.Core;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Calendarbot.Discord;

[OptionsValidator]
internal partial class ValidateBotConfiguration : IValidateOptions<BotConfiguration>
{
}