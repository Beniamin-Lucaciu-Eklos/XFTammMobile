using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.BL.Export
{
    public static class DeviceDataNormalizerExtensions
    {
        private static DeviceMeasureSampleMainInfo ApplyValueConversionIfNeeded(this DeviceMeasureSampleMainInfo sample, UnitMeasure sampleUm, UnitMeasure targetUm)
        {
            if (sample is not null && sample.Value is not null)
            {
                if (targetUm != sampleUm)
                {
                    double scalar = 1;

                    switch (targetUm)
                    {
                        case UnitMeasure.Wh:
                            {
                                if (sampleUm == UnitMeasure.kWh)
                                    scalar = 1000;
                            }
                            break;
                        case UnitMeasure.kWh:
                            {
                                if (sampleUm == UnitMeasure.Wh)
                                    scalar = 0.001;
                            }
                            break;
                        case UnitMeasure.W:
                            {
                                if (sampleUm == UnitMeasure.kW)
                                    scalar = 1000;
                            }
                            break;
                        case UnitMeasure.kW:
                            {
                                if (sampleUm == UnitMeasure.W)
                                    scalar = 0.001;
                            }
                            break;

                        case UnitMeasure.varh:
                            {
                                if (sampleUm == UnitMeasure.kVArh)
                                    scalar = 1000;
                            }
                            break;
                        case UnitMeasure.kVArh:
                            {
                                if (sampleUm == UnitMeasure.varh)
                                    scalar = 0.001;
                            }
                            break;
                        case UnitMeasure.VAr:
                            {
                                if (sampleUm == UnitMeasure.kVAr)
                                    scalar = 1000;
                            }
                            break;
                        case UnitMeasure.kVAr:
                            {
                                if (sampleUm == UnitMeasure.VAr)
                                    scalar = 0.001;
                            }
                            break;
                    }

                    sample.Value = sample.Value * scalar;
                }
            }

            return sample;
        }

        public static DeviceSearchResultDescriptor FillFromContext(this DeviceSearchResultDescriptor descriptor, ITMContext context)
        {
            if (descriptor is not null)
            {
                descriptor.SearchTimestamp = DateTime.Now;
                descriptor.OperatorId = context.User.OperatorId;
                descriptor.SerialNumber = context.Stage.Device.SerialNumber.Value;
                descriptor.SupplyPointCode = context.Stage.Device.SupplyPointCode.Value;
                descriptor.ModelKind = context.Stage.Device.Model.Kind;
            }

            return descriptor;
        }

        public static List<DeviceTraceSearchResultDescriptor> BuildQuarterHourlyTracesForElectricService(this List<DeviceMeasure> samples, DeviceMeasureKind measureKind, UnitMeasure targetUnitMeasure)
        {
            const string midnight = "000000";

            Func<DateTime, DeviceTraceSearchResultDescriptor> buildDescriptor = (day) =>
            {
                var daySamples = new DeviceMeasureSampleMainInfo[100];
                for (int i = 0; i < 100; i++)
                    daySamples[i] = new DeviceMeasureSampleMainInfo { Validity = DeviceMeasureValidity.Null, Value = null, Tariff = DeviceMeasureTariff.All };

                var descriptor = new DeviceTraceSearchResultDescriptor()
                {
                    Timestamp = day,
                    MeasureKind = measureKind,
                    Representation = DeviceMeasureRepresentation.Delta,
                    UnitOfMeasure = targetUnitMeasure,
                    TraceSamples = daySamples.ToList(),
                    SamplingKind = DeviceMeasureSamplingKind.QuarterHourly,
                };
                return descriptor;
            };

            Func<DateTime, int> getIndexArrayOfTraceSamples = (timestamp) =>
            {
                if (timestamp.PackTimeHHmmss() == midnight)
                    return 95;

                if (timestamp.Hour == 0)
                {
                    int mslot = 0;
                    int secs = timestamp.Minute * 60 + timestamp.Second;

                    if (secs <= 15 * 60)
                        mslot = 0;
                    else if ((secs > 15 * 60) && (secs <= 30 * 60))
                        mslot = 1;
                    else if ((secs > 30 * 60) && (secs <= 45 * 60))
                        mslot = 2;
                    else
                        mslot = 3;

                    return mslot;
                }
                else
                {
                    int shift = 3;
                    int hslot = shift + (timestamp.Hour - 1) * 4;
                    int mslot = 0;
                    int secs = timestamp.Minute * 60 + timestamp.Second;

                    if (secs > 0)
                    {
                        if (secs <= 15 * 60)
                            mslot = 1;
                        else if ((secs > 15 * 60) && (secs <= 30 * 60))
                            mslot = 2;
                        else if ((secs > 30 * 60) && (secs <= 45 * 60))
                            mslot = 3;
                        else
                            mslot = 4;
                    }

                    //01:00:00->3 OK
                    //01:00:01->4 OK
                    //01:15:00->4 OK
                    //01:30:00->5 OK
                    //01:45:00->6 OK
                    //01:45:01->7 OK
                    //01:59:59->7 OK
                    //02:00:00->7 OK
                    //23:45:00->94

                    return hslot + mslot;
                }

            };

            var builtTracesDictionary = new Dictionary<string, DeviceTraceSearchResultDescriptor>();
            var processedTimestampKeys = new List<string>();

            foreach (var sample in samples)
            {
                DateTime sampleTimestamp = sample.Timestamp;

                if (sampleTimestamp.PackTimeHHmmss() == midnight)
                    sampleTimestamp = sampleTimestamp.AddDays(-1);

                string sampleTimestampKey = sampleTimestamp.PackDateTimeyyyyMMddHHmmss();

                if (processedTimestampKeys.Contains(sampleTimestampKey))
                    continue;

                if (sample.Data is null || !sample.Data.Any(x => x.Kind == measureKind))
                    continue;

                var sampleData = sample.Data.Where(x => x.Kind == measureKind && x.Representation == DeviceMeasureRepresentation.Delta).FirstOrDefault();

                var referenceDay = new DateTime(sampleTimestamp.Year, sampleTimestamp.Month, sampleTimestamp.Day);
                string referenceDayKey = referenceDay.PackDateyyyyMMdd();

                DeviceTraceSearchResultDescriptor dayDescriptor = null;

                if (builtTracesDictionary.ContainsKey(referenceDayKey))
                    dayDescriptor = builtTracesDictionary[referenceDayKey];
                else
                {
                    dayDescriptor = buildDescriptor(referenceDay);
                    builtTracesDictionary.Add(referenceDayKey, dayDescriptor);
                }

                int indexArrayOfTraceSamples = getIndexArrayOfTraceSamples(sampleTimestamp);

                if (dayDescriptor.TraceSamples.Count > indexArrayOfTraceSamples)
                {
                    var normalizedData = sampleData.ApplyValueConversionIfNeeded(sampleData.UnitMeasure, targetUnitMeasure);
                    var traceSample = dayDescriptor.TraceSamples[indexArrayOfTraceSamples];

                    if (traceSample.Value is null)
                    {
                        traceSample.Value = normalizedData.Value;
                        traceSample.Validity = normalizedData.Validity;
                    }
                    else
                    {
                        //E' un campione dello stesso slot, essendo un delta consumo va sommato con il delta già inserito
                        traceSample.Value = (traceSample.Value ?? 0) + (normalizedData.Value ?? 0);
                        if (traceSample.Validity != DeviceMeasureValidity.Invalid && traceSample.Validity != DeviceMeasureValidity.Outage)
                        {
                            traceSample.Validity = normalizedData.Validity;
                        }
                    }
                }

                processedTimestampKeys.Add(sampleTimestampKey);
            }

            return builtTracesDictionary.Values.ToList();
        }


        public static List<DeviceTraceSearchResultDescriptor> BuildHourlyTracesForGasService(this List<DeviceMeasure> samples, DeviceMeasureKind measureKind, UnitMeasure targetUnitMeasure, KnownTimeZoneValue? deviceTimezone, TimeSpan? deviceStartOfConventionalGasDay)
        {
            KnownTimeZoneValue tzone = deviceTimezone ?? KnownTimeZoneValue.WEuropeStandardTime;
            int gasHour = deviceStartOfConventionalGasDay.HasValue ? deviceStartOfConventionalGasDay.Value.Hours : 6;

            Func<DateTime, DeviceTraceSearchResultDescriptor> buildDescriptor = (day) =>
            {
                var daySamples = new DeviceMeasureSampleMainInfo[25];
                for (int i = 0; i < 25; i++)
                    daySamples[i] = new DeviceMeasureSampleMainInfo { Validity = DeviceMeasureValidity.Null, Value = null, Tariff = DeviceMeasureTariff.All };

                var descriptor = new DeviceTraceSearchResultDescriptor()
                {
                    Timestamp = day,
                    MeasureKind = measureKind,
                    Representation = DeviceMeasureRepresentation.Delta,
                    UnitOfMeasure = targetUnitMeasure,
                    TraceSamples = daySamples.ToList(),
                    SamplingKind = DeviceMeasureSamplingKind.Hourly,
                };
                return descriptor;
            };

            Func<DateTime, int> getIndexArrayOfTraceSamples = (timestamp) =>
            {
                var hour = timestamp.Hour;

                if (hour > gasHour)
                    return hour - gasHour - 1;
                else
                    return hour + (23 - gasHour);

                /* Caso ora gas 6 (IT)
               0 7 (ofg+1)
               1 8
               2 9
               3 10
               .
               .
               16 23
               17 0
               18 1
               19 2
               20 3
               21 4
               22 5
               23 6*/
            };

            var builtTracesDictionary = new Dictionary<string, DeviceTraceSearchResultDescriptor>();

            foreach (var sample in samples)
            {
                DeviceMeasureRepresentation dmr = new DeviceMeasureRepresentation();

                if (measureKind == DeviceMeasureKind.Temperature || measureKind == DeviceMeasureKind.Pressure)
                {
                    dmr = DeviceMeasureRepresentation.Index;
                    if (sample.Data is null || !sample.Data.Any(x => x.Kind == measureKind && x.Representation == DeviceMeasureRepresentation.Index))
                        continue;
                }
                else
                {
                    dmr = DeviceMeasureRepresentation.Delta;
                    if (sample.Data is null || !sample.Data.Any(x => x.Kind == measureKind && x.Representation == DeviceMeasureRepresentation.Delta))
                        continue;
                }
                
                var sampleData = sample.Data.First(x => x.Kind == measureKind && x.Representation == dmr);

                DateTime sampleTimestamp = sample.Timestamp;

                if (sampleTimestamp.Hour <= gasHour)
                    sampleTimestamp = sampleTimestamp.AddDays(-1);

                var referenceDay = new DateTime(sampleTimestamp.Year, sampleTimestamp.Month, sampleTimestamp.Day);
                string referenceDayKey = referenceDay.PackDateyyyyMMdd();

                DeviceTraceSearchResultDescriptor dayDescriptor = null;

                if (builtTracesDictionary.ContainsKey(referenceDayKey))
                    dayDescriptor = builtTracesDictionary[referenceDayKey];
                else
                {
                    dayDescriptor = buildDescriptor(referenceDay);
                    builtTracesDictionary.Add(referenceDayKey, dayDescriptor);
                }

                int indexArrayOfTraceSamples = sampleData.RawPositionIndex ?? getIndexArrayOfTraceSamples(sampleTimestamp);

                if (dayDescriptor.TraceSamples.Count > indexArrayOfTraceSamples)
                {
                    var normalizedData = sampleData.ApplyValueConversionIfNeeded(sampleData.UnitMeasure, targetUnitMeasure);
                    var traceSample = dayDescriptor.TraceSamples[indexArrayOfTraceSamples];

                    if (traceSample.Value is null)
                    {
                        traceSample.Value = normalizedData.Value;
                        traceSample.Validity = normalizedData.Validity;
                    }
                    else
                    {
                        //E' un campione di uno slot già inserito
                        //se c'era passaggio da ora legale a solare allora è 25ora
                        //altrimenti sono da sommare i consumi (duplicazione campione perpossibile sincronizzazione clock) 
                        var isDstChange = sampleTimestamp.CheckIsDaylightSavingTime(tzone);

                        if (isDstChange)
                        {
                            indexArrayOfTraceSamples = 24;
                            traceSample = dayDescriptor.TraceSamples[indexArrayOfTraceSamples];
                        }

                        traceSample.Value = (traceSample.Value ?? 0) + (normalizedData.Value ?? 0);
                        if (traceSample.Validity != DeviceMeasureValidity.Invalid)
                        {
                            traceSample.Validity = normalizedData.Validity;
                        }
                    }
                }
            }

            return builtTracesDictionary.Values.ToList();
        }


        private static DeviceMeasureSampleMainInfo ApplyTotalizerDefaultsIfNeeded(this DeviceMeasureSampleMainInfo sample)
        {
            if (sample is not null)
            {
                if (!sample.Tariff.HasValue)
                    sample.Tariff = DeviceMeasureTariff.All;
            }

            return sample;
        }

        private static bool IsValidTotalizer(this DeviceMeasureSampleMainInfo sample)
        {
            return sample is not null && sample.Value is not null;
        }

        public static List<DeviceTotalizersSearchResultDescriptor> BuildTotalizersForElectricService(this List<DeviceMeasure> samples, DeviceMeasureKind measureKind, DeviceMeasureRepresentation measureRepresentation, UnitMeasure targetUnitMeasure)
        {
            Func<DateTime, DeviceMeasureSamplingKind, DeviceTotalizersSearchResultDescriptor> buildDescriptor = (timestamp, samplingKind) =>
            {
                var descriptor = new DeviceTotalizersSearchResultDescriptor()
                {
                    Timestamp = timestamp,
                    MeasureKind = measureKind,
                    UnitOfMeasure = targetUnitMeasure,
                    Representation = measureRepresentation,
                    SamplingKind = samplingKind,
                    Totalizers = new List<DeviceMeasureSampleMainInfo>()
                };

                return descriptor;
            };

            Func<DeviceMeasureTariff?, DeviceMeasureTariff> getTariffOrDefault = (tariff) => { return tariff.HasValue ? tariff.Value : DeviceMeasureTariff.All; };

            var builtTotalizersDictionary = new Dictionary<string, DeviceTotalizersSearchResultDescriptor>();

            foreach (var sample in samples)
            {
                string sampleTimestampKey = sample.Timestamp.PackDateTimeyyyyMMddHHmmss();

                if (builtTotalizersDictionary.ContainsKey(sampleTimestampKey))
                    continue;

                if (sample.Data is null || !sample.Data.Any(x => x.Kind == measureKind))
                    continue;

                var sampleDataItems = sample.Data.Where(x => x.Kind == measureKind);

                DeviceTotalizersSearchResultDescriptor totalizerDescriptor = buildDescriptor(sample.Timestamp, sample.SamplingKind);

                foreach (var sampleDataItem in sampleDataItems)
                {
                    if (sampleDataItem.Representation != measureRepresentation)
                        continue;

                    if (sampleDataItem.IsValidTotalizer() && !totalizerDescriptor.Totalizers.Any(x => getTariffOrDefault(x.Tariff) == getTariffOrDefault(sampleDataItem.Tariff)))
                    {
                        var normalizedData = sampleDataItem.ApplyValueConversionIfNeeded(sampleDataItem.UnitMeasure, targetUnitMeasure);
                        normalizedData = normalizedData.ApplyTotalizerDefaultsIfNeeded();

                        totalizerDescriptor.Totalizers.Add(normalizedData);
                    }
                }

                if (totalizerDescriptor.Totalizers.Count > 0)
                    builtTotalizersDictionary.Add(sampleTimestampKey, totalizerDescriptor);
            }

            return builtTotalizersDictionary.Values.ToList();
        }

        public static List<DeviceTotalizersSearchResultDescriptor> BuildTotalizersForGasService(this List<DeviceMeasure> samples, DeviceMeasureKind measureKind, DeviceMeasureRepresentation measureRepresentation, UnitMeasure targetUnitMeasure)
        {
            Func<DateTime, DeviceMeasureSamplingKind, DeviceTotalizersSearchResultDescriptor> buildDescriptor = (timestamp, samplingKind) =>
            {
                var descriptor = new DeviceTotalizersSearchResultDescriptor()
                {
                    Timestamp = timestamp,
                    MeasureKind = measureKind,
                    UnitOfMeasure = targetUnitMeasure,
                    Representation = measureRepresentation,
                    SamplingKind = samplingKind,
                    Totalizers = new List<DeviceMeasureSampleMainInfo>()
                };

                return descriptor;
            };

            var builtTotalizersDictionary = new Dictionary<string, DeviceTotalizersSearchResultDescriptor>();

            foreach (var sample in samples)
            {
                string sampleTimestampKey = sample.Timestamp.PackDateTimeyyyyMMddHHmmss();

                if (builtTotalizersDictionary.ContainsKey(sampleTimestampKey))
                    continue;

                if (sample.Data is null || !sample.Data.Any(x => x.Kind == measureKind))
                    continue;

                var sampleDataItems = sample.Data.Where(x => x.Kind == measureKind);

                DeviceTotalizersSearchResultDescriptor totalizerDescriptor = buildDescriptor(sample.Timestamp, sample.SamplingKind);

                foreach (var sampleDataItem in sampleDataItems)
                {
                    if (sampleDataItem.Representation != measureRepresentation)
                        continue;

                    if (sampleDataItem.IsValidTotalizer())
                    {
                        var normalizedData = sampleDataItem.ApplyValueConversionIfNeeded(sampleDataItem.UnitMeasure, targetUnitMeasure);
                        normalizedData = normalizedData.ApplyTotalizerDefaultsIfNeeded();

                        totalizerDescriptor.Totalizers.Add(normalizedData);
                    }
                }

                if (totalizerDescriptor.Totalizers.Count > 0)
                    builtTotalizersDictionary.Add(sampleTimestampKey, totalizerDescriptor);
            }

            return builtTotalizersDictionary.Values.ToList();
        }

        public static List<DeviceTotalizersSearchResultDescriptor> BuildTotalizersAndDiagnosticsForFiorentiniSsmIcon250LteGasService(this List<DeviceMeasure> samples)
        {
            Func<DateTime, DeviceMeasureSamplingKind, CurrentDiagnosticsFlags, DeviceTotalizersSearchResultDescriptor> buildDescriptor = (timestamp, samplingKind, diagnostics) =>
            {
                var descriptor = new DeviceTotalizersSearchResultDescriptor()
                {
                    Timestamp = timestamp,
                    UnitOfMeasure = UnitMeasure.ccf,
                    Representation = DeviceMeasureRepresentation.Index,
                    SamplingKind = samplingKind,
                    Totalizers = new List<DeviceMeasureSampleMainInfo>(),
                    Diagnostics = diagnostics
                };

                return descriptor;
            };

            var builtTotalizersDictionary = new Dictionary<string, DeviceTotalizersSearchResultDescriptor>();

            foreach (var sample in samples)
            {
                string sampleTimestampKey = sample.Timestamp.PackDateTimeyyyyMMddHHmmss();

                if (builtTotalizersDictionary.ContainsKey(sampleTimestampKey))
                    continue;

                if (sample.Data is null || !sample.Data.Any(x => x.Kind == DeviceMeasureKind.CompensatedVolume || x.Kind == DeviceMeasureKind.CompensatedVolumeInError))
                    continue;

                var totalizerDescriptor = buildDescriptor(sample.Timestamp, sample.SamplingKind, sample.Diagnostics);

                foreach (var sampleDataItem in sample.Data)
                {
                    if (sampleDataItem.Representation != DeviceMeasureRepresentation.Index)
                        continue;

                    if (sampleDataItem.IsValidTotalizer())
                    {
                        var normalizedData = sampleDataItem.ApplyValueConversionIfNeeded(sampleDataItem.UnitMeasure, UnitMeasure.ccf);
                        normalizedData = normalizedData.ApplyTotalizerDefaultsIfNeeded();

                        totalizerDescriptor.Totalizers.Add(normalizedData);
                    }
                }

                if (totalizerDescriptor.Totalizers.Count > 0)
                    builtTotalizersDictionary.Add(sampleTimestampKey, totalizerDescriptor);
            }

            return builtTotalizersDictionary.Values.ToList();
        }

        public static List<DeviceMeasureStatisticsSearchResultDescriptor> BuildStatisticsForGasService(this List<DeviceMeasure> samples)
        {
            Func<DateTime, LoadProfileStatistics, DeviceMeasureStatisticsSearchResultDescriptor> buildDescriptor = (timestamp, statistics) =>
            {
                var descriptor = new DeviceMeasureStatisticsSearchResultDescriptor()
                {
                    Timestamp = timestamp,
                    Statistics = statistics
                };

                return descriptor;
            };

            var builtTotalizersDictionary = new Dictionary<string, DeviceMeasureStatisticsSearchResultDescriptor>();

            foreach (var sample in samples)
            {
                string sampleTimestampKey = sample.Timestamp.PackDateTimeyyyyMMddHHmmss();

                if (builtTotalizersDictionary.ContainsKey(sampleTimestampKey))
                    continue;

                var statisticDescriptor = buildDescriptor(sample.Timestamp, sample.Statistics);

                builtTotalizersDictionary.Add(sampleTimestampKey, statisticDescriptor);
            }

            return builtTotalizersDictionary.Values.ToList();
        }

        private static bool IsValidEvent(this DeviceEvent sample)
        {
            return sample is not null
                    && !sample.Info.RawCode.IsNullOrEmpty()
                    && sample.Timestamp.IsValid();
        }

        public static List<DeviceEventSearchResultDescriptor> BuildEvents(this IEnumerable<DeviceEvent> samples, ITMContext context)
        {
            var builtItems = new List<DeviceEventSearchResultDescriptor>();

            if (samples is not null)
            {
                foreach (var sample in samples)
                {
                    if (sample.IsValidEvent())
                    {
                        var descriptor = new DeviceEventSearchResultDescriptor()
                        {
                            Event = sample,
                            Timestamp = sample.Timestamp,
                            UnitOfMeasure = UnitMeasure.Undefined,
                        };

                        builtItems.Add(descriptor);
                    }
                }

                foreach (var item in builtItems)
                    item.FillFromContext(context);
            }

            return builtItems;
        }
    }
}
