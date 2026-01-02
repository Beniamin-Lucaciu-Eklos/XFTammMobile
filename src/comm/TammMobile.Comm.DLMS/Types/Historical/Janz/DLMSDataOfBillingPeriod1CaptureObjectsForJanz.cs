using TammMobile.Comm.Dlms.Helpers;
using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSDataOfBillingPeriod1CaptureObjectsForJanz : DLMSEnergyLoadProfileCaptureObjectsForJanz
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 7 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;


        public DLMSDataOfBillingPeriod1CaptureObjectsForJanz(object[] rawValues)
           : base(rawValues, DeviceReadingSamplingKind.Monthly, null)
        {
        }

        protected override void OnAcquireRawValues()
        {
            CaptureObjectConfiguration configuration = GetCaptureObjectConfiguration(RawValues);

            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).Value.ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            if (configuration == CaptureObjectConfiguration.Config1)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyImport.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT1 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ActiveEnergyImportT1.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT2 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ActiveEnergyImportT2.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT3 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ActiveEnergyImportT3.ApplyDeviceValueConversionIfNeeded();
                MaximumDemandPowerActiveImport = new DeviceReadingSample(DeviceMeasureKind.ActivePowerImport) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasure.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[6]), Representation = DeviceMeasureRepresentation.Max, Tariff = DeviceMeasureTariff.All };
                MaximumDemandPowerActiveImport.ApplyDeviceValueConversionIfNeeded();
            }
            else if (configuration == CaptureObjectConfiguration.Config2)
            {
                ActiveEnergyImportT1 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ActiveEnergyImportT1.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT2 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ActiveEnergyImportT2.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT3 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ActiveEnergyImportT3.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyImportT4 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ActiveEnergyImportT4.ApplyDeviceValueConversionIfNeeded();

                ActiveEnergyExportT1 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ActiveEnergyExportT1.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyExportT2 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ActiveEnergyExportT2.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyExportT3 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[7], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ActiveEnergyExportT3.ApplyDeviceValueConversionIfNeeded();
                ActiveEnergyExportT4 = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[8], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ActiveEnergyExportT4.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIT1 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[9], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ReactiveEnergyQIT1.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIT2 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[10], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ReactiveEnergyQIT2.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIT3 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[11], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ReactiveEnergyQIT3.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIT4 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[12], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ReactiveEnergyQIT4.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIIT1 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[13], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ReactiveEnergyQIIT1.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIT2 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[14], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ReactiveEnergyQIIT2.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIT3 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[15], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ReactiveEnergyQIIT3.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIT4 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[16], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ReactiveEnergyQIIT4.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIIIT1 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[17], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ReactiveEnergyQIIIT1.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIIT2 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[18], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ReactiveEnergyQIIIT2.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIIT3 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[19], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ReactiveEnergyQIIIT3.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIIIT4 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[20], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ReactiveEnergyQIIIT4.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIVT1 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[21], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T1 };
                ReactiveEnergyQIVT1.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIVT2 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[22], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T2 };
                ReactiveEnergyQIVT2.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIVT3 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[23], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T3 };
                ReactiveEnergyQIVT3.ApplyDeviceValueConversionIfNeeded();
                ReactiveEnergyQIVT4 = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[24], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.T4 };
                ReactiveEnergyQIVT4.ApplyDeviceValueConversionIfNeeded();

                MaximumDemandPowerActiveImport = new DeviceReadingSample(DeviceMeasureKind.ActivePowerImport) { Value = (uint)RawValues[25], UnitMeasure = UnitMeasure.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[26]), Representation = DeviceMeasureRepresentation.Max, Tariff = DeviceMeasureTariff.All };
                MaximumDemandPowerActiveImport.ApplyDeviceValueConversionIfNeeded();

                MaximumDemandPowerActiveExport = new DeviceReadingSample(DeviceMeasureKind.ActivePowerExport) { Value = (uint)RawValues[27], UnitMeasure = UnitMeasure.W, Timestamp = DLMSHelper.ConvertRawClockDataToDateTime(RawValues[28]), Representation = DeviceMeasureRepresentation.Max, Tariff = DeviceMeasureTariff.All };
                MaximumDemandPowerActiveExport.ApplyDeviceValueConversionIfNeeded();
            }
        }
    }
}
