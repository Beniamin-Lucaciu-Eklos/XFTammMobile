using Org.BouncyCastle.Bcpg.Sig;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderSettingsV1
    {
        public IReadOnlyList<MdmServiceKind> Services { get; private set; }
        public IReadOnlyList<MdmHesPluginKind> HesPlugins { get; private set; }
        public IReadOnlyList<string> Erps { get; private set; }
        public IReadOnlyList<string> MandatoryModuleCodes { get; private set; }
        public IReadOnlyList<WorkOrderFeatureSettingsV1> Features { get; protected set; }

        public WorkOrderSettingsV1(IEnumerable<MdmServiceKind> services, IEnumerable<MdmHesPluginKind> hesPlugins, IEnumerable<string> erps, IEnumerable<WorkOrderFeatureSettingsV1> features, params string[] mandatoryModuleCodes)
        {
            Services = services != null ? services.ToList() : new List<MdmServiceKind>();
            HesPlugins = hesPlugins != null ? hesPlugins.ToList() : new List<MdmHesPluginKind>();
            Erps = erps != null ? erps.ToList() : new List<string>();
            MandatoryModuleCodes = mandatoryModuleCodes != null ? mandatoryModuleCodes.ToList() : new List<string>();
            Features = features != null ? features.ToList() : new List<WorkOrderFeatureSettingsV1>();
        }

        public bool HasApplicableFeatureForRemoteExecutionMode(WorkOrderFeature feature, MdmServiceKind service, MdmHesPluginKind? hesPlugin, string primaryCommandCode)
        {
            var featureSettings = Features != null ? Features.Where(x => x.Feature == feature && x.Service == service && x.IsApplicableForRemoteExecutionMode && (x.ApplicablePrimaryCommandCodes.IsNullOrEmpty() || x.ApplicablePrimaryCommandCodes.Contains(primaryCommandCode))).FirstOrDefault() : null;
            return featureSettings != null && (!hesPlugin.HasValue || featureSettings.HesPlugins.IsNullOrEmpty() || featureSettings.HesPlugins.Contains(hesPlugin.Value));
        }

        public bool HasApplicableFeatureForWorkForceExecutionMode(WorkOrderFeature feature, MdmServiceKind service, MdmHesPluginKind? hesPlugin, string primaryCommandCode)
        {
            var featureSettings = Features != null ? Features.Where(x => x.Feature == feature && x.Service == service && x.IsApplicableForWorkForceExecutionMode && (x.ApplicablePrimaryCommandCodes.IsNullOrEmpty() || x.ApplicablePrimaryCommandCodes.Contains(primaryCommandCode))).FirstOrDefault() : null;
            return featureSettings != null && (!hesPlugin.HasValue || featureSettings.HesPlugins.IsNullOrEmpty() || featureSettings.HesPlugins.Contains(hesPlugin.Value));
        }
    }

    public enum WorkOrderFeature
    {
        MeasurementReprogramming,
    }

    [ExcludeFromCodeCoverage]
    public class WorkOrderFeatureSettingsV1
    {
        public WorkOrderFeature Feature { get; protected set; }
        public bool IsApplicableForRemoteExecutionMode { get; protected set; }
        public bool IsApplicableForWorkForceExecutionMode { get; protected set; }
        public MdmServiceKind Service { get; protected set; }
        public IReadOnlyList<MdmHesPluginKind> HesPlugins { get; private set; }
        public IReadOnlyList<string> ApplicablePrimaryCommandCodes { get; private set; }

        public WorkOrderFeatureSettingsV1(WorkOrderFeature feature, bool isApplicableForRemoteExecutionMode, bool isApplicableForWorkForceExecutionMode, IEnumerable<MdmHesPluginKind> hesPlugins, MdmServiceKind service, params string[] applicablePrimaryCommandCodes)
        {
            Feature = feature;
            IsApplicableForRemoteExecutionMode = isApplicableForRemoteExecutionMode;
            IsApplicableForWorkForceExecutionMode = isApplicableForWorkForceExecutionMode;
            Service = service;
            HesPlugins = hesPlugins != null ? hesPlugins.ToList() : new List<MdmHesPluginKind>();
            ApplicablePrimaryCommandCodes = applicablePrimaryCommandCodes != null ? applicablePrimaryCommandCodes.ToList() : new List<string>();
        }
    }
}