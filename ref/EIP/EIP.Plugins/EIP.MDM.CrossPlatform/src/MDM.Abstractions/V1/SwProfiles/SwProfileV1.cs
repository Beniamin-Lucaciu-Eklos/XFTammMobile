using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles
{
    /// <summary>
    /// A sw profile
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwProfileV1 : SwProfileReducedV1, ITrnDto
    {
        public SwProfileV1()
        {
        }

        public SwProfileV1(SwProfileReducedV1 dto)
        {
            Id = dto.Id;
            Description = dto.Description;
            Application = dto.Application;
            Kind = dto.Kind;
            Company = dto.Company;
        }

        /// <summary>
        /// List of <see cref="SwFeatureV1"/> of sw profile
        /// </summary>
        [TrnMap(MdmProperty.SwFeatures)]
        public List<SwFeatureV1> SwFeatures { get; set; }

        /// <summary>
        /// List of <see cref="SwMenuItemV1"/> of sw profile
        /// </summary>
        [TrnMap(MdmProperty.SwMenuItems)]
        public List<SwMenuItemV1> SwMenuItems { get; set; }

        /// <summary>
        /// List of enabled <see cref="SwModuleBaseInfoV1"/> for profile company
        /// </summary>
        [TrnMap(MdmProperty.SwModules)]
        public List<SwModuleBaseInfoV1> SwModules { get; set; }

        public static implicit operator TammMobileProfileV1(SwProfileV1 swProfile)
        {
            var activatedMobileFeatures = swProfile.SwFeatures?.Where(x => x.Application == TrnApplicationKind.Mobile);
            var baseInfo = activatedMobileFeatures?.Select(x => (SwFeatureBaseInfoV1)x);

            return new TammMobileProfileV1()
            {
                Id = swProfile.Id,
                Description = swProfile.Description,
                Application = swProfile.Application,
                Kind = swProfile.Kind,
                Company = swProfile.Company,
                SwFeatures = baseInfo?.ToList(),
            };
        }
    }
}