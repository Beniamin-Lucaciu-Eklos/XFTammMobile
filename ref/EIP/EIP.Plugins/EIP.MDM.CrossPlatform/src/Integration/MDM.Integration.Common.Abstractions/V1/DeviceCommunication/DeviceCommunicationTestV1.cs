using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceCommunicationTestV1 : ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Customer
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }


        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmDeviceCommunicationTestSource> Source { get; set; }

        /// <summary>
        /// RemoteReadingId
        /// </summary>
        [TrnMap(MdmProperty.RemoteReadingId)]
        public string RemoteReadingId { get; set; }

        /// <summary>
        /// RemoteReadingId
        /// </summary>
        [TrnMap(MdmProperty.DeviceContactAddress)]
        public string DeviceContactAddress { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceCommunicationTestStatus> Status { get; set; }

        /// <summary>
        /// DeviceCommunicationInfo
        /// </summary>
        [TrnMap(MdmProperty.DeviceCommunicationInfo)]
        public DeviceCommunicationSessionStatisticsInfoV1 DeviceCommunicationInfo { get; set; }

        /// <summary>
        /// CreationDate
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        /// <summary>
        /// HesPlugin
        /// </summary>
        [TrnMap(MdmProperty.HesPlugin)]
        public HesPluginMainInfoV1 HesPlugin { get; set; }

        /// <summary>
        /// HesProtocol
        /// </summary>
        [TrnMap(MdmProperty.HesProtocol)]
        public DeviceHesProtocolV1 HesProtocol { get; set; }

        /// <summary>
        /// EndDate
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// The command id specified to HES to communicate with device
        /// </summary>
        [TrnMap(MdmProperty.CommandExternalId)]
        public string CommandExternalId { get; set; }


        /// <summary>
        /// ApplyDeviceClockSynchronizationStrategy
        /// </summary>
        [TrnMap(MdmProperty.ApplyDeviceClockSynchronizationStrategy)]
        public bool? ApplyDeviceClockSynchronizationStrategy { get; set; }
    }
}
