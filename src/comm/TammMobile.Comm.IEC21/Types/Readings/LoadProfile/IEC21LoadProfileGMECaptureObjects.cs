using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Types.Readings.LoadProfile
{
    public class IEC21LoadProfileGMECaptureObjects : CaptureObject
    {
        public IEC21LoadProfileGMECaptureObjects(DeviceMeasureSamplingKind samplingKind, DeviceDataKind dataKind)
        {
            LoadProfileStatusFlags = new LoadProfileStatusFlags();
            SamplingKind = samplingKind;
            DataKind = dataKind;
        }

        public DeviceMeasureSample ActiveEnergyImport { get; set; }
        public DeviceMeasureSample ActiveEnergyExport { get; set; }

        public DeviceMeasureSample ReactiveEnergyQI { get; set; }
        public DeviceMeasureSample ReactiveEnergyQII { get; set; }
        public DeviceMeasureSample ReactiveEnergyQIII { get; set; }
        public DeviceMeasureSample ReactiveEnergyQIV { get; set; }

        public DeviceMeasureSample MaximumDemandPowerActiveImport { get; set; }
        public DeviceMeasureSample MaximumDemandPowerActiveExport { get; set; }

        public LoadProfileStatusFlags LoadProfileStatusFlags { get; set; }

        public DeviceMeasureSamplingKind SamplingKind { get; set; }

        public DeviceDataKind DataKind { get; set; }

        protected override bool OnAcquireRawValues()
        {
            return true;
        }

        public virtual DeviceMeasure ToDeviceMeasure()
        {
            DeviceMeasureValidity validity = ActiveEnergyImport is not null
                                            || ActiveEnergyExport is not null
                                            || ReactiveEnergyQI is not null
                                            || ReactiveEnergyQII is not null
                                            || ReactiveEnergyQIII is not null
                                            || ReactiveEnergyQIV is not null
                                            || MaximumDemandPowerActiveImport is not null
                                            || MaximumDemandPowerActiveExport is not null
                                            ? DeviceMeasureValidity.Valid
                                            : DeviceMeasureValidity.Invalid;

            var item = new DeviceMeasure()
            {
                Timestamp = LocalDateTime,
                SamplingKind = SamplingKind,
                DataKind = DataKind,
                RawData = RawValues,
            };

            if (ActiveEnergyImport is not null)
            {
                ActiveEnergyImport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ActiveEnergyImport);
            }
            if (ActiveEnergyExport is not null)
            {
                ActiveEnergyExport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ActiveEnergyExport);
            }
            if (ReactiveEnergyQI is not null)
            {
                ReactiveEnergyQI.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQI);
            }
            if (ReactiveEnergyQII is not null)
            {
                ReactiveEnergyQII.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQII);
            }
            if (ReactiveEnergyQIII is not null)
            {
                ReactiveEnergyQIII.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQIII);
            }
            if (ReactiveEnergyQIV is not null)
            {
                ReactiveEnergyQIV.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQIV);
            }
            if (MaximumDemandPowerActiveImport is not null)
            {
                MaximumDemandPowerActiveImport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(MaximumDemandPowerActiveImport);
            }
            if (MaximumDemandPowerActiveExport is not null)
            {
                MaximumDemandPowerActiveExport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(MaximumDemandPowerActiveExport);
            }

            if (item.Data is not null)
                item.Data.ForEach(x => { x.Validity = validity; });

            return item;
        }
    }
}
