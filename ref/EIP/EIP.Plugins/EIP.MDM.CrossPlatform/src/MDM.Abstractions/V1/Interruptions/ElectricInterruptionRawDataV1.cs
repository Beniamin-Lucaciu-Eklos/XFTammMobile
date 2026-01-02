using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [ExcludeFromCodeCoverage]
    public class ElectricInterruptionRawDataV1
    {
        public string DeviceSerialNumber { get; set; }
        public string RemoteReadingId { get; set; }
        public string SupplyPointCode { get; set; }
        public DateTime? AcquisitionDate { get; set; }
        public MdmElectricInterruptionKind? Kind { get; set; }
        public MdmElectricPowerPhase? Phase { get; set; }
        public DateTime? StartDate { get; set; }
        public long? DurationSecs { get; set; }
        public ElectricInterruptionStatisticsV1 Statistics { get; set; } = new ElectricInterruptionStatisticsV1();

        public DateTime? EndDate => StartDate.HasValue && DurationSecs.HasValue ? StartDate.Value.AddSeconds(DurationSecs.Value) : null;
    }

    public static class ElectricInterruptionRawDataExtensions
    {
        public static List<InternalElectricInterruptionV1> ToInternalElectricInterruption(this List<ElectricInterruptionRawDataV1> interruptions, InternalStandAloneCommandV1 iscmd)
        {
            var iintr = new List<InternalElectricInterruptionV1>();

            if (!interruptions.IsNullOrEmpty())
            {
                interruptions.ForEach(x =>
                {
                    iintr.Add(new InternalElectricInterruptionV1()
                    {
                        RawData = x,
                        CommandId = iscmd.Id,
                        CompanyId = iscmd.Company.Id,
                        DeviceId = iscmd.TargetId,
                        SupplyPointId = iscmd.SupplyPointId,
                        ReceivingDate = iscmd.HesCommand?.OutcomeDate ?? DateTime.Now,                        
                    });
                });
            }

            return iintr;
        }
    }
}
