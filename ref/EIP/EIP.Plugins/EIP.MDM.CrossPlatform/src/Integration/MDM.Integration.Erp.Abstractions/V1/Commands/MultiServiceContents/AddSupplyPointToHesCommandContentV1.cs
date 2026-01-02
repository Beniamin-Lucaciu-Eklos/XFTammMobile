using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    /// <summary>
    /// Content about command request of type "Add Supply Point to hes" (for all services)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddSupplyPointToHesCommandContentV1 : ISupplyPointInfoCommandContentV1
    {
        public MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }

        public string LineExternalId { get; set; }

        public string SupplyPointGroup { get; set; }

        public string PositionAddress { get; set; }

        public string PositionMunicipality { get; set; }
    }
}
