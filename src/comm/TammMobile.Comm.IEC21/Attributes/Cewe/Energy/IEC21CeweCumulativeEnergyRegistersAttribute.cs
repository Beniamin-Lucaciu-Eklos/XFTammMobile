using System;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.Energy
{
    public class IEC21CeweCumulativeEnergyRegistersAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS };

        public IEC21CeweCumulativeEnergyRegistersAttribute(ITMDevice device)
            : base("100800", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweCumulativeEnergyRegistersAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            SetEnergyValues(valuesForReading);

            valuesForReading.ImportedActiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedActiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedApparentEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedApparentEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedReactiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedReactiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ReactiveInductiveEnergyTotalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedActiveEnergyL1Totalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedActiveEnergyL2Totalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ImportedActiveEnergyL3Totalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedActiveEnergyL1Totalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedActiveEnergyL2Totalizer.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.ExportedActiveEnergyL3Totalizer.ApplyDeviceValueConversionIfNeeded();

            DateTime timeStamp = valuesForReading.LocalDateTime.IsValid ? valuesForReading.LocalDateTime.Value : DateTime.Now;
            try
            {
                SetLastSearch(timeStamp, valuesForReading.ImportedActiveEnergyTotalizer, DeviceMeasureKind.ImportedActiveEnergy, valuesForReading.LastEnergyActiveImpSearch);
                SetLastSearch(timeStamp, valuesForReading.ExportedActiveEnergyTotalizer, DeviceMeasureKind.ExportedActiveEnergy, valuesForReading.LastEnergyActiveExpSearch);
                SetLastSearch(timeStamp, valuesForReading.ImportedReactiveInductiveEnergyTotalizer, DeviceMeasureKind.ImportedReactiveInductiveEnergy, valuesForReading.LastEnergyReactiveQISearch);
                SetLastSearch(timeStamp, valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer, DeviceMeasureKind.ImportedReactiveCapacitiveEnergy, valuesForReading.LastEnergyReactiveQIISearch);
                SetLastSearch(timeStamp, valuesForReading.ExportedReactiveInductiveEnergyTotalizer, DeviceMeasureKind.ImportedReactiveCapacitiveEnergy, valuesForReading.LastEnergyReactiveQIIISearch);
                SetLastSearch(timeStamp, valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer, DeviceMeasureKind.ExportedReactiveCapacitiveEnergy, valuesForReading.LastEnergyReactiveQIVSearch);
            }
            catch (Exception)
            {
                //intentionally empty
            }
        }

        private void SetEnergyValues(IDeviceValues values)
        {
            string[] splitValue = Value.Split(',');
            if (splitValue?.Length >= 12)
            {
                double? activeEnergyImport = splitValue?[0].TryParseAsDoubleInvariant();
                values.ImportedActiveEnergyTotalizer.SetValue(activeEnergyImport ?? 0, ValueToException(activeEnergyImport));
                values.ImportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ImportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;

                double? activeEnergyExport = splitValue?[1].TryParseAsDoubleInvariant();
                values.ExportedActiveEnergyTotalizer.SetValue(activeEnergyExport ?? 0, ValueToException(activeEnergyExport));
                values.ExportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ExportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;

                double? reactiveEnergyQI = splitValue?[2].TryParseAsDoubleInvariant();
                values.ImportedReactiveInductiveEnergyTotalizer.SetValue(reactiveEnergyQI ?? 0, ValueToException(reactiveEnergyQI));
                values.ImportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ImportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactiveEnergyQII = splitValue?[3].TryParseAsDoubleInvariant();
                values.ImportedReactiveCapacitiveEnergyTotalizer.SetValue(reactiveEnergyQII ?? 0, ValueToException(reactiveEnergyQII));
                values.ImportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ImportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactuveEnergyQIII = splitValue?[4].TryParseAsDoubleInvariant();
                values.ExportedReactiveInductiveEnergyTotalizer.SetValue(reactuveEnergyQIII ?? 0, ValueToException(reactuveEnergyQIII));
                values.ExportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactuveEnergyQIV = splitValue?[5].TryParseAsDoubleInvariant();
                values.ExportedReactiveCapacitiveEnergyTotalizer.SetValue(reactuveEnergyQIV ?? 0, ValueToException(reactuveEnergyQIV));
                values.ExportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ExportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? apparentEnergyImport = splitValue?[6].TryParseAsDoubleInvariant();
                values.ImportedApparentEnergyTotalizer.SetValue(apparentEnergyImport ?? 0, ValueToException(apparentEnergyImport));
                values.ImportedApparentEnergyTotalizer.Timestamp = DateTime.Now;
                values.ImportedApparentEnergyTotalizer.UnitMeasure = UnitMeasure.VAh;

                double? apparentEnergyExport = splitValue?[7].TryParseAsDoubleInvariant();
                values.ExportedApparentEnergyTotalizer.SetValue(apparentEnergyExport ?? 0, ValueToException(apparentEnergyExport));
                values.ExportedApparentEnergyTotalizer.Timestamp = DateTime.Now;
                values.ExportedApparentEnergyTotalizer.UnitMeasure = UnitMeasure.VAh;

                double? reactiveEnergyImport = splitValue?[8].TryParseAsDoubleInvariant();
                values.ImportedReactiveEnergyTotalizer.SetValue(reactiveEnergyImport ?? 0, ValueToException(reactiveEnergyImport));
                values.ImportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ImportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactiveEnergyExport = splitValue?[9].TryParseAsDoubleInvariant();
                values.ExportedReactiveEnergyTotalizer.SetValue(reactiveEnergyExport ?? 0, ValueToException(reactiveEnergyExport));
                values.ExportedReactiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ExportedReactiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactiveEnergyInd = splitValue?[10].TryParseAsDoubleInvariant();
                values.ReactiveInductiveEnergyTotalizer.SetValue(reactiveEnergyInd ?? 0, ValueToException(reactiveEnergyInd));
                values.ReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

                double? reactiveEnergyCap = splitValue?[11].TryParseAsDoubleInvariant();
                values.ReactiveCapacitiveEnergyTotalizer.SetValue(reactiveEnergyCap ?? 0, ValueToException(reactiveEnergyCap));
                values.ReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
                values.ReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
            }

            if (splitValue.Length == 18)
            {
                double? activeEnergyImportL1 = splitValue?[12].TryParseAsDoubleInvariant();
                values.ImportedActiveEnergyL1Totalizer.SetValue(activeEnergyImportL1 ?? 0, ValueToException(activeEnergyImportL1));
                values.ImportedActiveEnergyL1Totalizer.Timestamp = DateTime.Now;
                values.ImportedActiveEnergyL1Totalizer.UnitMeasure = UnitMeasure.Wh;

                double? activeEnergyImportL2 = splitValue?[13].TryParseAsDoubleInvariant();
                values.ImportedActiveEnergyL2Totalizer.SetValue(activeEnergyImportL2 ?? 0, ValueToException(activeEnergyImportL2));
                values.ImportedActiveEnergyL2Totalizer.Timestamp = DateTime.Now;
                values.ImportedActiveEnergyL2Totalizer.UnitMeasure = UnitMeasure.Wh;

                double? activeEnergyImportL3 = splitValue?[14].TryParseAsDoubleInvariant();
                values.ImportedActiveEnergyL3Totalizer.SetValue(activeEnergyImportL3 ?? 0, ValueToException(activeEnergyImportL3));
                values.ImportedActiveEnergyL3Totalizer.Timestamp = DateTime.Now;
                values.ImportedActiveEnergyL3Totalizer.UnitMeasure = UnitMeasure.Wh;

                double? activeEnergyExportL1 = splitValue?[15].TryParseAsDoubleInvariant();
                values.ExportedActiveEnergyL1Totalizer.SetValue(activeEnergyExportL1 ?? 0, ValueToException(activeEnergyExportL1));
                values.ExportedActiveEnergyL1Totalizer.Timestamp = DateTime.Now;
                values.ExportedActiveEnergyL1Totalizer.UnitMeasure = UnitMeasure.Wh;

                double? activeEnergyExportL2 = splitValue?[16].TryParseAsDoubleInvariant();
                values.ExportedActiveEnergyL2Totalizer.SetValue(activeEnergyExportL2 ?? 0, ValueToException(activeEnergyExportL2));
                values.ExportedActiveEnergyL2Totalizer.Timestamp = DateTime.Now;
                values.ExportedActiveEnergyL2Totalizer.UnitMeasure = UnitMeasure.Wh;

                double? energyActiveExportL3 = splitValue?[17].TryParseAsDoubleInvariant();
                values.ExportedActiveEnergyL3Totalizer.SetValue(energyActiveExportL3 ?? 0, ValueToException(energyActiveExportL3));
                values.ExportedActiveEnergyL3Totalizer.Timestamp = DateTime.Now;
                values.ExportedActiveEnergyL3Totalizer.UnitMeasure = UnitMeasure.Wh;
            }
        }

        private TammDeviceValueException ValueToException(double? value) => value is null ? new TammMissingDeviceValueException() : null;

        private void SetLastSearch(DateTime timestamp, IDeviceValue<double> deviceValue, DeviceMeasureKind type, IDeviceValue<DeviceMeasuresSearchResult> deviceValueSearchResult)
        {
            DeviceMeasuresSearchResult search = new DeviceMeasuresSearchResult();
            DeviceMeasure deviceReading = new DeviceMeasure
            {
                SamplingKind = DeviceMeasureSamplingKind.Instantaneous,
                Timestamp = timestamp,
            };
            deviceReading.Data.Add(new DeviceMeasureSample(type)
            {
                Timestamp = timestamp,
                UnitMeasure = deviceValue.UnitMeasure,
                Value = deviceValue.Value,
                Validity = DeviceMeasureValidity.Valid,
            });
            search.Data.Add(deviceReading);
            deviceValueSearchResult.SetValue(search);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedActiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedApparentEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedReactiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedActiveEnergyL1Totalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedActiveEnergyL2Totalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedActiveEnergyL3Totalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedActiveEnergyL1Totalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedActiveEnergyL2Totalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedActiveEnergyL3Totalizer.Invalidate(exInvalidate);
        }
    }
}
