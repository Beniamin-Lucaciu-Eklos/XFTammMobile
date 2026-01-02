using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleActivationInfoV1 : SwModuleActivationInfoReducedV1
    {
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public static SwModuleActivationInfoV1 Build(SwModuleActivationInfoReducedV1 swModuleActivationInfo, CompanyMainInfoV1 company)
        {
            return new SwModuleActivationInfoV1()
            {
                Company = company,
                Id = swModuleActivationInfo.Id,
                IsActive = swModuleActivationInfo.IsActive,
                SwModule = swModuleActivationInfo.SwModule,
            };
        }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(Company), Company);
        }
    }
}