using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class DeviceCommunicationSessionStatisticsRejectedV1 : ITrnDto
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
        /// (Source) Acquisition date
        /// </summary>       
        [TrnMap(MdmProperty.AcquisitionDate)]
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>
        /// Fail Reason
        /// </summary>       
        [TrnMap(MdmProperty.Mode)]
        public TrnEnum<MdmDeviceCommunicationMode> Mode { get; set; }

        /// <summary>
        /// Last Hes Strategy Step
        /// </summary>       
        [TrnMap(MdmProperty.LastHesStrategyStep)]
        public TrnEnum<HesStrategyStepKind> LastHesStrategyStep { get; set; }

        /// <summary>
        /// Device communication device
        /// </summary>       
        [TrnMap(MdmProperty.Result)]
        public TrnEnum<MdmDeviceCommunicationResult> Result { get; set; }

        /// <summary>
        /// Fail Reason
        /// </summary>       
        [TrnMap(MdmProperty.FailReason)]
        public TrnEnum<MdmDeviceCommunicationFailReason> FailReason { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public WarehouseDeviceV1 Device { get; set; }

        /// <summary>
        /// Company to which the PdM is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }
}
