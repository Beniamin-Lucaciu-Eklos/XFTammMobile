using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Log.CustomProvider;

public sealed class ColorConsoleLoggerConfiguration
{
    public int EventId { get; set; }

    public Dictionary<LogLevel, ConsoleColor> LogLevelToColorMap { get; set; } = new Dictionary<LogLevel, ConsoleColor>()
    {
        [LogLevel.Information] = ConsoleColor.Green
    };
}