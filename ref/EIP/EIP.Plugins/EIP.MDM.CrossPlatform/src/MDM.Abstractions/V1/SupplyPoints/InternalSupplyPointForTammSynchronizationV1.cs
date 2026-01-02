using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    public class InternalSupplyPointForTammSynchronizationV1 : ICoreTablesSynchronizationFields
    {
        public MdmServiceKind Service { get; set; }

        public string SupplyPointCode { get; set; }
        public string Street { get; set; }
        public int? StreetNumber { get; set; }
        public string StreetNumberExtension { get; set; }
        public string Municipality { get; set; }
        public MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }
        public string SupplyPointGroup { get; set; }
        public string LineExternalId { get; set; }
        
        public string ConvertToLiteral()
        {
            return @$"{ SupplyPointCode }|{Street}|{ (StreetNumber.HasValue ? StreetNumber : "") }|{StreetNumberExtension}|{Municipality}|{ (PhysicalDeliveryPointsCategory.HasValue ? PhysicalDeliveryPointsCategory.ToString() : "") }|{SupplyPointGroup}|{LineExternalId}";
        }
    }
}
