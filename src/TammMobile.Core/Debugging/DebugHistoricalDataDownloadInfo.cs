#if DEBUG_TEST_FEATURES
using System;

namespace TammMobile.Core.Debugging;

public class DebugHistoricalDataDownloadInfo
{
    public bool Enabled { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }
}
#endif