using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwModuleActivationInfoReducedV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.SwModule)]
        public SwModuleV1 SwModule { get; set; }

        [TrnMap(MdmProperty.IsActive)]
        public bool? IsActive { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
               .Add(nameof(Id), Id)
               .Add(nameof(SwModule), SwModule)
               .AddIf(() => nameof(IsActive), IsActive);
        }
    }

    public static class SwModuleActivationInfoExtensions
    {
        public static List<SwModuleActivationInfoReducedV1> ToReduced(this List<SwModuleActivationInfoV1> swModuleActivationInfoItems)
        {
            List<SwModuleActivationInfoReducedV1> items = new List<SwModuleActivationInfoReducedV1>();

            foreach (SwModuleActivationInfoReducedV1 swModuleActivationInfo in swModuleActivationInfoItems)
                items.Add(swModuleActivationInfo);

            return items;
        }
    }
}