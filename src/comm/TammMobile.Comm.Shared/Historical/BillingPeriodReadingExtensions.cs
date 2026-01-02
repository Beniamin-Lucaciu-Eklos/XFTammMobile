using SharedDataStore;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Shared.Historical
{
    public static class BillingPeriodReadingExtensions
    {
        public static DeviceMeasuresSearchResult BillingPeriodMeterReadingsToDeviceReadingsSearchResult(this object raw, double scaler, MeterReading[] readings, ITrnLogger logger)
        {
            var searchResult = new DeviceMeasuresSearchResult();

            var captureObject = new EnergyLoadProfileGmeCaptureObject(DeviceMeasureSamplingKind.BillingPeriod, DeviceDataKind.Totalizer);
            captureObject.SetData(new object[] { raw }, scaler, logger);

            foreach (MeterReading reading in readings)
            {
                switch (reading.PhysicalQuantity)
                {
                    case OutType.Tot_EP_pf:
                        captureObject.LocalDateTime = reading.Timestamp;
                        captureObject.ActiveEnergyImport = new DeviceMeasureSample(DeviceMeasureKind.ImportedActiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ImportedActiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.Tot_EQInd_pf:
                        captureObject.ReactiveEnergyQI = new DeviceMeasureSample(DeviceMeasureKind.ImportedReactiveInductiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ImportedReactiveInductiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.Tot_EQexpCap_pf:
                        captureObject.ReactiveEnergyQIV = new DeviceMeasureSample(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ExportedReactiveCapacitiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.Tot_EPexp_pf:
                        captureObject.ActiveEnergyExport = new DeviceMeasureSample(DeviceMeasureKind.ExportedActiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ExportedActiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.Tot_EQCap_pf:
                        captureObject.ReactiveEnergyQII = new DeviceMeasureSample(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ImportedReactiveCapacitiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.Tot_EQexpInd_pf:
                        captureObject.ReactiveEnergyQIII = new DeviceMeasureSample(DeviceMeasureKind.ExportedReactiveInductiveEnergy)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ExportedReactiveInductiveEnergy.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Index,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.PiccoPotAtt_pf:
                        captureObject.MaximumDemandPowerActiveImport = new DeviceMeasureSample(DeviceMeasureKind.ImportedActivePower)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ImportedActivePower.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Max,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;

                    case OutType.PiccoPotAttExp_pf:
                        captureObject.MaximumDemandPowerActiveExport = new DeviceMeasureSample(DeviceMeasureKind.ExportedActivePower)
                        {
                            Value = reading.Value,
                            UnitMeasure = DeviceMeasureKind.ExportedActivePower.AsUnitMeasure(),
                            Representation = DeviceMeasureRepresentation.Max,
                            Tariff = DeviceMeasureTariff.All,
                            Timestamp = reading.Timestamp,
                            Validity = reading.Check.Map(),
                        };
                        break;
                }
            }
            searchResult.Data.Add(captureObject.ToDeviceMeasure());

            return searchResult;
        }
    }
}
