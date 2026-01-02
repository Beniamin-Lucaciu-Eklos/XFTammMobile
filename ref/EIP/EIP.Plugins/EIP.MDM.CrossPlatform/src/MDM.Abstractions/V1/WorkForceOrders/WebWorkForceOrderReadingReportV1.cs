using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    [ExcludeFromCodeCoverage]
    public class WebWorkForceOrderReadingReportV1 : ITrnDto
    {
        // ActiveEnergy
        [TrnMap(MdmProperty.ActiveEnergy)]
        public double? ActiveEnergy { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyTimestamp)]
        public DateTime? ActiveEnergyTimestamp { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT1)]
        public double? ActiveEnergyT1 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT2)]
        public double? ActiveEnergyT2 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT3)]
        public double? ActiveEnergyT3 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT4)]
        public double? ActiveEnergyT4 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT5)]
        public double? ActiveEnergyT5 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyT6)]
        public double? ActiveEnergyT6 { get; set; }

        // ActiveEnergyOutput
        [TrnMap(MdmProperty.ActiveEnergyOutput)]
        public double? ActiveEnergyOutput { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputTimestamp)]
        public DateTime? ActiveEnergyOutputTimestamp { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT1)]
        public double? ActiveEnergyOutputT1 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT2)]
        public double? ActiveEnergyOutputT2 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT3)]
        public double? ActiveEnergyOutputT3 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT4)]
        public double? ActiveEnergyOutputT4 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT5)]
        public double? ActiveEnergyOutputT5 { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyOutputT6)]
        public double? ActiveEnergyOutputT6 { get; set; }

        // ReactiveEnergy
        [TrnMap(MdmProperty.ReactiveEnergy)]
        public double? ReactiveEnergy { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyTimestamp)]
        public DateTime? ReactiveEnergyTimestamp { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT1)]
        public double? ReactiveEnergyT1 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT2)]
        public double? ReactiveEnergyT2 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT3)]
        public double? ReactiveEnergyT3 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT4)]
        public double? ReactiveEnergyT4 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT5)]
        public double? ReactiveEnergyT5 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyT6)]
        public double? ReactiveEnergyT6 { get; set; }

        // ReactiveEnergyOutput
        [TrnMap(MdmProperty.ReactiveEnergyOutput)]
        public double? ReactiveEnergyOutput { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputTimestamp)]
        public DateTime? ReactiveEnergyOutputTimestamp { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT1)]
        public double? ReactiveEnergyOutputT1 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT2)]
        public double? ReactiveEnergyOutputT2 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT3)]
        public double? ReactiveEnergyOutputT3 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT4)]
        public double? ReactiveEnergyOutputT4 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT5)]
        public double? ReactiveEnergyOutputT5 { get; set; }

        [TrnMap(MdmProperty.ReactiveEnergyOutputT6)]
        public double? ReactiveEnergyOutputT6 { get; set; }

        // ActivePeakPower
        [TrnMap(MdmProperty.ActivePeakPower)]
        public double? ActivePeakPower { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerTimestamp)]
        public DateTime? ActivePeakPowerTimestamp { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT1)]
        public double? ActivePeakPowerT1 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT2)]
        public double? ActivePeakPowerT2 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT3)]
        public double? ActivePeakPowerT3 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT4)]
        public double? ActivePeakPowerT4 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT5)]
        public double? ActivePeakPowerT5 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerT6)]
        public double? ActivePeakPowerT6 { get; set; }

        // ActivePeakPowerOutput
        [TrnMap(MdmProperty.ActivePeakPowerOutput)]
        public double? ActivePeakPowerOutput { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputTimestamp)]
        public DateTime? ActivePeakPowerOutputTimestamp { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT1)]
        public double? ActivePeakPowerOutputT1 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT2)]
        public double? ActivePeakPowerOutputT2 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT3)]
        public double? ActivePeakPowerOutputT3 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT4)]
        public double? ActivePeakPowerOutputT4 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT5)]
        public double? ActivePeakPowerOutputT5 { get; set; }

        [TrnMap(MdmProperty.ActivePeakPowerOutputT6)]
        public double? ActivePeakPowerOutputT6 { get; set; }
    }
}
