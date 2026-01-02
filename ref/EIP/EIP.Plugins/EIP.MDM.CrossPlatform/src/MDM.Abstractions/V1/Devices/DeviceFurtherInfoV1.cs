using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceFurtherInfoV1 : ITrnDto
    {
        /// <summary>
        /// ElectricMeterCategory
        /// </summary>
        [TrnMap(MdmProperty.ElectricMeterCategory)]
        public TrnEnum<MdmMeterCategoryForElectricServiceKind> ElectricMeterCategory { get; set; }

        /// <summary>
        /// SizeClass
        /// </summary>
        [TrnMap(MdmProperty.SizeClass)]
        public TrnEnum<MdmExternalSizeClassKind> SizeClass { get; set; }
    }
}