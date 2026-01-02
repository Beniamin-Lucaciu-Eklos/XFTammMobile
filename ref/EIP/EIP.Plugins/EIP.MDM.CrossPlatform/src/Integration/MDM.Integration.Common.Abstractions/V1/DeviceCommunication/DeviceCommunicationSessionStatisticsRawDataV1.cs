using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class DeviceCommunicationSessionStatisticsRawDataV1 : IDeviceCommunicationSessionStatisticsInfoRawDataV1, ITrnDto
    {
        /// <summary>
        /// External Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Source (Remote reading ID or Device serial number)
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public string Source { get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [TrnMap(MdmProperty.Date)]
        public DateTime? Date { get; set; }

        /// <summary>
        /// Duration Secs
        /// </summary>       
        [TrnMap(MdmProperty.DurationSecs)]
        public uint? DurationSecs { get; set; }

        /// <summary>
        /// Received Packets Count
        /// </summary>       
        [TrnMap(MdmProperty.ReceivedPacketsCount)]
        public uint? ReceivedPacketsCount { get; set; }

        /// <summary>
        /// Sent Packets Count
        /// </summary>       
        [TrnMap(MdmProperty.SentPacketsCount)]
        public uint? SentPacketsCount { get; set; }

        /// <summary>
        /// Received Bytes Count
        /// </summary>       
        [TrnMap(MdmProperty.ReceivedBytesCount)]
        public uint? ReceivedBytesCount { get; set; }

        /// <summary>
        /// Sent Bytes Count
        /// </summary>       
        [TrnMap(MdmProperty.SentBytesCount)]
        public uint? SentBytesCount { get; set; }

        /// <summary>
        /// Device communication device
        /// </summary>       
        [TrnMap(MdmProperty.Result)]
        public MdmDeviceCommunicationResult? Result { get; set; }

        /// <summary>
        /// Fail Reason
        /// </summary>       
        [TrnMap(MdmProperty.Mode)]
        public MdmDeviceCommunicationMode? Mode { get; set; }

        /// <summary>
        /// Fail Reason
        /// </summary>       
        [TrnMap(MdmProperty.FailReason)]
        public MdmDeviceCommunicationFailReason? FailReason { get; set; }

        /// <summary>
        /// The command id specified to HES to communicate with device
        /// </summary>
        [TrnMap(MdmProperty.CommandExternalId)]
        public string CommandExternalId { get; set; }

        /// <summary>
        /// OBSOLETE: Use the LastHesStrategyStep property
        /// </summary>       
        [TrnMap(MdmProperty.LastHesStrategyCompletedStep)]
        [Obsolete("Use the LastHesStrategyStep property")]
        public HesStrategyStepKind? LastHesStrategyCompletedStep { get; set; }

        /// <summary>
        /// Last Hes strategy step (failed or completed, depends on the outcome of the communication)
        /// </summary>       
        [TrnMap(MdmProperty.LastHesStrategyStep)]
        public HesStrategyStepKind? LastHesStrategyStep { get { return _lastHesStrategyStep.HasValue ? _lastHesStrategyStep : LastHesStrategyCompletedStep; } set => _lastHesStrategyStep = value; }
        private HesStrategyStepKind? _lastHesStrategyStep;

        /// <summary>
        /// Hes strategy completed step
        /// </summary>
        public List<HesStrategyStepKind> HesStrategyCompletedSteps { get; set; }
    }
}
