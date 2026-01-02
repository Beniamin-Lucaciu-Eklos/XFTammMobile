using TammMobile.Comm.Dlms.Helpers;
using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSDataOfBillingPeriod2CaptureObjectsForJanz : DLMSEnergyLoadProfileCaptureObjectsForJanz
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 7 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;

        public DLMSDataOfBillingPeriod2CaptureObjectsForJanz(object[] rawValues)
           : base(rawValues, DeviceReadingSamplingKind.Daily, null)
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
                ActiveEnergyImport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[1], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyImport.ApplyDeviceValueConversionIfNeeded();

                ActiveEnergyExport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyExport.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQI = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQI.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQII = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQII.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIII = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQIII.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIV = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Index, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQIV.ApplyDeviceValueConversionIfNeeded();
            }
        }
    }
}
