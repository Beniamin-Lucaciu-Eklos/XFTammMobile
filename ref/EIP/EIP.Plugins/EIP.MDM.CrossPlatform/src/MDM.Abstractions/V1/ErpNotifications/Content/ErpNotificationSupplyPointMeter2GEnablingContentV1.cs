using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content
{
    [ExcludeFromCodeCoverage]
    public class ErpNotificationSupplyPointMeter2GEnablingContentV1 : ITrnDto
    {
        public string SupplyPointCode { get; set; }
        public string DeviceSerialNumber { get; set; }
        public DateTime? EnablingDate { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate1 { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate2 { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate3 { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate4 { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate5 { get; set; }
        public double? ImportedActiveEnergyTotalizerValueRate6 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate1 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate2 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate3 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate4 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate5 { get; set; }
        public double? ExportedActiveEnergyTotalizerValueRate6 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate1 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate2 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate3 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate4 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate5 { get; set; }
        public double? ImportedReactiveInductiveEnergyTotalizerValueRate6 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate1 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate2 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate3 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate4 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate5 { get; set; }
        public double? ExportedReactiveInductiveEnergyTotalizerValueRate6 { get; set; }
        public double? ImportedActivePowerPeakValueRate1 { get; set; }
        public double? ImportedActivePowerPeakValueRate2 { get; set; }
        public double? ImportedActivePowerPeakValueRate3 { get; set; }
        public double? ImportedActivePowerPeakValueRate4 { get; set; }
        public double? ImportedActivePowerPeakValueRate5 { get; set; }
        public double? ImportedActivePowerPeakValueRate6 { get; set; }
        public double? ExportedActivePowerPeakValueRate1 { get; set; }
        public double? ExportedActivePowerPeakValueRate2 { get; set; }
        public double? ExportedActivePowerPeakValueRate3 { get; set; }
        public double? ExportedActivePowerPeakValueRate4 { get; set; }
        public double? ExportedActivePowerPeakValueRate5 { get; set; }
        public double? ExportedActivePowerPeakValueRate6 { get; set; }
    }
}