using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileExportRequestV1 : ITrnDto
    {
        /// <summary>
        /// Period, range max 31 days. See <see cref="TrnDateTimeFilter"/>.
        /// </summary>       
        [TrnMap(MdmProperty.Period)]
        public TrnDateTimeFilter Period { get; set; }

        /// <summary>
        /// Load profile, <see cref="MdmLoadProfileMeasureType"/> for managed values . See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        [TrnMap(MdmProperty.MeasureType)]
        public TrnEnumFilter<MdmLoadProfileMeasureType> MeasureType { get; set; }

        /// <summary>
        /// Load profile prevalidation result, <see cref="MdmLoadProfilePrevalidationResult"/> for managed values . See <see cref="TrnEnumFilter{T}"/>.
        /// </summary>
        [TrnMap(MdmProperty.PrevalidationResult)]
        public TrnEnumFilter<MdmLoadProfilePrevalidationResult> PrevalidationResult { get; set; }

        /// <summary>
        /// Device serial number list, max items 100. See <see cref="TrnStringArrayFilter"/>.
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public TrnStringArrayFilter DeviceSerialNumber { get; set; }
    }
}
