using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceFirmwareAdditionalInfoV1 : ITrnDto
    {
        /// <summary>
        /// Firmware category
        /// </summary>
        [TrnMap(MdmProperty.Category)]
        public string Category { get; set; }

        /// <summary>
        /// Identification code of device
        /// </summary>
        [TrnMap(MdmProperty.Cia)]
        public string Cia { get; set; }

        /// <summary>
        /// Size of firmware image
        /// </summary>
        [TrnMap(MdmProperty.FileSize)]
        public string FileSize { get; set; }

        /// <summary>
        /// Result of verification
        /// </summary>
        [TrnMap(MdmProperty.HashTag)]
        public string HashTag { get; set; }

        /// <summary>
        /// Numeric id of the firmware version
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Key for authentication
        /// </summary>
        [TrnMap(MdmProperty.Kdl)]
        public string Kdl { get; set; }

        ///<summary>
        /// Firmware identification
        /// </summary>
        [TrnMap(MdmProperty.Version)]
        public string Version { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Category), Category)
                .Add(nameof(Cia), Cia)
                .Add(nameof(FileSize), FileSize)
                .Add(nameof(HashTag), HashTag)
                .Add(nameof(Id), Id)
                .Add(nameof(Kdl), Kdl)
                .Add(nameof(Version), Version);
        }
    }
}
