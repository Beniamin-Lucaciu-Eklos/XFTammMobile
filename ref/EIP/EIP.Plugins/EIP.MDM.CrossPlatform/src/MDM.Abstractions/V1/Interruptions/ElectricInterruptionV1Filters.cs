using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ElectricInterruptionV1Filters: ITrnFilters
    {
        /// <summary>
        /// Filter CompanyId: only Equal comparison is supported. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter CompanyId { get; set; }

        /// <summary>
        /// Filter DeviceSerialNumber: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }

        /// <summary>
        /// Filter SupplyPointCode: Equal or Like comparison is supported, default is Like. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        public TrnStringArrayFilter SupplyPointCode { get; set; }

        /// <summary>
        /// Filter Kind (<see cref="MdmElectricInterruptionKind"/>): only Equal comparison is supported. See <see cref="TrnEnumArrayFilter{T}"/>.
        /// </summary>
        public TrnEnumArrayFilter<MdmElectricInterruptionKind> Kind { get; set; }

        /// <summary>
        /// Filter StartDate: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>
        public TrnDateTimeFilter StartDate { get; set; }

        /// <summary>
        /// Filter DurationSecs: GreaterOrEqual, LesserOrEqual and Between comparison are supported, default is GreaterOrEqual. See <see cref="TrnIntFilter"/>.
        /// </summary>
        public TrnIntFilter DurationSecs { get; set; }
    }
}
