using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Shared.Historical
{
    public class EnergyLoadProfileGmeCaptureObject : CaptureObject
    {
        public EnergyLoadProfileGmeCaptureObject(DeviceMeasureSamplingKind samplingKind, DeviceDataKind dataKind)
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

        public DeviceMeasureSamplingKind SamplingKind { get; protected set; }

        public DeviceDataKind DataKind { get; protected set; }

        protected override bool OnAcquireRawValues()
        {
            return true;
        }

        public virtual DeviceMeasure ToDeviceMeasure()
        {
            var item = new DeviceMeasure()
            {
                Timestamp = LocalDateTime,
                SamplingKind = SamplingKind,
                RawData = RawValues,
                DataKind = DataKind,
            };

            if (ActiveEnergyImport is not null)
            {
                item.Data.Add(ActiveEnergyImport);
            }

            if (ActiveEnergyExport is not null)
            {
                item.Data.Add(ActiveEnergyExport);
            }

            if (ReactiveEnergyQI is not null)
            {
                item.Data.Add(ReactiveEnergyQI);
            }

            if (ReactiveEnergyQII is not null)
            {
                item.Data.Add(ReactiveEnergyQII);
            }

            if (ReactiveEnergyQIII is not null)
            {
                item.Data.Add(ReactiveEnergyQIII);
            }

            if (ReactiveEnergyQIV is not null)
            {
                item.Data.Add(ReactiveEnergyQIV);
            }

            if (MaximumDemandPowerActiveImport is not null)
            {
                item.Data.Add(MaximumDemandPowerActiveImport);
            }

            if (MaximumDemandPowerActiveExport is not null)
            {
                item.Data.Add(MaximumDemandPowerActiveExport);
            }

            return item;
        }
    }
}
