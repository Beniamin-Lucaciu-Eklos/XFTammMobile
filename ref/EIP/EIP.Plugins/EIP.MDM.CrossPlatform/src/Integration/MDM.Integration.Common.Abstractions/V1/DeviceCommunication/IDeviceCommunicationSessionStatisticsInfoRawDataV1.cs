using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsInfoRawDataV1 : ITrnDto
    {
        string Source { get; set; }

        DateTime? Date { get; set; }

        uint? DurationSecs { get; set; }

        uint? ReceivedPacketsCount { get; set; }

        uint? SentPacketsCount { get; set; }

        uint? ReceivedBytesCount { get; set; }

        uint? SentBytesCount { get; set; }

        [Obsolete("Use the LastHesStrategyStep property")]
        HesStrategyStepKind? LastHesStrategyCompletedStep { get; set; }

        HesStrategyStepKind? LastHesStrategyStep { get; set; }

        List<HesStrategyStepKind> HesStrategyCompletedSteps { get; set; }

        MdmDeviceCommunicationResult? Result { get; set; }

        MdmDeviceCommunicationMode? Mode { get; set; }

        MdmDeviceCommunicationFailReason? FailReason { get; set; }
    }
}
