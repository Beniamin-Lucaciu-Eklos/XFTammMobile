using System;

namespace TammMobile.Core.Devices
{
    public abstract class DLMSEnergyLoadProfileCaptureObjectsForJanz : CaptureObject
    {
        protected DLMSEnergyLoadProfileCaptureObjectsForJanz(object[] rawValues, DeviceReadingSamplingKind samplingKind, uint? samplingPeriod)
            : base(rawValues)
        {
            LoadProfileStatusFlags = new LoadProfileStatusFlags();
            SamplingKind = samplingKind;
            //DataKind = dataKind;
            SamplingPeriod = samplingPeriod;
        }

        public uint UnixSeconds { get; protected set; }

        public DateTime UnixTime { get; protected set; }

        public DeviceReadingSample ActiveEnergyImport { get; protected set; }
        public DeviceReadingSample ActiveEnergyImportT1 { get; protected set; }
        public DeviceReadingSample ActiveEnergyImportT2 { get; protected set; }
        public DeviceReadingSample ActiveEnergyImportT3 { get; protected set; }
        public DeviceReadingSample ActiveEnergyImportT4 { get; protected set; }

        public DeviceReadingSample ActiveEnergyExport { get; protected set; }
        public DeviceReadingSample ActiveEnergyExportT1 { get; protected set; }
        public DeviceReadingSample ActiveEnergyExportT2 { get; protected set; }
        public DeviceReadingSample ActiveEnergyExportT3 { get; protected set; }
        public DeviceReadingSample ActiveEnergyExportT4 { get; protected set; }

        public DeviceReadingSample ReactiveEnergyQI { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIT1 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIT2 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIT3 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIT4 { get; protected set; }

        public DeviceReadingSample ReactiveEnergyQII { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIT1 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIT2 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIT3 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIT4 { get; protected set; }

        public DeviceReadingSample ReactiveEnergyQIII { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIIT1 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIIT2 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIIT3 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIIIT4 { get; protected set; }

        public DeviceReadingSample ReactiveEnergyQIV { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIVT1 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIVT2 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIVT3 { get; protected set; }
        public DeviceReadingSample ReactiveEnergyQIVT4 { get; protected set; }


        public DeviceReadingSample MaximumDemandPowerActiveImport { get; protected set; }
        public DeviceReadingSample MaximumDemandPowerActiveExport { get; protected set; }

        public LoadProfileStatusFlags LoadProfileStatusFlags { get; protected set; }

        public DeviceReadingSamplingKind SamplingKind { get; protected set; }

        //public DeviceDataKind DataKind { get; protected set; }

        public uint? SamplingPeriod { get; protected set; }

        public virtual DeviceReading ToDeviceReading()
        {
            DeviceMeasureValidity validity = ActiveEnergyImport != null
                                            || ActiveEnergyImportT1 != null
                                            || ActiveEnergyImportT2 != null
                                            || ActiveEnergyImportT3 != null
                                            || ActiveEnergyImportT4 != null
                                            || ActiveEnergyExport != null
                                            || ActiveEnergyExportT1 != null
                                            || ActiveEnergyExportT2 != null
                                            || ActiveEnergyExportT3 != null
                                            || ActiveEnergyExportT4 != null
                                            || ReactiveEnergyQI != null
                                            || ReactiveEnergyQIT1 != null
                                            || ReactiveEnergyQIT2 != null
                                            || ReactiveEnergyQIT3 != null
                                            || ReactiveEnergyQIT4 != null
                                            || ReactiveEnergyQII != null
                                            || ReactiveEnergyQIIT1 != null
                                            || ReactiveEnergyQIIT2 != null
                                            || ReactiveEnergyQIIT3 != null
                                            || ReactiveEnergyQIIT4 != null
                                            || ReactiveEnergyQIII != null
                                            || ReactiveEnergyQIIIT1 != null
                                            || ReactiveEnergyQIIIT2 != null
                                            || ReactiveEnergyQIIIT3 != null
                                            || ReactiveEnergyQIIIT4 != null
                                            || ReactiveEnergyQIV != null
                                            || ReactiveEnergyQIVT1 != null
                                            || ReactiveEnergyQIVT2 != null
                                            || ReactiveEnergyQIVT3 != null
                                            || ReactiveEnergyQIVT4 != null
                                            || MaximumDemandPowerActiveImport != null
                                            || MaximumDemandPowerActiveExport != null
                                            ? DeviceMeasureValidity.Valid
                                            : DeviceMeasureValidity.Invalid;

            var item = new DeviceReading()
            {
                Timestamp = UnixTime,
                SamplingKind = this.SamplingKind,
                //DataKind = this.DataKind,
                SamplingPeriod = this.SamplingPeriod,
                RawData = RawValues,
            };

            if (ActiveEnergyImport != null)
            {
                ActiveEnergyImport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ActiveEnergyImport);
            }
            if (ActiveEnergyImportT1 != null)
            {
                ActiveEnergyImportT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ActiveEnergyImportT1);
            }
            if (ActiveEnergyImportT2 != null)
            {
                ActiveEnergyImportT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ActiveEnergyImportT2);
            }
            if (ActiveEnergyImportT3 != null)
            {
                ActiveEnergyImportT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ActiveEnergyImportT3);
            }
            if (ActiveEnergyImportT4 != null)
            {
                ActiveEnergyImportT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ActiveEnergyImportT4);
            }
            if (ActiveEnergyExport != null)
            {
                ActiveEnergyExport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ActiveEnergyExport);
            }
            if (ActiveEnergyExportT1 != null)
            {
                ActiveEnergyExportT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ActiveEnergyExportT1);
            }
            if (ActiveEnergyExportT2 != null)
            {
                ActiveEnergyExportT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ActiveEnergyExportT2);
            }
            if (ActiveEnergyExportT3 != null)
            {
                ActiveEnergyExportT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ActiveEnergyExportT3);
            }
            if (ActiveEnergyExportT4 != null)
            {
                ActiveEnergyExportT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ActiveEnergyExportT4);
            }
            if (ReactiveEnergyQI != null)
            {
                ReactiveEnergyQI.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQI);
            }
            if (ReactiveEnergyQIT1 != null)
            {
                ReactiveEnergyQIT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ReactiveEnergyQIT1);
            }
            if (ReactiveEnergyQIT2 != null)
            {
                ReactiveEnergyQIT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ReactiveEnergyQIT2);
            }
            if (ReactiveEnergyQIT3 != null)
            {
                ReactiveEnergyQIT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ReactiveEnergyQIT3);
            }
            if (ReactiveEnergyQIT4 != null)
            {
                ReactiveEnergyQIT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ReactiveEnergyQIT4);
            }
            if (ReactiveEnergyQII != null)
            {
                ReactiveEnergyQII.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQII);
            }
            if (ReactiveEnergyQIIT1 != null)
            {
                ReactiveEnergyQIIT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ReactiveEnergyQIIT1);
            }
            if (ReactiveEnergyQIIT2 != null)
            {
                ReactiveEnergyQIIT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ReactiveEnergyQIIT2);
            }
            if (ReactiveEnergyQIIT3 != null)
            {
                ReactiveEnergyQIIT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ReactiveEnergyQIIT3);
            }
            if (ReactiveEnergyQIIT4 != null)
            {
                ReactiveEnergyQIIT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ReactiveEnergyQIIT4);
            }
            if (ReactiveEnergyQIII != null)
            {
                ReactiveEnergyQIII.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQIII);
            }
            if (ReactiveEnergyQIIIT1 != null)
            {
                ReactiveEnergyQIIIT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ReactiveEnergyQIIIT1);
            }
            if (ReactiveEnergyQIIIT2 != null)
            {
                ReactiveEnergyQIIIT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ReactiveEnergyQIIIT2);
            }
            if (ReactiveEnergyQIIIT3 != null)
            {
                ReactiveEnergyQIIIT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ReactiveEnergyQIIIT3);
            }
            if (ReactiveEnergyQIIIT4 != null)
            {
                ReactiveEnergyQIIIT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ReactiveEnergyQIIIT4);
            }
            if (ReactiveEnergyQIV != null)
            {
                ReactiveEnergyQIV.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(ReactiveEnergyQIV);
            }
            if (ReactiveEnergyQIVT1 != null)
            {
                ReactiveEnergyQIVT1.Tariff = DeviceMeasureTariff.T1;
                item.Data.Add(ReactiveEnergyQIVT1);
            }
            if (ReactiveEnergyQIVT2 != null)
            {
                ReactiveEnergyQIVT2.Tariff = DeviceMeasureTariff.T2;
                item.Data.Add(ReactiveEnergyQIVT2);
            }
            if (ReactiveEnergyQIVT3 != null)
            {
                ReactiveEnergyQIVT3.Tariff = DeviceMeasureTariff.T3;
                item.Data.Add(ReactiveEnergyQIVT3);
            }
            if (ReactiveEnergyQIVT4 != null)
            {
                ReactiveEnergyQIVT4.Tariff = DeviceMeasureTariff.T4;
                item.Data.Add(ReactiveEnergyQIVT4);
            }
            if (MaximumDemandPowerActiveImport != null)
            {
                MaximumDemandPowerActiveImport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(MaximumDemandPowerActiveImport);
            }
            if (MaximumDemandPowerActiveExport != null)
            {
                MaximumDemandPowerActiveExport.Tariff = DeviceMeasureTariff.All;
                item.Data.Add(MaximumDemandPowerActiveExport);
            }

            if (item.Data != null)
                item.Data.ForEach(x => { x.Validity = validity; });

            return item;
        }
    }
}
