using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Shared.Historical.Traces;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Shared.Historical;

public static class HourlyTraces
{
    public static List<DeviceMeasure> MapToHourlyTraces(this IEnumerable<HourlyTraceCaptureObjects> captureObjects, IDeviceModel deviceModel)
    {
        var measures = new List<DeviceMeasure>();

        if (captureObjects is not null)
        {
            UnitMeasure qbUnitMeasure = deviceModel.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.SMch : UnitMeasure.ccfh;

            foreach (var captureObject in captureObjects)
            {
                var measure = new DeviceMeasure()
                {
                    Timestamp = captureObject.LocalDateTime,
                    DataKind = DeviceDataKind.Trace,
                    SamplingKind = DeviceMeasureSamplingKind.Hourly,
                    Diagnostics = captureObject.Diagnostics,
                };

                var qb = new DeviceMeasureSample(DeviceMeasureKind.CompensatedFlow)
                {
                    Value = captureObject.Qbc,
                    UnitMeasure = qbUnitMeasure,
                    Timestamp = captureObject.LocalDateTime,
                    Representation = DeviceMeasureRepresentation.Delta,
                };

                measure.Data.Add(qb);

                measures.Add(measure);
            }
        }

        return measures;
    }

    public static List<DeviceMeasure> MapToHourlyTracesForItaly(this List<MeterTrace> meterTraces, List<MeterReading> meterReadings)
    {
        var measures = new List<DeviceMeasure>();

        foreach (var trace in meterTraces)
        {
            DeviceMeasureKind measureKind = trace.PhysicalQuantity.Map();

            void assignMeasureKinds(DeviceMeasureSample sample)
            {
                switch (measureKind)
                {
                    case DeviceMeasureKind.CompensatedFlow:
                        {
                            sample.UnitMeasure = UnitMeasure.SMch;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break;

                    case DeviceMeasureKind.MeasuredFlow:
                        {
                            sample.UnitMeasure = UnitMeasure.Mch;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break;

                    case DeviceMeasureKind.Pressure:
                        {
                            sample.UnitMeasure = UnitMeasure.PressureBar;
                            sample.Representation = DeviceMeasureRepresentation.Index;
                        }
                        break;

                    case DeviceMeasureKind.Temperature:
                        {
                            sample.UnitMeasure = UnitMeasure.TemperatureK;
                            sample.Representation = DeviceMeasureRepresentation.Index;
                        }
                        break;

                    case DeviceMeasureKind.CompensatedVolume:
                        {
                            sample.UnitMeasure = UnitMeasure.SMc;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break; 
                }

                sample.Kind = measureKind;
            }

            for (int i = 0; i < trace.Values.Length; i++)
            {
                var timestamp = i < 24 ? trace.ReferenceDate.AddHours(6 + i + 1) : trace.ReferenceDate.AddHours(27);
                var measure = new DeviceMeasure()
                {
                    Timestamp = timestamp,
                    DataKind = DeviceDataKind.Trace,
                    SamplingKind = DeviceMeasureSamplingKind.Hourly,
                };

                double? value = null;

                if (trace.Check[i] == ValidityCheck.Null)
                    value = null;
                else
                    value = trace.Values[i];

                var qb = new DeviceMeasureSample(DeviceMeasureKind.CompensatedFlow)
                {
                    RawPositionIndex = i,
                    Value = value,
                    Timestamp = timestamp,
                    Tariff = DeviceMeasureTariff.All,
                    Validity = trace.Check[i].Map()
                };

                assignMeasureKinds(qb);
                measure.Data.Add(qb);
                measures.Add(measure);
            }

            List<MeterReading> readings = meterReadings;

            readings = readings.Where(x => x.Timestamp.Date == trace.ReferenceDate.Date).ToList();

            foreach (var reading in readings)
            {
                double? value = null;

                if (reading.Check == ValidityCheck.Null)
                    value = null;
                else
                  value = reading.Value;

                var totalizerMeasure = new DeviceMeasure()
                {
                    Timestamp = reading.Timestamp.Date,
                    DataKind = DeviceDataKind.Totalizer,
                    SamplingKind = DeviceMeasureSamplingKind.Hourly,
                };
                switch (reading.PhysicalQuantity)
                {
                    case OutType.Tot_Vb_g:
                        {
                            var sample = new DeviceMeasureSample(DeviceMeasureKind.CompensatedVolume)
                            {
                                Value = value,
                                Timestamp = reading.Timestamp.Date,
                                Tariff = DeviceMeasureTariff.All,
                                Representation = DeviceMeasureRepresentation.Index,
                                UnitMeasure = UnitMeasure.SMc
                            };
                            totalizerMeasure.Data.Add(sample);
                            measures.Add(totalizerMeasure);
                            break;
                        }
                    case OutType.Tot_Vm_g:
                        {
                            var sample = new DeviceMeasureSample(DeviceMeasureKind.MeasuredVolume)
                            {
                                Value = reading.Value,
                                Timestamp = reading.Timestamp.Date,
                                Tariff = DeviceMeasureTariff.All,
                                Representation = DeviceMeasureRepresentation.Index,
                                UnitMeasure = UnitMeasure.Mc
                            };
                            totalizerMeasure.Data.Add(sample);
                            measures.Add(totalizerMeasure);
                            break;
                        }
                    case OutType.Tot_Vme_g:
                        {
                            var sample = new DeviceMeasureSample(DeviceMeasureKind.MeasuredVolumeInError)
                            {
                                Value = reading.Value,
                                Timestamp = reading.Timestamp.Date,
                                Tariff = DeviceMeasureTariff.All,
                                Representation = DeviceMeasureRepresentation.Index,
                                UnitMeasure = UnitMeasure.Mc
                            };
                            totalizerMeasure.Data.Add(sample);
                            measures.Add(totalizerMeasure);
                            break;
                        }
                    case OutType.Qbc_max_g:
                        {
                            var sample = new DeviceMeasureSample(DeviceMeasureKind.CompensatedFlow)
                            {
                                Value = reading.Value,
                                Timestamp = reading.Timestamp.Date,
                                Tariff = DeviceMeasureTariff.All,
                                Representation = DeviceMeasureRepresentation.Index,
                                UnitMeasure = UnitMeasure.SMc,
                            };
                            totalizerMeasure.Data.Add(sample);
                            measures.Add(totalizerMeasure);
                            break;
                        }
                    default:
                        break;
                }
            }
        }
        return measures.OrderByDescending(x => x.Timestamp).ToList();
    }

    public static List<DeviceMeasure> MapToHourlyTraces(this List<SharedDataStore.MeterTrace> meterTraces, DeviceMeasureKind? filterMeasureKind)
    {
        var measures = new List<DeviceMeasure>();

        foreach (var trace in meterTraces)
        {
            DeviceMeasureKind measureKind = trace.PhysicalQuantity.Map();

            if (filterMeasureKind is not null)
            {
                if (measureKind != filterMeasureKind)
                    continue;
            }           

            void assignMeasureKinds(DeviceMeasureSample sample)
            {
                switch (measureKind)
                {
                    case DeviceMeasureKind.CompensatedFlow:
                        {
                            sample.UnitMeasure = UnitMeasure.SMch;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break;

                    case DeviceMeasureKind.MeasuredFlow:
                        {
                            sample.UnitMeasure = UnitMeasure.Mch;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break;

                    case DeviceMeasureKind.Pressure:
                        {
                            sample.UnitMeasure = UnitMeasure.PressureBar;
                            sample.Representation = DeviceMeasureRepresentation.Index;
                        }
                        break;

                    case DeviceMeasureKind.Temperature:
                        {
                            sample.UnitMeasure = UnitMeasure.TemperatureK;
                            sample.Representation = DeviceMeasureRepresentation.Index;
                        }
                        break;

                    case DeviceMeasureKind.CompensatedVolume:
                        {
                            sample.UnitMeasure = UnitMeasure.SMc;
                            sample.Representation = DeviceMeasureRepresentation.Delta;
                        }
                        break;
                }

                sample.Kind = measureKind;
            }

            for (int i = 0; i < trace.Values.Length; i++)
            {
                var timestamp = i < 24 ? trace.ReferenceDate.AddHours(6 + i + 1) : trace.ReferenceDate.AddHours(27);
                var measure = new DeviceMeasure()
                {
                    Timestamp = timestamp,
                    DataKind = DeviceDataKind.Trace,
                    SamplingKind = DeviceMeasureSamplingKind.Hourly,
                };

                double? value = null;

                if (trace.Check[i] == ValidityCheck.Null)
                    value = null;
                else
                    value = trace.Values[i];

                var qb = new DeviceMeasureSample(DeviceMeasureKind.CompensatedFlow)
                {
                    RawPositionIndex = i,
                    Value = value,
                    Timestamp = timestamp,
                    Tariff = DeviceMeasureTariff.All,
                    Validity = trace.Check[i].Map()
                };

                assignMeasureKinds(qb);
                measure.Data.Add(qb);
                measures.Add(measure);
            }
        }

        return measures.OrderByDescending(x => x.Timestamp).ToList();
    }
}
