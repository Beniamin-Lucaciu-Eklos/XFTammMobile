using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Measurement Reprogramming", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeasurementReprogrammingElectricCommandContentV1 : ICommandContent
    {
        public List<MdmMeasurementReprogrammingKind> Kind { get; set; }
        public LoadProfileReprogrammingElectricCommandContentV1 LoadProfileReprogramming { get; set; }
        public DailyClosureReprogrammingElectricCommandContentV1 DailyClosureReprogramming { get; set; }
    }
}
