using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Data.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    public static class TammMobileActivityOutcomeV1Helper
    {
        public static TammMobileActivityOutcomeV1 GetTammMobileOutcome(CommandOutcomeContentV1 outcomeContent, ITrnContext context)
        {
            WorkForceCommandOutcomeContentV1 workForceOutcomeContent = ParseWorkForceOutcomeContent(outcomeContent?.Raw, context);
            return workForceOutcomeContent?.TammMobileOutcome;
        }

        public static WorkForceCommandOutcomeContentV1 ParseWorkForceOutcomeContent(string raw, ITrnContext context)
        {
            WorkForceCommandOutcomeContentV1 outcome = raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(context);
            return outcome;
        }

        public static List<InternalReadingRawDataV1> ExtractRawReadings(TammMobileActivityOutcomeV1 activityOutcome)
        {
            Func<DateTime?, MdmReadingMeasureType, MdmReadingOrigin, MdmReadingType, MdmUnitOfMeasurement, double?, double?, double?, double?, double?, double?, double?, InternalReadingRawDataV1> buildReadingsBaSeInfo = (timestamp, physicalQuantity, origin, type, um, val, val1, val2, val3, val4, val5, val6) =>
            {
                if (!timestamp.HasValue || (!val.HasValue && !val1.HasValue && !val2.HasValue && !val3.HasValue && !val4.HasValue && !val5.HasValue && !val6.HasValue))
                    return null;

                var item = new InternalReadingRawDataV1
                {
                    Origin = origin,
                    ReadingType = type,
                    PhysicalQuantity = physicalQuantity,
                    Timestamp = timestamp,
                    Value = val.IfNull(() => ReadingsExtensions.ComputeTotalOrMaxValue(physicalQuantity, val1, val2, val3, val4, val5, val6)),
                    ValueRate1 = val1,
                    ValueRate2 = val2,
                    ValueRate3 = val3,
                    ValueRate4 = val4,
                    ValueRate5 = val5,
                    ValueRate6 = val6,
                };

                return item;
            };

            Func<TammMobileDeviceReadingsV1, MdmReadingType, MdmReadingOrigin, TammMobileActivityOutcomeV1, List<InternalReadingRawDataV1>> buildReadings = (mobreading, type, origin, outcome) =>
            {
                var items = new List<InternalReadingRawDataV1>();

                if (mobreading != null)
                {
                    string deviceSerialNumber = activityOutcome?.DeviceData?.Parameters?.SerialNumber;
                    string supplyPointCode = activityOutcome?.DeviceData?.Parameters?.SupplyPointCode ?? activityOutcome?.WorkOrder?.SupplyPointCode;

                    var item1 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_EnActive_Wit,
                        origin,
                        type,
                        MdmUnitOfMeasurement.Wh,
                        mobreading.ActiveEnergy,
                        mobreading.ActiveEnergyT1,
                        mobreading.ActiveEnergyT2,
                        mobreading.ActiveEnergyT3,
                        mobreading.ActiveEnergyT4,
                        mobreading.ActiveEnergyT5,
                        mobreading.ActiveEnergyT6);
                    if (item1 != null)
                        items.Add(item1);


                    var item2 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_EnActive_Exc,
                        origin,
                        type,
                        MdmUnitOfMeasurement.Wh,
                        mobreading.ActiveEnergyOutput,
                        mobreading.ActiveEnergyOutputT1,
                        mobreading.ActiveEnergyOutputT2,
                        mobreading.ActiveEnergyOutputT3,
                        mobreading.ActiveEnergyOutputT4,
                        mobreading.ActiveEnergyOutputT5,
                        mobreading.ActiveEnergyOutputT6);
                    if (item2 != null)
                        items.Add(item2);

                    var item3 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                       origin,
                        type,
                        MdmUnitOfMeasurement.Varh,
                        mobreading.ReactiveEnergy,
                        mobreading.ReactiveEnergyT1,
                        mobreading.ReactiveEnergyT2,
                        mobreading.ReactiveEnergyT3,
                        mobreading.ReactiveEnergyT4,
                        mobreading.ReactiveEnergyT5,
                        mobreading.ReactiveEnergyT6);
                    if (item3 != null)
                        items.Add(item3);

                    var item4 = buildReadingsBaSeInfo(
                       mobreading.Timestamp,
                       MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                       origin,
                       type,
                       MdmUnitOfMeasurement.Varh,
                       mobreading.ReactiveEnergyOutput,
                       mobreading.ReactiveEnergyOutputT1,
                       mobreading.ReactiveEnergyOutputT2,
                       mobreading.ReactiveEnergyOutputT3,
                       mobreading.ReactiveEnergyOutputT4,
                       mobreading.ReactiveEnergyOutputT5,
                       mobreading.ReactiveEnergyOutputT6);
                    if (item4 != null)
                        items.Add(item4);

                    var item5 = buildReadingsBaSeInfo(
                        mobreading.ActivePeakPowerTimestamp,
                        MdmReadingMeasureType.PeakPower_Active_Wit,
                        origin,
                        type,
                        MdmUnitOfMeasurement.W,
                        mobreading.ActivePeakPower,
                        mobreading.ActivePeakPowerT1,
                        mobreading.ActivePeakPowerT2,
                        mobreading.ActivePeakPowerT3,
                        mobreading.ActivePeakPowerT4,
                        mobreading.ActivePeakPowerT5,
                        mobreading.ActivePeakPowerT6);
                    if (item5 != null)
                        items.Add(item5);

                    var item6 = buildReadingsBaSeInfo(
                        mobreading.ActivePeakPowerOutputTimestamp,
                        MdmReadingMeasureType.PeakPower_Active_Exc,
                        origin,
                        type,
                        MdmUnitOfMeasurement.W,
                        mobreading.ActivePeakPowerOutput,
                        mobreading.ActivePeakPowerOutputT1,
                        mobreading.ActivePeakPowerOutputT2,
                        mobreading.ActivePeakPowerOutputT3,
                        mobreading.ActivePeakPowerOutputT4,
                        mobreading.ActivePeakPowerOutputT5,
                        mobreading.ActivePeakPowerOutputT6);
                    if (item6 != null)
                        items.Add(item6);

                    //
                    var item7 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                        origin,
                        type,
                        MdmUnitOfMeasurement.Varh,
                        mobreading.ReactiveCapacitiveEnergy,
                        mobreading.ReactiveCapacitiveEnergyT1,
                        mobreading.ReactiveCapacitiveEnergyT2,
                        mobreading.ReactiveCapacitiveEnergyT3,
                        mobreading.ReactiveCapacitiveEnergyT4,
                        mobreading.ReactiveCapacitiveEnergyT5,
                        mobreading.ReactiveCapacitiveEnergyT6);
                    if (item7 != null)
                        items.Add(item7);

                    var item8 = buildReadingsBaSeInfo(
                       mobreading.Timestamp,
                       MdmReadingMeasureType.Tot_CapReactiveEn_Exc,
                       origin,
                       type,
                       MdmUnitOfMeasurement.Varh,
                       mobreading.ReactiveCapacitiveEnergyOutput,
                       mobreading.ReactiveCapacitiveEnergyOutputT1,
                       mobreading.ReactiveCapacitiveEnergyOutputT2,
                       mobreading.ReactiveCapacitiveEnergyOutputT3,
                       mobreading.ReactiveCapacitiveEnergyOutputT4,
                       mobreading.ReactiveCapacitiveEnergyOutputT5,
                       mobreading.ReactiveCapacitiveEnergyOutputT6);
                    if (item8 != null)
                        items.Add(item8);

                    items.ForEach(x =>
                    {
                        x.DeviceSerialNumber = deviceSerialNumber;
                        x.Source = MdmExternalDataSource.Mobile;
                        x.ValidationStatus = MdmReadingValidity.Ok;
                    });
                }

                return items;
            };

            var readings = new List<InternalReadingRawDataV1>();

            if (activityOutcome != null)
            {
                var readingInfo = activityOutcome.ActivityCode.ComputeDefaultReadingsInfoByCommandCode();

                var currentReadings = buildReadings(activityOutcome.DeviceData?.Data?.CurrentReadings, MdmReadingType.Instantaneous, readingInfo.Item2, activityOutcome);

                if (currentReadings != null && currentReadings.Count > 0)
                    readings.AddRange(currentReadings);

                var lastBillingReadings = buildReadings(activityOutcome.DeviceData?.Data?.LastBillingReadings, MdmReadingType.BillingPeriod, readingInfo.Item2, activityOutcome);

                if (lastBillingReadings != null && lastBillingReadings.Count > 0)
                    readings.AddRange(lastBillingReadings);
            }

            return readings;
        }

        public static List<InternalQuarterHourLoadProfileRawDataV1> ExtractRawQuarterHourLoadProfiles(TammMobileActivityOutcomeV1 activityOutcome)
        {
            var loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();

            if (activityOutcome != null)
            {
                TammMobileDeviceLoadProfilesV1 lp = activityOutcome.DeviceData?.Data?.LoadProfiles;

                if (lp != null)
                {
                    switch (lp.Format)
                    {
                        case TammMobileLoadProfilesRawContentFormat.Compact:
                        default:
                            {
                                loadProfiles = ConvertQuarterHourSamplesCompactToInternalQuarterHourLoadProfileRawDataV1(lp.QuarterHourSamplesCompact);
                                if(loadProfiles!=null && loadProfiles.Count()>0)
                                    loadProfiles.Each(x =>
                                    {
                                        x.DeviceSerialNumber = activityOutcome.DeviceData?.Parameters?.SerialNumber;
                                        x.Source = MdmExternalDataSource.Mobile;
                                        // assume TammMobile in Italy only
                                        x.TimeZone = TrnTimeZone.WestEuropeStandardTime;
                                    });
                            }
                            break;
                    }
                }
            }

            return loadProfiles;
        }

        public static List<InternalQuarterHourLoadProfileRawDataV1> ConvertQuarterHourSamplesCompactToInternalQuarterHourLoadProfileRawDataV1(Dictionary<string, object> quarterHourSampleCompact)
        {
            var qhResult = new List<InternalQuarterHourLoadProfileRawDataV1>();

            foreach (var kvp in quarterHourSampleCompact)
            {
                DateTime qhDate = DateTime.Parse(kvp.Key);

                var qhlpList = (JArray)kvp.Value;

                foreach (var qhlpObj in qhlpList)
                {
                    var qhlpArray = (JArray)qhlpObj;
                    var measureType = MapToQuarterHourLoadProfileMeasureType((int)qhlpArray[0]);

                    if (!measureType.HasDefinedValue())
                        continue;

                    var qhlpRaw = new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        PhysicalQuantity = measureType,
                        Timestamp = qhDate,
                        Values = new double?[100],
                        Checks = new MdmLoadProfileValidityRawData?[100],
                        ReceivingDate = DateTime.Now,                        
                    };
                    qhlpRaw.Checks.Each(x => x = MdmLoadProfileValidityRawData.Null);

                    var samplesArray = (JArray)qhlpArray[1];

                    int sampleIndex = 0;
                    for (int i = 0; i < samplesArray.Count; i += 2)
                    {
                        if (sampleIndex < 100)
                        {
                            qhlpRaw.Values[sampleIndex] = (double?)samplesArray[i];
                            if ((double?)samplesArray[i] == null)
                            {
                                qhlpRaw.Checks[sampleIndex] = MdmLoadProfileValidityRawData.Null;
                            }
                            else
                            {
                                var validity = MapToMdmLoadProfileValidityRawData((int)samplesArray[i + 1]);
                                qhlpRaw.Checks[sampleIndex] = validity;

                                if (validity == MdmLoadProfileValidityRawData.Null)
                                    qhlpRaw.Values[sampleIndex] = null;
                            }                            
                        }

                        sampleIndex++;
                    }

                    qhResult.Add(qhlpRaw);
                }
            }

            return qhResult;
        }

        public static MdmLoadProfileValidityRawData MapToMdmLoadProfileValidityRawData(int validity)
        {
            return validity switch
            {
                0 => MdmLoadProfileValidityRawData.Null,
                1 => MdmLoadProfileValidityRawData.Ok,
                2 => MdmLoadProfileValidityRawData.Invalid,
                3 => MdmLoadProfileValidityRawData.OutOfRange,
                4 => MdmLoadProfileValidityRawData.OutageOfLessThan1Minute,
                5 => MdmLoadProfileValidityRawData.OutageLongerThan1Minute,
                _ => MdmLoadProfileValidityRawData.Invalid,
            };
        }

        public static MdmQuarterHourLoadProfileMeasureType MapToQuarterHourLoadProfileMeasureType(int measureType)
        {
            return measureType switch
            {
                0 => MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                1 => MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                2 => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                3 => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                4 => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                5 => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,
                _ => (MdmQuarterHourLoadProfileMeasureType)100,
            };
        }
    }
}
