using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceReducedV1 : DeviceMainInfoV1
    {
        /// <summary>
        /// Description (field read-only calculated by Brand+Model)
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Brand
        /// </summary>
        [TrnMap(MdmProperty.Brand)]
        public string Brand { get; set; }

        /// <summary>
        /// Model
        /// </summary>
        [TrnMap(MdmProperty.Model)]
        public string Model { get; set; }

        /// <summary>
        /// Type of meter (integrated, mechanical)
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmDeviceKind> Kind { get; set; }
    }
}
