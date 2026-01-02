using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

public interface ITimeLimitsOptionsService : ITrnOptionsService<TimeLimitsOptions>
{
    IReadOnlyList<TimeLimits> Limits { get; }
}

public class TimeLimitsOptionsService : TrnOptionsMonitorService<TimeLimitsOptions>, ITimeLimitsOptionsService
{
    public TimeLimitsOptionsService(IOptionsMonitor<TimeLimitsOptions> options)
        : base(options)
    {
    }

    public IReadOnlyList<TimeLimits> Limits => Options.Limits;
}
