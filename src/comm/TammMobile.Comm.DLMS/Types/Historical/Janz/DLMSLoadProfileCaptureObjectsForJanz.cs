using TammMobile.Comm.Dlms.Helpers;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public class DLMSLoadProfileCaptureObjectsForJanz : DLMSEnergyLoadProfileCaptureObjectsForJanz
    {
        private enum CaptureObjectConfiguration
        {
            Config1,
            Config2
        }

        private Func<object[], CaptureObjectConfiguration> GetCaptureObjectConfiguration = (objectArray) => objectArray.Length == 3 ? CaptureObjectConfiguration.Config1 : CaptureObjectConfiguration.Config2;

        public DLMSLoadProfileCaptureObjectsForJanz(object[] rawValues)
           : this(rawValues, DeviceReadingSamplingKind.QuarterHourly, null)
        {
        }

        public DLMSLoadProfileCaptureObjectsForJanz(object[] rawValues, DeviceReadingSamplingKind samplingKind, uint? samplingPeriod)
          : base(rawValues, samplingKind, samplingPeriod)
        {
        }

        protected override void OnAcquireRawValues()
        {
            CaptureObjectConfiguration configuration = GetCaptureObjectConfiguration(RawValues);

            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).Value.ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            LoadProfileStatusFlags = GMEHelper.ParseAMRProfileStatus((byte)RawValues[1]);

            if (configuration == CaptureObjectConfiguration.Config1)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyImport.ApplyDeviceValueConversionIfNeeded();
            }
            else if (configuration == CaptureObjectConfiguration.Config2)
            {
                ActiveEnergyImport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyImport) { Value = (uint)RawValues[2], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyImport.ApplyDeviceValueConversionIfNeeded();

                ActiveEnergyExport = new DeviceReadingSample(DeviceMeasureKind.ActiveEnergyExport) { Value = (uint)RawValues[3], UnitMeasure = UnitMeasure.Wh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ActiveEnergyExport.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQI = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQI) { Value = (uint)RawValues[4], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQI.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQII = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQII) { Value = (uint)RawValues[5], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQII.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIII = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIII) { Value = (uint)RawValues[6], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQIII.ApplyDeviceValueConversionIfNeeded();

                ReactiveEnergyQIV = new DeviceReadingSample(DeviceMeasureKind.ReactiveEnergyQIV) { Value = (uint)RawValues[7], UnitMeasure = UnitMeasure.varh, Representation = DeviceMeasureRepresentation.Delta, Tariff = DeviceMeasureTariff.All };
                ReactiveEnergyQIV.ApplyDeviceValueConversionIfNeeded();
            }
        }

        public override DeviceReading ToDeviceReading()
        {
            DeviceReading reading = base.ToDeviceReading();

            DeviceMeasureValidity validity = LoadProfileStatusFlags.GetFlag(LoadProfileStatusValue.Invalid)
                ? DeviceMeasureValidity.Invalid
                : DeviceMeasureValidity.Valid;

            if (reading.Data != null)
                reading.Data.ForEach(x => { x.Validity = validity; });

            return reading;
        }

    }
}
