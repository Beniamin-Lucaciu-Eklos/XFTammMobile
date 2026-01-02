using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    public interface ITammMobileDeviceReadingsV1 : ITrnAcquireService<ITammMobileDeviceReadingsV1>
    {
        double? ActiveEnergy { get; set; }
        double? ActiveEnergyOutput { get; set; }
        double? ActiveEnergyOutputT1 { get; set; }
        double? ActiveEnergyOutputT2 { get; set; }
        double? ActiveEnergyOutputT3 { get; set; }
        double? ActiveEnergyOutputT4 { get; set; }
        double? ActiveEnergyOutputT5 { get; set; }
        double? ActiveEnergyOutputT6 { get; set; }
        double? ActiveEnergyT1 { get; set; }
        double? ActiveEnergyT2 { get; set; }
        double? ActiveEnergyT3 { get; set; }
        double? ActiveEnergyT4 { get; set; }
        double? ActiveEnergyT5 { get; set; }
        double? ActiveEnergyT6 { get; set; }
        double? ActivePeakPower { get; set; }
        double? ActivePeakPowerOutput { get; set; }
        double? ActivePeakPowerOutputT1 { get; set; }
        DateTime? ActivePeakPowerOutputT1Timestamp { get; set; }
        double? ActivePeakPowerOutputT2 { get; set; }
        DateTime? ActivePeakPowerOutputT2Timestamp { get; set; }
        double? ActivePeakPowerOutputT3 { get; set; }
        DateTime? ActivePeakPowerOutputT3Timestamp { get; set; }
        double? ActivePeakPowerOutputT4 { get; set; }
        DateTime? ActivePeakPowerOutputT4Timestamp { get; set; }
        double? ActivePeakPowerOutputT5 { get; set; }
        DateTime? ActivePeakPowerOutputT5Timestamp { get; set; }
        double? ActivePeakPowerOutputT6 { get; set; }
        DateTime? ActivePeakPowerOutputT6Timestamp { get; set; }
        DateTime? ActivePeakPowerOutputTimestamp { get; set; }
        double? ActivePeakPowerT1 { get; set; }
        DateTime? ActivePeakPowerT1Timestamp { get; set; }
        double? ActivePeakPowerT2 { get; set; }
        DateTime? ActivePeakPowerT2Timestamp { get; set; }
        double? ActivePeakPowerT3 { get; set; }
        DateTime? ActivePeakPowerT3Timestamp { get; set; }
        double? ActivePeakPowerT4 { get; set; }
        DateTime? ActivePeakPowerT4Timestamp { get; set; }
        double? ActivePeakPowerT5 { get; set; }
        DateTime? ActivePeakPowerT5Timestamp { get; set; }
        double? ActivePeakPowerT6 { get; set; }
        DateTime? ActivePeakPowerT6Timestamp { get; set; }
        DateTime? ActivePeakPowerTimestamp { get; set; }
        double? ReactiveEnergy { get; set; }
        double? ReactiveEnergyOutput { get; set; }
        double? ReactiveEnergyOutputT1 { get; set; }
        double? ReactiveEnergyOutputT2 { get; set; }
        double? ReactiveEnergyOutputT3 { get; set; }
        double? ReactiveEnergyOutputT4 { get; set; }
        double? ReactiveEnergyOutputT5 { get; set; }
        double? ReactiveEnergyOutputT6 { get; set; }
        double? ReactiveEnergyT1 { get; set; }
        double? ReactiveEnergyT2 { get; set; }
        double? ReactiveEnergyT3 { get; set; }
        double? ReactiveEnergyT4 { get; set; }
        double? ReactiveEnergyT5 { get; set; }
        double? ReactiveEnergyT6 { get; set; }
        double? ReactiveCapacitiveEnergy { get; set; }
        double? ReactiveCapacitiveEnergyOutput { get; set; }
        double? ReactiveCapacitiveEnergyOutputT1 { get; set; }
        double? ReactiveCapacitiveEnergyOutputT2 { get; set; }
        double? ReactiveCapacitiveEnergyOutputT3 { get; set; }
        double? ReactiveCapacitiveEnergyOutputT4 { get; set; }
        double? ReactiveCapacitiveEnergyOutputT5 { get; set; }
        double? ReactiveCapacitiveEnergyOutputT6 { get; set; }
        double? ReactiveCapacitiveEnergyT1 { get; set; }
        double? ReactiveCapacitiveEnergyT2 { get; set; }
        double? ReactiveCapacitiveEnergyT3 { get; set; }
        double? ReactiveCapacitiveEnergyT4 { get; set; }
        double? ReactiveCapacitiveEnergyT5 { get; set; }
        double? ReactiveCapacitiveEnergyT6 { get; set; }
        double? MeasuredVolume { get; set; }
        double? CompensatedVolume { get; set; }
        double? MeasuredInErrorVolume { get; set; }
        double? CompensatedInErrorVolume { get; set; }
        DateTime? Timestamp { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public abstract class TammMobileDeviceReadingsV1 : ITammMobileDeviceReadingsV1
    {
        public DateTime? Timestamp { get; set; }

        public double? ActiveEnergyT1 { get; set; }
        public double? ReactiveEnergyT1 { get; set; }
        public double? ReactiveCapacitiveEnergyT1 { get; set; }
        public double? ActivePeakPowerT1 { get; set; }
        public DateTime? ActivePeakPowerT1Timestamp { get; set; }

        public double? ActiveEnergyT2 { get; set; }
        public double? ReactiveEnergyT2 { get; set; }
        public double? ReactiveCapacitiveEnergyT2 { get; set; }
        public double? ActivePeakPowerT2 { get; set; }
        public DateTime? ActivePeakPowerT2Timestamp { get; set; }

        public double? ActiveEnergyT3 { get; set; }
        public double? ReactiveEnergyT3 { get; set; }
        public double? ReactiveCapacitiveEnergyT3 { get; set; }
        public double? ActivePeakPowerT3 { get; set; }
        public DateTime? ActivePeakPowerT3Timestamp { get; set; }

        public double? ActiveEnergyT4 { get; set; }
        public double? ReactiveEnergyT4 { get; set; }
        public double? ReactiveCapacitiveEnergyT4 { get; set; }
        public double? ActivePeakPowerT4 { get; set; }
        public DateTime? ActivePeakPowerT4Timestamp { get; set; }

        public double? ActiveEnergyT5 { get; set; }
        public double? ReactiveEnergyT5 { get; set; }
        public double? ReactiveCapacitiveEnergyT5 { get; set; }
        public double? ActivePeakPowerT5 { get; set; }
        public DateTime? ActivePeakPowerT5Timestamp { get; set; }

        public double? ActiveEnergyT6 { get; set; }
        public double? ReactiveEnergyT6 { get; set; }
        public double? ReactiveCapacitiveEnergyT6 { get; set; }
        public double? ActivePeakPowerT6 { get; set; }
        public DateTime? ActivePeakPowerT6Timestamp { get; set; }

        public double? ActiveEnergyOutputT1 { get; set; }
        public double? ReactiveEnergyOutputT1 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT1 { get; set; }
        public double? ActivePeakPowerOutputT1 { get; set; }
        public DateTime? ActivePeakPowerOutputT1Timestamp { get; set; }

        public double? ActiveEnergyOutputT2 { get; set; }
        public double? ReactiveEnergyOutputT2 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT2 { get; set; }
        public double? ActivePeakPowerOutputT2 { get; set; }
        public DateTime? ActivePeakPowerOutputT2Timestamp { get; set; }

        public double? ActiveEnergyOutputT3 { get; set; }
        public double? ReactiveEnergyOutputT3 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT3 { get; set; }
        public double? ActivePeakPowerOutputT3 { get; set; }
        public DateTime? ActivePeakPowerOutputT3Timestamp { get; set; }

        public double? ActiveEnergyOutputT4 { get; set; }
        public double? ReactiveEnergyOutputT4 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT4 { get; set; }
        public double? ActivePeakPowerOutputT4 { get; set; }
        public DateTime? ActivePeakPowerOutputT4Timestamp { get; set; }

        public double? ActiveEnergyOutputT5 { get; set; }
        public double? ReactiveEnergyOutputT5 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT5 { get; set; }
        public double? ActivePeakPowerOutputT5 { get; set; }
        public DateTime? ActivePeakPowerOutputT5Timestamp { get; set; }

        public double? ActiveEnergyOutputT6 { get; set; }
        public double? ReactiveEnergyOutputT6 { get; set; }
        public double? ReactiveCapacitiveEnergyOutputT6 { get; set; }
        public double? ActivePeakPowerOutputT6 { get; set; }
        public DateTime? ActivePeakPowerOutputT6Timestamp { get; set; }

        public double? ActiveEnergy { get; set; }
        public double? ReactiveEnergy { get; set; }
        public double? ReactiveCapacitiveEnergy { get; set; }
        public double? ActivePeakPower { get; set; }
        public DateTime? ActivePeakPowerTimestamp { get; set; }
        public double? ActiveEnergyOutput { get; set; }
        public double? ReactiveEnergyOutput { get; set; }
        public double? ReactiveCapacitiveEnergyOutput { get; set; }
        public double? ActivePeakPowerOutput { get; set; }
        public DateTime? ActivePeakPowerOutputTimestamp { get; set; }

        public double? MeasuredVolume { get; set; }
        public double? CompensatedVolume { get; set; }
        public double? MeasuredInErrorVolume { get; set; }
        public double? CompensatedInErrorVolume { get; set; }

        public virtual ITammMobileDeviceReadingsV1 Acquire(ITammMobileDeviceReadingsV1 other)
        {
            if (other is not null && other != this)
            {
                Timestamp = other.Timestamp;

                ActiveEnergyT1 = other.ActiveEnergyT1;
                ReactiveEnergyT1 = other.ReactiveEnergyT1;
                ReactiveCapacitiveEnergyT1 = other.ReactiveCapacitiveEnergyT1;
                ActivePeakPowerT1 = other.ActivePeakPowerT1;
                ActivePeakPowerT1Timestamp = other.ActivePeakPowerT1Timestamp;

                ActiveEnergyT2 = other.ActiveEnergyT2;
                ReactiveEnergyT2 = other.ReactiveEnergyT2;
                ReactiveCapacitiveEnergyT2 = other.ReactiveCapacitiveEnergyT2;
                ActivePeakPowerT2 = other.ActivePeakPowerT2;
                ActivePeakPowerT2Timestamp = other.ActivePeakPowerT2Timestamp;

                ActiveEnergyT3 = other.ActiveEnergyT3;
                ReactiveEnergyT3 = other.ReactiveEnergyT3;
                ReactiveCapacitiveEnergyT3 = other.ReactiveCapacitiveEnergyT3;
                ActivePeakPowerT3 = other.ActivePeakPowerT3;
                ActivePeakPowerT3Timestamp = other.ActivePeakPowerT3Timestamp;

                ActiveEnergyT4 = other.ActiveEnergyT4;
                ReactiveEnergyT4 = other.ReactiveEnergyT4;
                ReactiveCapacitiveEnergyT4 = other.ReactiveCapacitiveEnergyT4;
                ActivePeakPowerT4 = other.ActivePeakPowerT4;
                ActivePeakPowerT4Timestamp = other.ActivePeakPowerT4Timestamp;

                ActiveEnergyT5 = other.ActiveEnergyT5;
                ReactiveEnergyT5 = other.ReactiveEnergyT5;
                ReactiveCapacitiveEnergyT5 = other.ReactiveCapacitiveEnergyT5;
                ActivePeakPowerT5 = other.ActivePeakPowerT5;
                ActivePeakPowerT5Timestamp = other.ActivePeakPowerT5Timestamp;

                ActiveEnergyT6 = other.ActiveEnergyT6;
                ReactiveEnergyT6 = other.ReactiveEnergyT6;
                ReactiveCapacitiveEnergyT6 = other.ReactiveCapacitiveEnergyT6;
                ActivePeakPowerT6 = other.ActivePeakPowerT6;
                ActivePeakPowerT6Timestamp = other.ActivePeakPowerT6Timestamp;

                ActiveEnergyOutputT1 = other.ActiveEnergyOutputT1;
                ReactiveEnergyOutputT1 = other.ReactiveEnergyOutputT1;
                ReactiveCapacitiveEnergyOutputT1 = other.ReactiveCapacitiveEnergyOutputT1;
                ActivePeakPowerOutputT1 = other.ActivePeakPowerOutputT1;
                ActivePeakPowerOutputT1Timestamp = other.ActivePeakPowerOutputT1Timestamp;

                ActiveEnergyOutputT2 = other.ActiveEnergyOutputT2;
                ReactiveEnergyOutputT2 = other.ReactiveEnergyOutputT2;
                ReactiveCapacitiveEnergyOutputT2 = other.ReactiveCapacitiveEnergyOutputT2;
                ActivePeakPowerOutputT2 = other.ActivePeakPowerOutputT2;
                ActivePeakPowerOutputT2Timestamp = other.ActivePeakPowerOutputT2Timestamp;

                ActiveEnergyOutputT3 = other.ActiveEnergyOutputT3;
                ReactiveEnergyOutputT3 = other.ReactiveEnergyOutputT3;
                ReactiveCapacitiveEnergyOutputT3 = other.ReactiveCapacitiveEnergyOutputT3;
                ActivePeakPowerOutputT3 = other.ActivePeakPowerOutputT3;
                ActivePeakPowerOutputT3Timestamp = other.ActivePeakPowerOutputT3Timestamp;

                ActiveEnergyOutputT4 = other.ActiveEnergyOutputT4;
                ReactiveEnergyOutputT4 = other.ReactiveEnergyOutputT4;
                ReactiveCapacitiveEnergyOutputT4 = other.ReactiveCapacitiveEnergyOutputT4;
                ActivePeakPowerOutputT4 = other.ActivePeakPowerOutputT4;
                ActivePeakPowerOutputT4Timestamp = other.ActivePeakPowerOutputT4Timestamp;

                ActiveEnergyOutputT5 = other.ActiveEnergyOutputT5;
                ReactiveEnergyOutputT5 = other.ReactiveEnergyOutputT5;
                ReactiveCapacitiveEnergyOutputT5 = other.ReactiveCapacitiveEnergyOutputT5;
                ActivePeakPowerOutputT5 = other.ActivePeakPowerOutputT5;
                ActivePeakPowerOutputT5Timestamp = other.ActivePeakPowerOutputT5Timestamp;

                ActiveEnergyOutputT6 = other.ActiveEnergyOutputT6;
                ReactiveEnergyOutputT6 = other.ReactiveEnergyOutputT6;
                ReactiveCapacitiveEnergyOutputT6 = other.ReactiveCapacitiveEnergyOutputT6;
                ActivePeakPowerOutputT6 = other.ActivePeakPowerOutputT6;
                ActivePeakPowerOutputT6Timestamp = other.ActivePeakPowerOutputT6Timestamp;

                ActiveEnergy = other.ActiveEnergy;
                ReactiveEnergy = other.ReactiveEnergy;
                ReactiveCapacitiveEnergy = other.ReactiveCapacitiveEnergy;
                ActivePeakPower = other.ActivePeakPower;
                ActivePeakPowerTimestamp = other.ActivePeakPowerTimestamp;
                ActiveEnergyOutput = other.ActiveEnergyOutput;
                ReactiveEnergyOutput = other.ReactiveEnergyOutput;
                ReactiveCapacitiveEnergyOutput = other.ReactiveCapacitiveEnergyOutput;
                ActivePeakPowerOutput = other.ActivePeakPowerOutput;
                ActivePeakPowerOutputTimestamp = other.ActivePeakPowerOutputTimestamp;
                MeasuredVolume = other.MeasuredVolume;
                CompensatedVolume = other.CompensatedVolume;
                MeasuredInErrorVolume = other.MeasuredInErrorVolume;
                CompensatedInErrorVolume = other.CompensatedInErrorVolume;
            }

            return this;
        }
    }
}