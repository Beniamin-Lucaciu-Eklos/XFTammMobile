using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceFirmwareV1 : ITrnDto
    {
        /// <summary>
        /// Id of uploaded file (returned by server)
        /// </summary>
        [TrnMap(MdmProperty.UploadedFileId)]
        public string UploadedFileId { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Protocol used by Hes for the communication (manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.HesProtocolCode)]
        public string HesProtocolCode { get; set; }

        /// <summary>
        /// Additional Information
        /// </summary>
        [TrnMap(MdmProperty.AdditionalInfo)]
        public DeviceFirmwareAdditionalInfoV1 AdditionalInfo { get; set; }

        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Description), Description)
                .Add(nameof(HesProtocolCode), HesProtocolCode)
                .AddIf(() => nameof(AdditionalInfo), AdditionalInfo)
                .Add(nameof(UploadedFileId), UploadedFileId);
        }
    }
}