using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;


namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HesPluginCompanySettingsV1 : ITrnDto
    {
        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Primary Hes Plugin settings
        /// </summary>
        [TrnMap(MdmProperty.PrimaryHesPlugin)]
        public HesPluginV1 PrimaryHesPlugin { get; set; }

        /// <summary>
        /// Enabling status of Primary Hes Plugin
        /// </summary>
        [TrnMap(MdmProperty.IsPrimaryHesPluginEnabled)]
        public bool? IsPrimaryHesPluginEnabled { get; set; }

        /// <summary>
        /// Secondary Hes Plugin settings
        /// </summary>
        [TrnMap(MdmProperty.SecondaryHesPlugin)]
        public HesPluginV1 SecondaryHesPlugin { get; set; }

        /// <summary>
        /// Enabling status of Secondary Hes Plugin
        /// </summary>
        [TrnMap(MdmProperty.IsSecondaryHesPluginEnabled)]
        public bool? IsSecondaryHesPluginEnabled { get; set; }
    }
}
