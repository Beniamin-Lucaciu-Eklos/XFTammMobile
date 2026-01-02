using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Voltage variations reading", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class VoltageVariationsReadingElectricCommandContentV1 : IVoltageVariationsReadingElectricCommandContentV1
    {
        public MdmVoltageVariationsReadingPeriod? Period { get; set; }
    }
}
