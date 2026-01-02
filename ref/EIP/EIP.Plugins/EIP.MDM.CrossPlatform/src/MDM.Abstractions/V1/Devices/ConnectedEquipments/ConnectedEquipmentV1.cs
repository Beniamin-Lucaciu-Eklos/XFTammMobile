using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ConnectedEquipmentV1 : DeviceV1
    {
        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.ConnectedEquipmentKind)]
        public TrnEnum<MdmConnectedEquipmentKind> ConnectedEquipmentKind { get; set; }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.Detail1)]
        public string Detail1 { get; set; }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.Detail2)]
        public string Detail2 { get; set; }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.Detail3)]
        public string Detail3 { get; set; }
    }
}
