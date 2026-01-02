using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Interruptions reading", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class InterruptionsReadingElectricCommandContentV1 : IInterruptionsReadingElectricCommandContentV1
    {
        public MdmInterruptionsReadingPeriod? Period { get; set; }
    }
}
