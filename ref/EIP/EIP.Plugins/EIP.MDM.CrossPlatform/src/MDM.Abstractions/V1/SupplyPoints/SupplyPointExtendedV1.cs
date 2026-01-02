using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointExtendedV1 : SupplyPointV1
    {
        /// <summary>
        /// Last state (order by UTSTA.DTEN desc)
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public SupplyStatusV1 Status { get; set; }

        /// <summary>
        /// Supply contract (actual)
        /// </summary>
        [TrnMap(MdmProperty.Contract)]
        public SupplyCurrentContractV1 Contract { get; set; }

        /// <summary>
        /// Supply Billing System
        /// </summary>
        [TrnMap(MdmProperty.BillingSystem)]
        public SupplyBillingSystemV1 BillingSystem { get; set; }

        /// <summary>
        /// Customer (actual)
        /// </summary>
        [TrnMap(MdmProperty.Customer)]
        public SupplyCustomerV1 Customer { get; set; }

        /// <summary>
        /// Meter on PdM
        /// </summary>
        [TrnMap(MdmProperty.Meter)]
        public MeterV1 Meter { get; set; }

        /// <summary>
        /// Meter installed on PdM
        /// </summary>
        [TrnMap(MdmProperty.InstalledMeter)]
        public InstalledMeterV1 InstalledMeter { get; set; }
        
        /// <summary>
        /// PhysicalDeliveryPointsCategory
        /// </summary>
        [TrnMap(MdmProperty.PhysicalDeliveryPointsCategory)]
        public TrnEnum<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }
    }
}