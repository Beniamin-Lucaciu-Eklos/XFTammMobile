using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Update Work Force Operator to hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UpdateWorkForceOperatorToHesCommandContentV1 : IWorkForceOperatorInfoCommandContentV1
    {
        public string Description { get; set; }
        
        public string Email { get; set; }

        public List<string> OperationalUnitExternalId { get; set; }
    }
}
