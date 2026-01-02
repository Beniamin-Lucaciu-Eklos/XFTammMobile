using System;

namespace Terranova.CrossPlatform.Core.Tests.Serialization
{
    public enum SampleFilterMode
    {
        First,
        Last,
        Equal,
    }

    public class SampleDto
    {
        public string Code { get; set; }
        public SampleFilterMode? FilterMode { get; set; }
        public DateTime? FromPeriod { get; set; }
        public DateTime? ToPeriod { get; set; }
        public DateTime? Day { get; set; }
        public TimeSpan? Duration { get; set; }
    }
}
