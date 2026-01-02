using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class InstalledConnectedEquipmentV1 : ITrnDto
    {
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Installation date
        /// </summary>
        [TrnMap(MdmProperty.InstallationDate)]
        public DateTime? InstallationDate { get; set; }

        /// <summary>
        /// Removal date (null if still installed)
        /// </summary>
        [TrnMap(MdmProperty.RemovalDate)]
        public DateTime? RemovalDate { get; set; }
    }
}