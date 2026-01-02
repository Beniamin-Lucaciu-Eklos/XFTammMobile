using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public class TslMetricsOptions : TrnMetricsSettings
{
    public bool ProcessingAndExportEnabled { get; set; }

    public bool EnelMeterLoadProfileAcquiredMessagesMetricEnabled { get; set; }

    public bool EnelMeterInsertedLoadProfilesMetricEnabled { get; set; }

    public bool McdmProcessedLoadProfilesMetricEnabled { get; set; }

    public DateTime StartValidityDate { get; set; }

    public bool IsValid => StartValidityDate != DateTime.MinValue && StartValidityDate != DateTime.MaxValue;
}
