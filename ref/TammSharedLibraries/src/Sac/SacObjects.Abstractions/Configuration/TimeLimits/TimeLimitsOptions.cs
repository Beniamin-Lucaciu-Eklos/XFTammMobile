using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

public class TimeLimitsOptions : TrnOptions, ITrnAcquireService<TimeLimitsOptions>
{
    public const string SectionKey = "TimeLimits";

    public TimeLimitsOptions Acquire(TimeLimitsOptions other)
    {
        if (other is not null && other != this)
        {
            Limits = new List<TimeLimits>(other.Limits ?? new List<TimeLimits>());
        }

        return this;
    }

    public List<TimeLimits> Limits { get; set; }
}
