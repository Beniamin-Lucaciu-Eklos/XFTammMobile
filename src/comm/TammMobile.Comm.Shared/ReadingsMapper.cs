using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Shared
{
    public static class ReadingsMapper
    {
        public static List<DeviceMeasure> DailyMeterReadingsToDeviceMeasures(this List<MeterReading> readings)
        {
            var DeviceMeasures = new List<DeviceMeasure>();

            Func<MeterReading, DeviceMeasureKind, UnitMeasure, DeviceMeasure> buildItem = (meterReading, kind, unitMeasure) =>
            {
                var item = new DeviceMeasure()
                {
                    Timestamp = meterReading.Timestamp,
                    SamplingKind = DeviceMeasureSamplingKind.Daily,
                    DataKind = DeviceDataKind.Totalizer,
                };

                if (meterReading.Check == ValidityCheck.Null)
                {
                    meterReading.Value = null;
                }

                var sample = new DeviceMeasureSample(kind)
                {
                    Value = meterReading.Value,
                    UnitMeasure = unitMeasure,
                    Timestamp = meterReading.Timestamp,
                    Representation = DeviceMeasureRepresentation.Index,
                };

                item.Data.Add(sample);

                return item;
            };

            foreach (MeterReading meterReading in readings)
            {
                switch (meterReading.PhysicalQuantity)
                {
                    case OutType.Tot_Vb_g:
                    case OutType.Tot_Vb://consideriamo anche gli istantanei, il sac confronta la campionatura con l'ora gas se diversa lo declassa da totalizzatore a istantaneo
                        {
                            var item = buildItem(meterReading, DeviceMeasureKind.CompensatedVolume, UnitMeasure.SMc);
                            DeviceMeasures.Add(item);
                            break;
                        }
                    case OutType.Tot_Vm_g:
                    case OutType.Tot_Vm:
                        {
                            var item = buildItem(meterReading, DeviceMeasureKind.MeasuredVolume, UnitMeasure.Mc);
                            DeviceMeasures.Add(item);
                            break;
                        }
                }
            }

            return DeviceMeasures;
        }

        public static void CollectValue(IDeviceValues valuesForReading, List<MeterReading> values)
        {
            foreach (var value in values)
            {
                switch (value.PhysicalQuantity)
                {
                    case OutType.Tot_EP:
                        ImportValue(valuesForReading.ImportedActiveEnergyTotalizer, value);
                        break;
                    case OutType.Tot_EPexp:
                        ImportValue(valuesForReading.ExportedActiveEnergyTotalizer, value);
                        break;
                    case OutType.Tot_EQInd:
                        ImportValue(valuesForReading.ImportedReactiveInductiveEnergyTotalizer, value);
                        break;
                    case OutType.Tot_EQexpInd:
                        ImportValue(valuesForReading.ExportedReactiveInductiveEnergyTotalizer, value);
                        break;
                    case OutType.Tot_EQCap:
                        ImportValue(valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer, value);
                        break;
                    case OutType.Tot_EQexpCap:
                        ImportValue(valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer, value);
                        break;
                    case OutType.PiccoPotAtt:
                        ImportValue(valuesForReading.ImportedActivePeakPower, value);
                        break;
                    case OutType.PiccoPotAttExp:
                        ImportValue(valuesForReading.ExportedActivePeakPower, value);
                        break;

                }
            }
        }

        public static void ImportValue(IDeviceValue<double> collectedItem, MeterReading Value)
        {
            collectedItem.SetValue(Value.Value.Value, null);
            collectedItem.Timestamp = Value.Timestamp;
        }
    }
}
