using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceFirmwareInfoV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// File
        /// </summary>
        [TrnMap(MdmProperty.File)]
        public TrnWebApiFileInfo File { get; set; }

        /// <summary>
        /// Identification of content
        /// </summary>
        [TrnMap(MdmProperty.ContentId)]
        public string ContentId { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceFirmwareStatus> Status { get; set; }

        /// <summary>
        /// Protocol used by Hes for the communication (manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.HesProtocol)]
        public DeviceHesProtocolV1 HesProtocol { get; set; } = new DeviceHesProtocolV1();

        /// <summary>
        /// Additional Information
        /// </summary>
        [TrnMap(MdmProperty.AdditionalInfo)]
        public DeviceFirmwareAdditionalInfoV1 AdditionalInfo { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Update Date
        /// </summary>
        [TrnMap(MdmProperty.UpdateDate)]
        public DateTime? UpdateDate { get; set; }

        /// <summary>
        /// Last date alignment with all HES
        /// </summary>
        [TrnMap(MdmProperty.HesAlignmentDate)]
        public DateTime? HesAlignmentDate { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .AddIf(() => nameof(File.Name), File?.Name)
                .Add(nameof(HesProtocol), HesProtocol?.Code);
        }
    }
}