using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public enum CommandFeature
    {
        TariffConfigurationStoring,
        OutboundCallingSlotsConfigurationStoring,
    }

    [ExcludeFromCodeCoverage]
    public class CommandFeatureSettingsV1
    {
        public CommandFeature Feature { get; protected set; }
        public bool IsApplicableForRemoteExecutionMode { get; protected set; }
        public bool IsApplicableForWorkForceExecutionMode { get; protected set; }
        public IReadOnlyList<MdmServiceKind> Service { get; protected set; }
        public IReadOnlyList<MdmHesPluginKind> HesPlugins { get; private set; }

        public CommandFeatureSettingsV1(CommandFeature feature, bool isApplicableForRemoteExecutionMode, bool isApplicableForWorkForceExecutionMode, IEnumerable<MdmHesPluginKind> hesPlugins, params MdmServiceKind[] services)
        {
            Feature = feature;
            IsApplicableForRemoteExecutionMode = isApplicableForRemoteExecutionMode;
            IsApplicableForWorkForceExecutionMode = isApplicableForWorkForceExecutionMode;
            Service = services != null ? services.ToList() : new List<MdmServiceKind>();
            HesPlugins = hesPlugins != null ? hesPlugins.ToList() : new List<MdmHesPluginKind>();
        }
    }

    [ExcludeFromCodeCoverage]
    public class CommandSettingsV1
    {
        public MdmCommandCategory Category { get; protected set; }
        public MdmCommandTargetKind TargetKind { get; protected set; }
        public bool IsValidationNeeded { get { return IsTargetIdMandatory || IsSupplyPointIdMandatory; } }
        public bool IsContentMandatory { get; protected set; }
        public bool IsTargetExternalIdMandatory { get; protected set; }
        public bool IsTargetIdMandatory { get; protected set; }
        public bool IsSupplyPointCodeMandatory { get; protected set; }
        public bool IsSupplyPointIdMandatory { get; protected set; }
        public bool IsSecondLevelValidationNeeded { get; protected set; }
        public IReadOnlyList<string> MandatoryModuleCodes { get; protected set; }
        public IReadOnlyList<MdmServiceKind> Services { get; private set; }
        public IReadOnlyList<MdmHesPluginKind> HesPlugins { get; private set; }
        public IReadOnlyList<string> Erps { get; private set; }
        public IReadOnlyList<CommandFeatureSettingsV1> Features { get; protected set; }

        public CommandSettingsV1(MdmCommandCategory category, MdmCommandTargetKind targetKind, bool isTargetExternalIdMandatory, bool isTargetIdMandatory, bool isSupplyPointCodeMandatory, bool isSupplyPointIdMandatory, bool isContentMandatory, IEnumerable<MdmServiceKind> services, IEnumerable<MdmHesPluginKind> hesPlugins, IEnumerable<string> erps, IEnumerable<CommandFeatureSettingsV1> features, bool isSecondLevelValidationNeeded, params string[] mandatoryModuleCodes)
        {
            Category = category;
            TargetKind = targetKind;
            IsTargetExternalIdMandatory = isTargetExternalIdMandatory;
            IsTargetIdMandatory = isTargetIdMandatory;
            IsSupplyPointCodeMandatory = isSupplyPointCodeMandatory;
            IsSupplyPointIdMandatory = isSupplyPointIdMandatory;
            IsContentMandatory = isContentMandatory;
            Services = services != null ? services.ToList() : new List<MdmServiceKind>();
            HesPlugins = hesPlugins != null ? hesPlugins.ToList() : new List<MdmHesPluginKind>();
            Erps = erps != null ? erps.ToList() : new List<string>();
            Features = features != null ? features.ToList() : new List<CommandFeatureSettingsV1>();
            MandatoryModuleCodes = mandatoryModuleCodes != null ? mandatoryModuleCodes.ToList() : new List<string>();
            IsSecondLevelValidationNeeded = isSecondLevelValidationNeeded;
        }

        public bool HasApplicableFeatureForRemoteExecutionMode(CommandFeature feature, MdmServiceKind service, MdmHesPluginKind? hesPlugin)
        {
            var featureSettings = Features != null ? Features.Where(x => x.Feature == feature && x.Service.Contains(service) && x.IsApplicableForRemoteExecutionMode).FirstOrDefault() : null;
            return featureSettings != null && (!hesPlugin.HasValue || featureSettings.HesPlugins.IsNullOrEmpty() || featureSettings.HesPlugins.Contains(hesPlugin.Value));
        }

        public bool HasApplicableFeatureForWorkForceExecutionMode(CommandFeature feature, MdmServiceKind service, MdmHesPluginKind? hesPlugin)
        {
            var featureSettings = Features != null ? Features.Where(x => x.Feature == feature && x.Service.Contains(service) && x.IsApplicableForWorkForceExecutionMode).FirstOrDefault() : null;
            return featureSettings != null && (!hesPlugin.HasValue || featureSettings.HesPlugins.IsNullOrEmpty() || featureSettings.HesPlugins.Contains(hesPlugin.Value));
        }

        public bool IsEnabledForService(MdmServiceKind service)
        {
            bool isEnabled = Services.Contains(service) || Services.Contains(MdmServiceKind.All);
            return isEnabled;
        }
    }

    [ExcludeFromCodeCoverage]
    public class MdmCommandV1
    {
        public string Code { get; protected set; }
        public CommandSettingsV1 Settings { get; protected set; }

        public MdmCommandV1(string code, CommandSettingsV1 settings)
        {
            Code = code;
            Settings = settings;
        }
    }
}
