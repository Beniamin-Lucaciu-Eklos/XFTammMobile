using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationSessionStatisticsInfoV1 : ITrnDto
    {
        /// <summary>
        /// Source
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
        public int DurationSecs { get; set; }

        /// <summary>
        /// Received Packets Count
        /// </summary>
        [TrnMap(MdmProperty.ReceivedPacketsCount)]
        public int ReceivedPacketsCount { get; set; }

        /// <summary>
        /// Sent Packets Count
        /// </summary>
        [TrnMap(MdmProperty.SentPacketsCount)]
        public int SentPacketsCount { get; set; }

        /// <summary>
        /// Received Bytes Count
        /// </summary>
        [TrnMap(MdmProperty.ReceivedBytesCount)]
        public int ReceivedBytesCount { get; set; }

        /// <summary>
        /// Sent Bytes Count
        /// </summary>
        [TrnMap(MdmProperty.SentBytesCount)]
        public int SentBytesCount { get; set; }

        /// <summary>
        /// Acquisition Date
        /// </summary>
        [TrnMap(MdmProperty.AcquisitionDate)]
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>
        /// Mode
        /// </summary>
        [TrnMap(MdmProperty.Mode)]
        public TrnEnum<MdmDeviceCommunicationMode> Mode { get; set; }

        /// <summary>
        /// Last Hes Strategy Step
        /// </summary>
        [TrnMap(MdmProperty.LastHesStrategyStep)]
        public TrnEnum<HesStrategyStepKind> LastHesStrategyStep { get; set; }

        /// <summary>
        /// Result
        /// </summary>
        [TrnMap(MdmProperty.Result)]
        public TrnEnum<MdmDeviceCommunicationResult> Result { get; set; }

        /// <summary>
        /// Fail Reason
        /// </summary>
        [TrnMap(MdmProperty.FailReason)]
        public TrnEnum<MdmDeviceCommunicationFailReason> FailReason { get; set; }
    }
}