using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Update Operational Unit to hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UpdateOperationalUnitToHesCommandContentV1 : IOperationalUnitInfoCommandContentV1
    {
        public string Description { get; set; }

        public MdmOperationalUnitKind? Kind { get; set; }
    }
}
