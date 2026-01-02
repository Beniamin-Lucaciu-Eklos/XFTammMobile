using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments
{
    /// <summary>
    /// SupplyPointConnectedEquipment filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointConnectedEquipmentV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Supply Point Connected Equipment Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Id { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ConnectedEquipmentId { get; set; }

        /// <summary>
        /// Filter Supply Point Connected Equipment Serial Number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter ConnectedEquipmentSerialNumber { get; set; }

        /// <summary>
        /// Filter Supply Point Connected Equipment Installation Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter InstallationDate { get; set; }

        /// <summary>
        /// Filter Supply Point Connected Equipment Removal Date: GreaterOrEqual or LesserOrEqual or Null or NotNull or Between comparison is supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter RemovalDate { get; set; }

        /// <summary>
        /// Filter Supply Point Code: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Supply Point Id: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter SupplyPointId { get; set; }

        /// <summary>
        /// Filter Supply Point Connected Equipment Kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmConnectedEquipmentKind> ConnectedEquipmentKind { get; set; }
    }
}