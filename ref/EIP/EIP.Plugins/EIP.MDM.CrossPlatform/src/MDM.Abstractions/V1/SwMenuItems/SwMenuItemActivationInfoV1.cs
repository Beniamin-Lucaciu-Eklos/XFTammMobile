using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMenuItemActivationInfoV1 : SwMenuItemV1, ITrnDto
    {
        public SwMenuItemActivationInfoV1()
        {
        }

        public SwMenuItemActivationInfoV1(SwMenuItemV1 swMenuItem)
        {
            Id = swMenuItem.Id;
            Description = swMenuItem.Description;
            ParentId = swMenuItem.ParentId;
            Url = swMenuItem.Url;
            Index = swMenuItem.Index;
            SmartMeteringApplicableServices = swMenuItem.SmartMeteringApplicableServices;
            SmartGridApplicableServices = swMenuItem.SmartGridApplicableServices;
            SmartThingsApplicableServices = swMenuItem.SmartThingsApplicableServices;
            SmartLightingApplicableServices = swMenuItem.SmartLightingApplicableServices;
            SmartNetworkApplicableServices = swMenuItem.SmartNetworkApplicableServices;
        }

        [TrnMap(MdmProperty.ActivationStatus)]
        public TrnEnum<MdmSwFeatureActivationStatus> ActivationStatus { get; set; }
    }
}