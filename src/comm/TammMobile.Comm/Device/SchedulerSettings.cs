using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Comm.Device
{
    public class SchedulerSettings
    {
        public TimeSpan JobInterval { get; set; }

        public TimeSpan ExclusiveAccessDelay { get; set; } = TimeSpan.Zero;

        public TimeSpan MaxExecutionTime { get; set; } = TimeSpan.Zero;

        public int? MaxJobExecutionCount { get; set; }

        public int? MaxFailedJobRetries { get; set; }
    }
}
