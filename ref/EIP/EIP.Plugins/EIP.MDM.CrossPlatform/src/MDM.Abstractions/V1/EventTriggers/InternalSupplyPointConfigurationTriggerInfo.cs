using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    [ExcludeFromCodeCoverage]
    public class InternalSupplyPointConfigurationTriggerInfo
    {
        /// <summary>
        ///  UTE.KUT cifred
        /// </summary>
        public String Id { get; set; }

        public MdmServiceKind Service { get; set; }

        public string OldCode { get; set; }
        public string Code { get; set; }

        public string OldStreet { get; set; }
        public string Street { get; set; }

        public int? OldStreetNumber { get; set; }
        public int? StreetNumber { get; set; }

        public string OldStreetNumberExtension { get; set; }
        public string StreetNumberExtension { get; set; }

        public string OldMunicipality { get; set; }
        public string Municipality { get; set; }

        public string OldLineExternalId { get; set; }
        public string LineExternalId { get; set; }

        public MdmPhysicalDeliveryPointsCategory? OldPhysicalDeliveryPointsCategory { get; set; }
        public MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }

        public string OldSupplyPointGroup { get; set; }
        public string SupplyPointGroup { get; set; }
    }
}
