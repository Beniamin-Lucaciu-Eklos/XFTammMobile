using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments
{
    /// <summary>
    /// WarehouseConnectedEquipment filters
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WarehouseConnectedEquipmentV1Filters : ITrnFilters
    {
        /// <summary>
        /// Filter Warehouse Connected Equipments Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter Id { get; set; }

        /// <summary>
        /// Filter Company Id: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter Company Description: Equal or Like comparison is supported, default is Equal. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter CompanyDescription { get; set; }

        /// <summary>
        /// Filter Warehouse Connected Equipments serial number: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SerialNumber { get; set; }

        /// <summary>
        /// Filter Warehouse Connected Equipments description: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter Description { get; set; }

        /// <summary>
        /// Filter Warehouse Connected Equipments kind: only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmConnectedEquipmentKind> Kind { get; set; }

        /// <summary>
        /// Filter PhoneNumber: only Equal comparison is supported. See <see cref="TrnStringFilter"/>.
        /// </summary>
        public TrnStringFilter PhoneNumber { get; set; }
    }
}