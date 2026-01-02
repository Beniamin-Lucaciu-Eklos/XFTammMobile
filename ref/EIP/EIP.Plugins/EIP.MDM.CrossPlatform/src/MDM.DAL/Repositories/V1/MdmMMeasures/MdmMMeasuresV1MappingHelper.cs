using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures
{
    public static class MdmMMeasuresV1MappingHelper
    {
        public static List<DailyReadingData> MapDailyReadingsData(List<InternalQuarterHourLoadProfileV1> items, ITrnContext context)
        {
            var result = new List<DailyReadingData>();

            int hours = items.FirstOrDefault().Values.Length;

            var activeImportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import);
            var reactiveImportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import);

            var activeExportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export);
            var reactiveExportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export);

            if (activeImportQuarterHour == null && reactiveImportQuarterHour == null && activeExportQuarterHour == null && reactiveExportQuarterHour == null)
                throw new OperationCanceledException("There are missing the active and reactive energies for import and export");

            var kFactor = CalculateKFactor(activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour);

            var hourForReading = 1;

            for (int hour = 0; hour < hours; hour = hour + 4)
            {
                if (!CheckTwentyFifthHour(hour, activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour))
                    continue;

                var readingDate = CalculateReadingDate(activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour, hourForReading);

                if (activeImportQuarterHour != null || reactiveImportQuarterHour != null)
                {
                    var dailyReadingDataImport = BuildDailyReadingData(hour, readingDate, kFactor, DailyReadingData.FSMValue.Positive, activeImportQuarterHour, reactiveImportQuarterHour);
                    result.Add(dailyReadingDataImport);
                }

                if (activeExportQuarterHour != null || reactiveExportQuarterHour != null)
                {
                    var dailyReadingDataExport = BuildDailyReadingData(hour, readingDate, kFactor, DailyReadingData.FSMValue.Negative, activeExportQuarterHour, reactiveExportQuarterHour);
                    result.Add(dailyReadingDataExport);
                }

                hourForReading++;
            }

            return result;
        }

        private static string MapMdmLoadProfileValidity(MdmLoadProfileValidityRawData? item)
        {
            if (!item.HasValue)
                item = MdmLoadProfileValidityRawData.Null;

            switch (item)
            {
                case MdmLoadProfileValidityRawData.Ok:
                    return "0";

                case MdmLoadProfileValidityRawData.OutageOfLessThan1Minute:
                    return "1";

                case MdmLoadProfileValidityRawData.OutageLongerThan1Minute:
                    return "2";

                case MdmLoadProfileValidityRawData.Invalid:
                    return "3";

                case MdmLoadProfileValidityRawData.Null:
                    return null;

                case MdmLoadProfileValidityRawData.OutOfRange:
                    return "2";

                default:
                    throw new TrnDataItemException();
            }
        }


        private static bool CheckTwentyFifthHour(int hour, InternalQuarterHourLoadProfileV1 activeImport, InternalQuarterHourLoadProfileV1 activeExport, InternalQuarterHourLoadProfileV1 reactiveImport, InternalQuarterHourLoadProfileV1 reactiveExport)
        {
            if (hour >= 96 && activeImport?.Values[hour] == null && activeExport?.Values[hour] == null && reactiveImport?.Values[hour] == null && reactiveExport?.Values[hour] == null)
                return false;
            else
                return true;
        }

        private static double CalculateKFactor(InternalQuarterHourLoadProfileV1 activeImport, InternalQuarterHourLoadProfileV1 activeExport, InternalQuarterHourLoadProfileV1 reactiveImport, InternalQuarterHourLoadProfileV1 reactiveExport)
        {
            var kapi = activeImport?.PrimaryElementRatioTransformer
                        ?? activeExport?.PrimaryElementRatioTransformer
                        ?? reactiveImport?.PrimaryElementRatioTransformer
                        ?? reactiveExport?.PrimaryElementRatioTransformer
                        ?? 1;

            var kasi = activeImport?.SecondaryElementRatioTransformer
                        ?? activeExport?.SecondaryElementRatioTransformer
                        ?? reactiveImport?.SecondaryElementRatioTransformer
                        ?? reactiveExport?.SecondaryElementRatioTransformer
                        ?? 1;

            var kFactor = Convert.ToDouble(kapi) / Convert.ToDouble(kasi);

            return kFactor;
        }

        private static string CalculateReadingDate(InternalQuarterHourLoadProfileV1 activeImport, InternalQuarterHourLoadProfileV1 activeExport, InternalQuarterHourLoadProfileV1 reactiveImport, InternalQuarterHourLoadProfileV1 reactiveExport, int hourForReading)
        {
            DateTime? samplingDate = activeImport?.Timestamp
                                    ?? activeExport?.Timestamp
                                    ?? reactiveImport?.Timestamp
                                    ?? reactiveExport?.Timestamp;

            if (samplingDate != null)
            {
                var readingDate = samplingDate.Value.GetDbValue(StringDateMode.yyyyMMdd);
                var readingTimestamp = $"{readingDate}{hourForReading.ToString().PadLeft(2, '0')}00";
                return readingTimestamp;
            }

            return null;
        }

        private static DailyReadingData BuildDailyReadingData(int hour, string readingDate, double kFactor, DailyReadingData.FSMValue signOfMeasure, InternalQuarterHourLoadProfileV1 active, InternalQuarterHourLoadProfileV1 reactive)
        {
            var dailyReadingData = new DailyReadingData
            {
                CodePDR = active?.SupplyPointCode ?? reactive?.SupplyPointCode,
                CodeService = "E",
                UnitOfMeasure = "H",
                ReadingDate = readingDate,
                SignOfMeasure = signOfMeasure,
            };

            if (active != null)
            {
                dailyReadingData.Attiva00 = active.Values[hour + 3] * kFactor;
                dailyReadingData.Attiva15 = active.Values[hour] * kFactor;
                dailyReadingData.Attiva30 = active.Values[hour + 1] * kFactor;
                dailyReadingData.Attiva45 = active.Values[hour + 2] * kFactor;
                dailyReadingData.DVLAttiva00 = MapMdmLoadProfileValidity(active.Checks[hour + 3]);
                dailyReadingData.DVLAttiva15 = MapMdmLoadProfileValidity(active.Checks[hour]);
                dailyReadingData.DVLAttiva30 = MapMdmLoadProfileValidity(active.Checks[hour + 1]);
                dailyReadingData.DVLAttiva45 = MapMdmLoadProfileValidity(active.Checks[hour + 2]);
            }

            if (reactive != null)
            {
                dailyReadingData.ReAttiva00 = reactive.Values[hour + 3] * kFactor;
                dailyReadingData.ReAttiva15 = reactive.Values[hour] * kFactor;
                dailyReadingData.ReAttiva30 = reactive.Values[hour + 1] * kFactor;
                dailyReadingData.ReAttiva45 = reactive.Values[hour + 2] * kFactor;
                dailyReadingData.DVLReAttiva00 = MapMdmLoadProfileValidity(reactive.Checks[hour + 3]);
                dailyReadingData.DVLReAttiva15 = MapMdmLoadProfileValidity(reactive.Checks[hour]);
                dailyReadingData.DVLReAttiva30 = MapMdmLoadProfileValidity(reactive.Checks[hour + 1]);
                dailyReadingData.DVLReAttiva45 = MapMdmLoadProfileValidity(reactive.Checks[hour + 2]);
            }

            return dailyReadingData;
        }

        [Obsolete("Old logic")]
        public static List<DailyReadingData> MapDailyReadingsData(List<InternalQuarterHourLoadProfileRawDataExtendedV1> items, ITrnContext context)
        {
            var result = new List<DailyReadingData>();

            int hours = items.FirstOrDefault().Values.Length;

            var activeImportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import);
            var reactiveImportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import);

            var activeExportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export);
            var reactiveExportQuarterHour = items.FirstOrDefault(x => x.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export);

            if (activeImportQuarterHour == null && reactiveImportQuarterHour == null && activeExportQuarterHour == null && reactiveExportQuarterHour == null)
                throw new OperationCanceledException("There are missing the active and reactive energies for import and export");

            var kFactor = CalculateKFactor(activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour);

            var hourForReading = 1;

            for (int hour = 0; hour < hours; hour = hour + 4)
            {
                if (!CheckTwentyFifthHour(hour, activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour))
                    continue;

                var readingDate = CalculateReadingDate(activeImportQuarterHour, activeExportQuarterHour, reactiveImportQuarterHour, reactiveExportQuarterHour, hourForReading);

                if (activeImportQuarterHour != null || reactiveImportQuarterHour != null)
                {
                    var dailyReadingDataImport = BuildDailyReadingData(hour, readingDate, kFactor, DailyReadingData.FSMValue.Positive, activeImportQuarterHour, reactiveImportQuarterHour);
                    result.Add(dailyReadingDataImport);
                }

                if (activeExportQuarterHour != null || reactiveExportQuarterHour != null)
                {
                    var dailyReadingDataExport = BuildDailyReadingData(hour, readingDate, kFactor, DailyReadingData.FSMValue.Negative, activeExportQuarterHour, reactiveExportQuarterHour);
                    result.Add(dailyReadingDataExport);
                }

                hourForReading++;
            }

            return result;
        }

        [Obsolete("Old logic")]
        private static DailyReadingData BuildDailyReadingData(int hour, string readingDate, double kFactor, DailyReadingData.FSMValue signOfMeasure, InternalQuarterHourLoadProfileRawDataExtendedV1 active, InternalQuarterHourLoadProfileRawDataExtendedV1 reactive)
        {
            var dailyReadingData = new DailyReadingData
            {
                CodePDR = active?.Code ?? reactive?.Code,
                CodeService = "E",
                UnitOfMeasure = "H",
                ReadingDate = readingDate,
                SignOfMeasure = signOfMeasure,
            };

            if (active != null)
            {
                dailyReadingData.Attiva00 = active.Values[hour + 3] * kFactor;
                dailyReadingData.Attiva15 = active.Values[hour] * kFactor;
                dailyReadingData.Attiva30 = active.Values[hour + 1] * kFactor;
                dailyReadingData.Attiva45 = active.Values[hour + 2] * kFactor;
                dailyReadingData.DVLAttiva00 = MapMdmLoadProfileValidity(active.Checks[hour + 3].Value);
                dailyReadingData.DVLAttiva15 = MapMdmLoadProfileValidity(active.Checks[hour].Value);
                dailyReadingData.DVLAttiva30 = MapMdmLoadProfileValidity(active.Checks[hour + 1].Value);
                dailyReadingData.DVLAttiva45 = MapMdmLoadProfileValidity(active.Checks[hour + 2].Value);
            }

            if (reactive != null)
            {
                dailyReadingData.ReAttiva00 = reactive.Values[hour + 3] * kFactor;
                dailyReadingData.ReAttiva15 = reactive.Values[hour] * kFactor;
                dailyReadingData.ReAttiva30 = reactive.Values[hour + 1] * kFactor;
                dailyReadingData.ReAttiva45 = reactive.Values[hour + 2] * kFactor;
                dailyReadingData.DVLReAttiva00 = MapMdmLoadProfileValidity(reactive.Checks[hour + 3].Value);
                dailyReadingData.DVLReAttiva15 = MapMdmLoadProfileValidity(reactive.Checks[hour].Value);
                dailyReadingData.DVLReAttiva30 = MapMdmLoadProfileValidity(reactive.Checks[hour + 1].Value);
                dailyReadingData.DVLReAttiva45 = MapMdmLoadProfileValidity(reactive.Checks[hour + 2].Value);
            }

            return dailyReadingData;
        }

        [Obsolete("Old logic")]
        private static bool CheckTwentyFifthHour(int hour, InternalQuarterHourLoadProfileRawDataExtendedV1 activeImport, InternalQuarterHourLoadProfileRawDataExtendedV1 activeExport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveImport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveExport)
        {
            if (hour >= 96 && activeImport?.Values[hour] == null && activeExport?.Values[hour] == null && reactiveImport?.Values[hour] == null && reactiveExport?.Values[hour] == null)
                return false;
            else
                return true;
        }

        [Obsolete("Old logic")]
        private static double CalculateKFactor(InternalQuarterHourLoadProfileRawDataExtendedV1 activeImport, InternalQuarterHourLoadProfileRawDataExtendedV1 activeExport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveImport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveExport)
        {
            var kapi = activeImport?.PrimaryElementRatioTransformer
                        ?? activeExport?.PrimaryElementRatioTransformer
                        ?? reactiveImport?.PrimaryElementRatioTransformer
                        ?? reactiveExport?.PrimaryElementRatioTransformer
                        ?? 1;

            var kasi = activeImport?.SecondaryElementRatioTransformer
                        ?? activeExport?.SecondaryElementRatioTransformer
                        ?? reactiveImport?.SecondaryElementRatioTransformer
                        ?? reactiveExport?.SecondaryElementRatioTransformer
                        ?? 1;

            var kFactor = Convert.ToDouble(kapi) / Convert.ToDouble(kasi);

            return kFactor;
        }

        [Obsolete("Old logic")]
        private static string CalculateReadingDate(InternalQuarterHourLoadProfileRawDataExtendedV1 activeImport, InternalQuarterHourLoadProfileRawDataExtendedV1 activeExport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveImport, InternalQuarterHourLoadProfileRawDataExtendedV1 reactiveExport, int hourForReading)
        {
            DateTime? samplingDate = activeImport?.Timestamp
                                    ?? activeExport?.Timestamp
                                    ?? reactiveImport?.Timestamp
                                    ?? reactiveExport?.Timestamp;

            if (samplingDate != null)
            {
                var readingDate = samplingDate.Value.GetDbValue(StringDateMode.yyyyMMdd);
                var readingTimestamp = $"{readingDate}{hourForReading.ToString().PadLeft(2, '0')}00";
                return readingTimestamp;
            }

            return null;
        }
    }
}
