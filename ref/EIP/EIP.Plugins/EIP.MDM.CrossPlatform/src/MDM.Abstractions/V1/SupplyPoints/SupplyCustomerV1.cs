using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    /// <summary>
    /// Represents the final customer associated to the Supply point. 
    /// E.g. when customer leaves and a new one comes, Supply point doesn't change, Customer does.
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyCustomerV1 : ITrnDto
    {
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Final customer
        /// </summary>
        [TrnMap(MdmProperty.Customer)]
        public CustomerV1 Customer { get; set; }

        /// <summary>
        /// Start date presence final customer on PdM
        /// </summary>
        [TrnMap(MdmProperty.From)]
        public DateTime? From { get; set; }

        /// <summary>
        /// End date presence final customer on PdM
        /// </summary>
        [TrnMap(MdmProperty.To)]
        public DateTime? To { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id);
        }
    }
}