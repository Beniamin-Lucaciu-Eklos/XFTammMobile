using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmHealthSettings : TrnHealthSettings
    {
        public const int DefaultTaskDelayThresholdDeltaSec = 1200;

        public MdmHealthSettings()
        {
            TaskDelayThresholdDeltaSec = DefaultTaskDelayThresholdDeltaSec;

            ExecutionSettings = new MdmHealthExecutionSettings();
        }

        public MdmHealthExecutionSettings ExecutionSettings { get; }

        public DateTime StartValidityDate { get; set; }

        public int TaskDelayThresholdDeltaSec { get; set; }

        public bool IsValid => StartValidityDate != DateTime.MinValue && StartValidityDate != DateTime.MaxValue;
    }
}
