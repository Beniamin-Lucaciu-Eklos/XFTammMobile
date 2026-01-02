using System;
using System.Collections.Generic;
using System.Linq;

namespace TammMobile.Core.Devices
{
    public static class ValuesExtensions
    {
        public static IDeviceValue<T> AddDeviceValue<T>(this List<IDeviceValue> values, string propertyName)
        {
            var dv = new TMDeviceValue<T>(null, propertyName, true);
            values.Add(dv);
            return dv;
        }

        public static PairingCommunicationModuleWriting ToPairingCommunicationModuleWriting(this IDeviceValue<PairingCommunicationModuleReading> pairingCommunicationModuleReading)
        {
            return pairingCommunicationModuleReading.Value switch
            {
                PairingCommunicationModuleReading.EnabledButNotComplete => PairingCommunicationModuleWriting.Enable,
                PairingCommunicationModuleReading.ReadyForCommunication => PairingCommunicationModuleWriting.Enable,
                _ => PairingCommunicationModuleWriting.Disable
            };
        }

        public static DeviceMeasureSample ToActiveEnergyImportReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ImportedActiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToActiveEnergyExportReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ExportedActiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToReactiveEnergyQIReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ImportedReactiveInductiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToReactiveEnergyQIIReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToReactiveEnergyQIIIReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ExportedReactiveInductiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToReactiveEnergyQIVReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToEnergySample(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy);
            return sample;
        }

        public static DeviceMeasureSample ToEnergySample(this IDeviceValue<double> values, DeviceMeasureKind kind, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = new DeviceMeasureSample(kind)
            {
                Representation = representation,
                Tariff = DeviceMeasureTariff.All,
                Timestamp = values.Timestamp ?? DateTime.Now,
                UnitMeasure = values.UnitMeasure,
                Validity = validity,
                Value = values.Value,
            };

            return sample;
        }

        public static DeviceMeasure ToActiveEnergyImportReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToActiveEnergyImportReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToActiveEnergyExportReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToActiveEnergyExportReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToReactiveEnergyQIReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToReactiveEnergyQIReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToReactiveEnergyQIIReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToReactiveEnergyQIIReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToReactiveEnergyQIIIReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToReactiveEnergyQIIIReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToReactiveEnergyQIVReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToReactiveEnergyQIVReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasureSample ToVbReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVolumeSample(DeviceMeasureKind.CompensatedVolume);
            return sample;
        }

        public static DeviceMeasureSample ToVeReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVolumeSample(DeviceMeasureKind.CompensatedVolumeInError);
            return sample;
        }

        public static DeviceMeasureSample ToVmReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVolumeSample(DeviceMeasureKind.MeasuredVolume);
            return sample;
        }

        public static DeviceMeasureSample ToVmeReadingSample(this IDeviceValue<double> values, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVolumeSample(DeviceMeasureKind.MeasuredVolumeInError);
            return sample;
        }

        public static DeviceMeasureSample ToVolumeSample(this IDeviceValue<double> values, DeviceMeasureKind kind, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = new DeviceMeasureSample(kind)
            {
                Representation = representation,
                Tariff = DeviceMeasureTariff.All,
                Timestamp = values.Timestamp ?? DateTime.Now,
                UnitMeasure = values.UnitMeasure,
                Validity = validity,
                Value = values.Value,
            };

            return sample;
        }

        public static DeviceMeasure ToVbReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVbReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToVeReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVeReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToVmReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVmReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }

        public static DeviceMeasure ToVmeReadingData(this IDeviceValue<double> values, DeviceMeasureSamplingKind sampling = DeviceMeasureSamplingKind.Instantaneous, DeviceMeasureRepresentation representation = DeviceMeasureRepresentation.Index, DeviceMeasureValidity validity = DeviceMeasureValidity.Valid)
        {
            var sample = values.ToVmeReadingSample(representation, validity);
            var reading = new DeviceMeasure() { DataKind = DeviceDataKind.Totalizer, SamplingKind = sampling, Timestamp = sample.Timestamp ?? DateTime.Now };
            reading.Data.Add(sample);

            return reading;
        }
    }
}
