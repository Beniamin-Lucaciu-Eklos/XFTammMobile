using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Content about Work order readings with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderReadingElectricContentV1 : WorkOrderReadingContentBaseV1
    {
        /// <summary>
        /// Reading Type
        /// </summary>
        public MdmElectricReadingType? Type { get; set; }

        /// <summary>
        /// Value for tariff rate 1
        /// </summary>
        public double? ValueRate1 { get; set; }

        /// <summary>
        /// Value for tariff rate 2
        /// </summary>
        public double? ValueRate2 { get; set; }

        /// <summary>
        /// Value for tariff rate 3
        /// </summary>
        public double? ValueRate3 { get; set; }

        /// <summary>
        /// Value for tariff rate 4
        /// </summary>
        public double? ValueRate4 { get; set; }

        /// <summary>
        /// Value for tariff rate 5
        /// </summary>
        public double? ValueRate5 { get; set; }

        /// <summary>
        /// Value for tariff rate 6
        /// </summary>
        public double? ValueRate6 { get; set; }

        /// <summary>
        /// Value Total
        /// </summary>
        public double? ValueTotal { get; set; }

    }
}
