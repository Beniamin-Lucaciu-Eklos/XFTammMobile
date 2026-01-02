using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public class InternalImportedReadingForAlarmV1
    {
        public DateTime SamplingDate { get; set; }

        public MdmReadingValidity? Validity { get; set; }

        public double? TotalConsumption { get; set; }
    }
}
