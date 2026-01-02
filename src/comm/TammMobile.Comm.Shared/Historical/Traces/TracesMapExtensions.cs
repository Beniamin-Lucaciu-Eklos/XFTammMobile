using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared
{
    public static class TracesMapExtensions
    {
        public static List<DeviceMeasure> DailyMeterTracesToDeviceReadings(this List<SharedDataStore.MeterTrace> dailyMeterTraces)
        {
            var activeEnergyImportDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ImportedActiveEnergy.Map()).FirstOrDefault();
            var activeEnergyImportSamples = new List<DeviceMeasureSample>();
            if (activeEnergyImportDailyTrace is not null)
            {
                activeEnergyImportSamples = activeEnergyImportDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            var activeEnergyExportDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ExportedActiveEnergy.Map()).FirstOrDefault();
            var activeEnergyExportSamples = new List<DeviceMeasureSample>();
            if (activeEnergyExportDailyTrace is not null)
            {
                activeEnergyExportSamples = activeEnergyExportDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            var reactiveEnergyQIDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ImportedReactiveInductiveEnergy.Map()).FirstOrDefault();
            var reactiveEnergyQISamples = new List<DeviceMeasureSample>();
            if (reactiveEnergyQIDailyTrace is not null)
            {
                reactiveEnergyQISamples = reactiveEnergyQIDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            var reactiveEnergyQIIDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ImportedReactiveCapacitiveEnergy.Map()).FirstOrDefault();
            var reactiveEnergyQIISamples = new List<DeviceMeasureSample>();
            if (reactiveEnergyQIIDailyTrace is not null)
            {
                reactiveEnergyQIISamples = reactiveEnergyQIIDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            var reactiveEnergyQIIIDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ExportedReactiveInductiveEnergy.Map()).FirstOrDefault();
            var reactiveEnergyQIIISamples = new List<DeviceMeasureSample>();
            if (reactiveEnergyQIIIDailyTrace is not null)
            {
                reactiveEnergyQIIISamples = reactiveEnergyQIIIDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            var reactiveEnergyQIVDailyTrace = dailyMeterTraces.Where(x => x.PhysicalQuantity == DeviceMeasureKind.ExportedReactiveCapacitiveEnergy.Map()).FirstOrDefault();
            var reactiveEnergyQIVSamples = new List<DeviceMeasureSample>();
            if (reactiveEnergyQIVDailyTrace is not null)
            {
                reactiveEnergyQIVSamples = reactiveEnergyQIVDailyTrace.DailyMeterTraceToDeviceReadingSamples();
            }

            Func<List<DeviceMeasureSample>, List<string>> extractDistinctTimestampsFromSamples = (samples) =>
            {
                List<string> distinctTimestamps = new List<string>();

                if (!samples.IsNullOrEmpty())
                {
                    distinctTimestamps = samples.Select(x => x.Timestamp.TryPackDateTimeyyyyMMddHHmmss()).ToList().Distinct().ToList();
                }

                return distinctTimestamps;
            };


            List<string> extractedTimestamps = new List<string>();

            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(activeEnergyImportSamples));
            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(activeEnergyExportSamples));
            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(reactiveEnergyQISamples));
            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(reactiveEnergyQIISamples));
            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(reactiveEnergyQIIISamples));
            extractedTimestamps.AddRange(extractDistinctTimestampsFromSamples(reactiveEnergyQIVSamples));

            var distinctTimestamps = extractedTimestamps.Distinct().ToList();

            var readings = new List<DeviceMeasure>();

            distinctTimestamps.ForEach(timestamp =>
            {
                var reading = new DeviceMeasure()
                {
                    DataKind = DeviceDataKind.Trace,
                    SamplingKind = DeviceMeasureSamplingKind.QuarterHourly,
                    Timestamp = timestamp.TryUnPackDateTimeyyyyMMddHHmmss().Value,
                };
                reading.Data.AddRange(activeEnergyImportSamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());
                reading.Data.AddRange(activeEnergyExportSamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());
                reading.Data.AddRange(reactiveEnergyQISamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());
                reading.Data.AddRange(reactiveEnergyQIISamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());
                reading.Data.AddRange(reactiveEnergyQIIISamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());
                reading.Data.AddRange(reactiveEnergyQIVSamples.Where(y => y.Timestamp.TryPackDateTimeyyyyMMddHHmmss() == timestamp).ToList());

                readings.Add(reading);
            });

            return readings;
        }

        public static DeviceMeasureKind Map(this SharedDataStore.OutType ot)
        {
            switch (ot)
            {
                case SharedDataStore.OutType.EP_15:
                    return DeviceMeasureKind.ImportedActiveEnergy;

                case SharedDataStore.OutType.EPexp_15:
                    return DeviceMeasureKind.ExportedActiveEnergy;

                case SharedDataStore.OutType.EQInd_15:
                    return DeviceMeasureKind.ImportedReactiveInductiveEnergy;

                case SharedDataStore.OutType.EQCap_15:
                    return DeviceMeasureKind.ImportedReactiveCapacitiveEnergy;

                case SharedDataStore.OutType.EQexpInd_15:
                    return DeviceMeasureKind.ExportedReactiveInductiveEnergy;

                case SharedDataStore.OutType.EQexpCap_15:
                    return DeviceMeasureKind.ExportedReactiveCapacitiveEnergy;

                case SharedDataStore.OutType.P_h:
                    return DeviceMeasureKind.Pressure;

                case SharedDataStore.OutType.T_h:
                    return DeviceMeasureKind.Temperature;

                case SharedDataStore.OutType.Qb_h:
                    return DeviceMeasureKind.CompensatedFlow;

                case SharedDataStore.OutType.Qm_1h:
                    return DeviceMeasureKind.MeasuredFlow;

                default:
                    throw new ArgumentException($"Unmatched OutType {ot}");

            }
        }

        public static DeviceMeasureValidity Map(this SharedDataStore.ValidityCheck validityCheck)
        {
            switch (validityCheck)
            {
                case SharedDataStore.ValidityCheck.Ok:
                    return DeviceMeasureValidity.Valid;

                case SharedDataStore.ValidityCheck.Null:
                    return DeviceMeasureValidity.Null;

                case SharedDataStore.ValidityCheck.Invalid:
                    return DeviceMeasureValidity.Invalid;

                case SharedDataStore.ValidityCheck.SkipSavingForBug:
                    return DeviceMeasureValidity.SkipSavingForBug;

                case SharedDataStore.ValidityCheck.Service:
                    return DeviceMeasureValidity.OutOfRange;

                default:
                    throw new ArgumentException($"Unmatched ValidityCheck {validityCheck}");
            }
        }

        public static SharedDataStore.OutType Map(this DeviceMeasureKind kind)
        {
            switch (kind)
            {
                case DeviceMeasureKind.ImportedActiveEnergy:
                    return SharedDataStore.OutType.EP_15;

                case DeviceMeasureKind.ExportedActiveEnergy:
                    return SharedDataStore.OutType.EPexp_15;

                case DeviceMeasureKind.ImportedReactiveInductiveEnergy:
                    return SharedDataStore.OutType.EQInd_15;

                case DeviceMeasureKind.ImportedReactiveCapacitiveEnergy:
                    return SharedDataStore.OutType.EQCap_15;

                case DeviceMeasureKind.ExportedReactiveInductiveEnergy:
                    return SharedDataStore.OutType.EQexpInd_15;

                case DeviceMeasureKind.ExportedReactiveCapacitiveEnergy:
                    return SharedDataStore.OutType.EQexpCap_15;

                case DeviceMeasureKind.Pressure:
                    return SharedDataStore.OutType.P_h;

                case DeviceMeasureKind.Temperature:
                    return SharedDataStore.OutType.T_h;

                case DeviceMeasureKind.CompensatedFlow:
                    return SharedDataStore.OutType.Qb_h;

                case DeviceMeasureKind.MeasuredFlow:
                    return SharedDataStore.OutType.Qm_1h;

                default:
                    throw new ArgumentException($"Unmatched DeviceMeasureKind {kind}");

            }
        }

        private static List<DeviceMeasureSample> DailyMeterTraceToDeviceReadingSamples(this SharedDataStore.MeterTrace dailyMeterTraceW)
        {
            var samples = new List<DeviceMeasureSample>();

            if (dailyMeterTraceW is not null && !dailyMeterTraceW.Values.IsNullOrEmpty() && !dailyMeterTraceW.Check.IsNullOrEmpty() && dailyMeterTraceW.Values.Count() == dailyMeterTraceW.Check.Count())
            {
                var kind = dailyMeterTraceW.PhysicalQuantity.Map();
                var um = kind.AsUnitMeasure();

                Func<DeviceMeasureSample> newReadingSample = () =>
                {
                    var sample = new DeviceMeasureSample(kind)
                    {
                        UnitMeasure = um,
                        Representation = DeviceMeasureRepresentation.Delta,
                        Tariff = DeviceMeasureTariff.All,
                    };

                    return sample;
                };

                DateTime day = dailyMeterTraceW.ReferenceDate;

                Func<int, DateTime> buildSampleTimestamp = (traceIndex) =>
                {
                    DateTime sd = new DateTime(day.Year, day.Month, day.Day, 0, 0, 0);
                    if (traceIndex < 96)
                        sd = sd.AddMinutes(15 * (traceIndex + 1));
                    else
                    {
                        //96-esimo campione = 02:15
                        //97-esimo campione = 02:30
                        //98-esimo campione = 02:45
                        //99-esimo campione = 03:00
                        sd = sd.AddMinutes(120 + (15 * (traceIndex - 95)));
                    }
                    return sd;
                };

                for (int index = 0; index < dailyMeterTraceW.Values.Count(); index++)
                {
                    if (dailyMeterTraceW.Check[index] == SharedDataStore.ValidityCheck.Null)
                        continue;

                    var sampleTimestamp = buildSampleTimestamp(index);
                    var sample = newReadingSample();

                    sample.Timestamp = sampleTimestamp;
                    sample.Validity = dailyMeterTraceW.Check[index].Map();

                    var energyWhValue = dailyMeterTraceW.Values[index] > 0 ? dailyMeterTraceW.Values[index] / 4.0 : 0;
                    sample.Value = energyWhValue;

                    samples.Add(sample);
                }
            }

            return samples;
        }
    }
}
