using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions.V1.DeviceHesProtocols
{
    /// <summary>
    /// Content about Device Hes Protocol
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class), ExcludeFromCodeCoverage]
    public class DeviceHesProtocolV1 : ITrnDto
    {
        /// <summary>
        /// (HES) Code
        /// </summary>
        [TrnMap(TammSharedProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(TammSharedProperty.Description)]
        public string Description { get; set; }
    }
}
