using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Sim;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceExtendedV1 : DeviceV1
    {
        [TrnMap(MdmProperty.SentToHes)]
        public string SentToHes { get; set; }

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

        /// <summary>
        /// Data of any associated sim
        /// </summary>
        [TrnMap(MdmProperty.Sim)]
        public SimReducedV1 Sim { get; set; }
    }
}
