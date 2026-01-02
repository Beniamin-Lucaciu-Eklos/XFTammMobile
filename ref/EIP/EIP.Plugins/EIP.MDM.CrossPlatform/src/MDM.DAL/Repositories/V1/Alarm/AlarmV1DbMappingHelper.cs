using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms.AlarmInfo;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public static class AlarmV1DbMappingHelper
    {
        public static WebAlarmV1 MapWebAlarmV1(M_ALMEx item, ITrnContext context)
        {
            var dto = new WebAlarmV1();

            if (!item.IsValid())
                return dto;

            FillWebAlarmV1(dto, item, context);

            return dto;
        }

        public static void FillWebAlarmBaseInfoV1(IWebAlarmBaseInfoV1 dto, M_ALMEx item, ITrnContext context)
        {
            dto.Id = item.GetId(context.Encryptor);
            dto.PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(item.FCAT, item.RUTG, item.RUTH).Wrap(context);
            dto.Device = DeviceV1MappingHelper.MapWebDeviceReducedV1(item, context);
            dto.SupplyPoint = item.MapWebSupplyPointReducedV1(context);
            dto.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(item, context);
            dto.FurtherInfo = BuildWebAlarmFurtherInfoV1(item.VAL, item.LASTFINFO, context);
            dto.Source = item.SRC.Wrap(context);
            dto.Category = item.CAT.Wrap(context);
            dto.Severity = item.SEV.Wrap(context);
            dto.Status = item.FST.Wrap(context);
            dto.Value = item.VAL;
            dto.EndDate = item.DTE;
            dto.LastOccurenceDate = item.LASTDTO;
            dto.Note = item.NTE;
            dto.Description = AlarmExtensions.GetAlarmDescription(item.VAL, context);
            dto.SupplyPointCustomer = item.DUT;
        }

        public static void FillWebAlarmV1(WebAlarmV1 dto, M_ALMEx item, ITrnContext context)
        {
            FillWebAlarmBaseInfoV1(dto, item, context);

            dto.StartDate = item.DTS;
            dto.OccurencesCount = item.OCCN;
        }

        private static WebAlarmFurtherInfoV1 BuildWebAlarmFurtherInfoV1(int val, string finfo, ITrnContext context)
        {
            var furtherInfo = new WebAlarmFurtherInfoV1() { Details = GetAlarmFurtherInfoDetails(val, finfo, context) };
            return furtherInfo;
        }

        public static WebAlarmReportV1 MapWebAlarmReportV1(M_ALMEx item, bool includeOccurrences, ITrnContext context)
        {
            var dto = new WebAlarmReportV1();

            if (!item.IsValid())
                return dto;

            FillWebAlarmBaseInfoV1(dto, item, context);

            bool isLastOccurence = item.LOKID == item.M_ALMOKID;

            if (includeOccurrences && !isLastOccurence)
            {
                dto.StartDate = null;
                dto.EndDate = null;
                dto.OccurencesCount = null;
                dto.LastOccurenceDate = item.DTO.Value;
                dto.FurtherInfo = BuildWebAlarmFurtherInfoV1(item.VAL, item.FINFO, context);
            }
            else
            {
                dto.StartDate = item.DTS;
                dto.OccurencesCount = item.OCCN;
            }

            return dto;
        }

        private static string GetAlarmFurtherInfoDetails(int val, string finfo, ITrnContext context)
        {
            string details = null;

            if (finfo.IsNullOrWhiteSpace())
                return details;

            var detailsPrefix = AlarmExtensions.GetAlarmDetail(val, context.Resources, context.User.GetCultureInfo());
            var detailsSuffix = GetAlarmFurtherInfoDetailsSuffix(val, finfo, context);

            details = $"{detailsPrefix} {detailsSuffix}".Trim();

            return details.IfNullOrEmpty(() => val.ToString());
        }

        private static string GetAlarmFurtherInfoDetailsSuffix(int alarm, string finfo, ITrnContext context)
        {
            string suffix = null;

            if (finfo.IsNullOrEmpty()) { return suffix; }

            switch (alarm)
            {
                case MdmAlarmValue.BatteryRemainingTime:
                    suffix = finfo.TryDeserializeJson<BatteryRemainingTimeAlarmInfoV1>(context)?.Hours.ToString(context.User.GetCultureInfo());
                    break;

                case MdmAlarmValue.Signal:
                    suffix = finfo.TryDeserializeJson<SignalAlarmInfoV1>(context)?.SignalStrength.ToString(context.User.GetCultureInfo());
                    break;

                case MdmAlarmValue.DeviceCommunicationStability:
                    var stabilityInfo = finfo.TryDeserializeJson<InternalCommunicationStabilityAlarmFurtherInfoV1>(context);
                    if (stabilityInfo != null && stabilityInfo.DaysWithoutSuccessCommunications >= 0)
                    {
                        var almInfo = new DeviceCommunicationsStabilityAlarmInfoV1()
                        {
                            MissingCommunicationsCount = (uint)stabilityInfo.DaysWithoutSuccessCommunications
                        };
                        suffix = almInfo.MissingCommunicationsCount.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.FailedDeviceCommunications:
                    var consKOInfo = finfo.TryDeserializeJson<InternalConsecutiveKOAlarmFurtherInfoV1>(context);
                    if (consKOInfo != null)
                    {
                        var almInfo = new FailedDeviceCommunicationsAlarmInfoV1()
                        {
                            Count = consKOInfo.ConsecutiveKOs
                        };
                        suffix = almInfo.Count.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.MissingDeviceCommunications:
                    var missingCommInfo = finfo.TryDeserializeJson<InternalMissingCommunicationsAlarmFurtherInfoV1>(context);
                    if (missingCommInfo != null && missingCommInfo.DaysWithoutCommunications >= 0)
                    {
                        var almInfo = new MissingDeviceCommunicationsAlarmInfoV1()
                        {
                            Count = (uint)missingCommInfo.DaysWithoutCommunications
                        };
                        suffix = almInfo.Count.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.ClockMisalignment:
                    var clockMisInfo = finfo.TryDeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(context);
                    if (clockMisInfo != null && clockMisInfo.LastClockMisalignmentSec >= 0)
                    {
                        var almInfo = new ClockMisalignmentAlarmInfoV1()
                        {
                            Sec = (uint)clockMisInfo.LastClockMisalignmentSec
                        };
                        suffix = almInfo.Sec.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.OverflowFromTrace:
                    var flow = finfo.TryDeserializeJson<OverflowFromTraceAlarmInfoV1>(context);
                    suffix = flow != null ? flow.MaximumFlow.ToString(context.User.GetCultureInfo()) + " - " + flow.RecordedFlow.ToString(context.User.GetCultureInfo()) : null;
                    break;

                case MdmAlarmValue.InvalidSamples:
                    var invalidSamplesInfo = finfo.TryDeserializeJson<InternalInvalidTraceAlarmFurtherInfoV1>(context);
                    if (invalidSamplesInfo != null && invalidSamplesInfo.InvalidTraceCount >= 0)
                    {
                        var almInfo = new InvalidSamplesAlarmInfoV1()
                        {
                            Count = (uint)invalidSamplesInfo.InvalidTraceCount
                        };
                        suffix = almInfo.Count.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.InvalidTotalizers:
                    var invalidTotInfo = finfo.TryDeserializeJson<InternalInvalidTotalizerAlarmFurtherInfoV1>(context);
                    if (invalidTotInfo != null && invalidTotInfo.InvalidReadingsCount >= 0)
                    {
                        var almInfo = new InvalidTotalizersAlarmInfoV1()
                        {
                            Count = (uint)invalidTotInfo.InvalidReadingsCount
                        };
                        suffix = almInfo.Count.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.HoursWithoutConsumption:
                    suffix = finfo.TryDeserializeJson<HoursWithoutConsumptionAlarmInfoV1>(context)?.Hours.ToString(context.User.GetCultureInfo());
                    break;

                case MdmAlarmValue.DaysWithoutConsumption:
                    var daysWoConsInfo = finfo.TryDeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(context);
                    if (daysWoConsInfo != null && daysWoConsInfo.ZeroConsumptionReadingsDaysCount >= 0)
                    {
                        var almInfo = new DaysWithoutConsumptionAlarmInfoV1()
                        {
                            Days = (uint)daysWoConsInfo.ZeroConsumptionReadingsDaysCount
                        };
                        suffix = almInfo.Days.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.LowHourlyConsumption:
                    suffix = finfo.TryDeserializeJson<LowHourlyConsumptionAlarmInfoV1>(context)?.Hours.ToString(context.User.GetCultureInfo());
                    break;

                case MdmAlarmValue.NightTimeHourlyConsumption:
                    suffix = finfo.TryDeserializeJson<NightTimeHourlyConsumptionAlarmInfoV1>(context)?.Consumption.ToString(context.User.GetCultureInfo());
                    break;

                case MdmAlarmValue.NegativeConsumption:
                    var consumption = finfo.TryDeserializeJson<NegativeConsumptionAlarmInfoV1>(context);
                    if (consumption != null)
                    {
                        suffix = consumption.PreviousTotalizerTimestamp.ToString(context.User.GetCultureInfo()) + " " +
                             consumption.PreviousTotalizerValue.ToString(context.User.GetCultureInfo()) + " - " +
                             consumption.NextTotalizerTimestamp.ToString(context.User.GetCultureInfo()) + " " +
                             consumption.NextTotalizerValue.ToString(context.User.GetCultureInfo());
                    }
                    break;

                case MdmAlarmValue.AnomalousSamples:
                    var anomSamplesInfo = finfo.TryDeserializeJson<InternalAnomalousTraceAlarmFurtherInfoV1>(context);
                    if (anomSamplesInfo != null && anomSamplesInfo.AnomalousTraceCount >= 0)
                    {
                        var almInfo = new AnomalousSamplesAlarmInfoV1()
                        {
                            Count = (uint)anomSamplesInfo.AnomalousTraceCount
                        };
                        suffix = almInfo.Count.ToString(context.User.GetCultureInfo());
                    }
                    break;

                default:
                    // Try to manage the alarm value as an event code
                    var deviceEventInfo = finfo.TryDeserializeJson<InternalDeviceEventAlarmFurtherInfoV1>(context);
                    if (deviceEventInfo != null &&
                        (!deviceEventInfo.ManufacturerEventCode.IsNullOrEmpty() ||
                        !deviceEventInfo.ManufacturerEventDescription.IsNullOrEmpty()))
                    {
                        suffix = $"[{deviceEventInfo.ManufacturerEventCode}] - {deviceEventInfo.ManufacturerEventDescription}";
                    }
                    break;
            }

            return suffix;
        }

        private static WebSupplyPointReducedV1 MapWebSupplyPointReducedV1(this M_ALMEx item, ITrnContext context)
        {
            var result = new WebSupplyPointReducedV1();

            if (!item.IsValid())
                return result;

            UTEKEY uteKey = new UTEKEY() { IDN = item.IDN, KUT = item.KUT };

            result.Id = uteKey.GetId(context.Encryptor);
            result.MasterCode = item.MASTERCODE;
            result.Code = item.CODUTE;

            result.FurtherInfo = new SupplyPointFurtherInfoV1()
            {
                PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(item.FCAT, item.RUTG, item.RUTH).Wrap(context)
            };

            return result;
        }

        public static WebAlarmExtendedV1 MapWebAlarmExtendedV1(M_ALMEx item, List<WebAlarmStatusInfoV1> statusChanges, List<WebAlarmOccurrenceInfoV1> occurrences, ITrnContext context)
        {
            var dto = new WebAlarmExtendedV1();

            if (!item.IsValid())
                return dto;

            FillWebAlarmV1(dto, item, context);

            dto.StatusChanges = statusChanges;
            dto.Occurrences = occurrences;

            return dto;
        }

        public static WebAlarmStatusInfoV1 MapWebAlarmStatusInfoV1(M_ALMS item, ITrnContext context)
        {
            WebAlarmStatusInfoV1 dto = new WebAlarmStatusInfoV1();

            if (!item.IsValid())
                return dto;

            dto.Id = item.GetId(context.Encryptor);
            dto.Timestamp = item.DTS;
            dto.Note = item.NTE;
            dto.Status = item.FST.Wrap(context);

            return dto;
        }

        public static WebAlarmOccurrenceInfoV1 MapWebAlarmOccurrenceInfoV1(int almVal, M_ALMO item, ITrnContext context)
        {
            WebAlarmOccurrenceInfoV1 dto = new WebAlarmOccurrenceInfoV1();

            if (!item.IsValid())
                return dto;

            dto.Id = item.GetId(context.Encryptor);
            dto.Timestamp = item.DTO;
            dto.FurtherInfo = BuildWebAlarmFurtherInfoV1(almVal, item.FINFO, context);

            return dto;
        }

        public static M_ALMS MapMassiveAlarmUpdateStatusRequestExtendedV1(MassiveAlarmUpdateStatusRequestExtendedV1 request, M_ALMKEY key)
        {
            return new M_ALMS()
            {
                ID = key.ID,
                FST = request.Request.Status.Value,
                DTS = DateTime.Now,
                UPS = request.OperatorDescription,
                NTE = request.Request.Note,
            };
        }

        public static AlarmInProgressV1 MapAlarmInProgressV1(M_ALMP mAlmp, IMdmContext context)
        {
            string reportingAlarmId = null;
            if (mAlmp.KALM.HasValue)
                reportingAlarmId = (new M_ALMKEY() { ID = mAlmp.KALM.Value }).GetId(context.Encryptor);

            var result = new AlarmInProgressV1()
            {
                Id = mAlmp.GetId(context.Encryptor),
                ReportingAlarmId = reportingAlarmId,
                AlarmSource = mAlmp.SRC,
                AlarmCategory = mAlmp.CAT,
                AlarmType = mAlmp.TYP,
                AlarmValue = mAlmp.VAL,
                AlarmSeverity = mAlmp.SEV,
                StartDate = mAlmp.DTS,
                ManualResolutionDate = mAlmp.DTM,
                AlarmCounter = mAlmp.ALMN,
                CounterDate = mAlmp.DTN,
                AutoresolveCounter = mAlmp.SLVN,
                Configuration = mAlmp.ACFG,
                CreationDate = mAlmp.UCD,
                UpdateDate = mAlmp.UPD,
            };

            return result;
        }

        public static AlarmInProgressWithDeviceDataId MapAlarmInProgressV1(M_ALMP_DEVDATAID mAlmpDevDataId, IMdmContext context)
        {
            var alarmInProgress = MapAlarmInProgressV1((M_ALMP)mAlmpDevDataId, context);

            AlarmInProgressWithDeviceDataId result = new AlarmInProgressWithDeviceDataId()
            {
                Id = alarmInProgress.Id,
                ReportingAlarmId = alarmInProgress.ReportingAlarmId,
                AlarmSource = alarmInProgress.AlarmSource,
                AlarmCategory = alarmInProgress.AlarmCategory,
                AlarmType = alarmInProgress.AlarmType,
                AlarmValue = alarmInProgress.AlarmValue,
                AlarmSeverity = alarmInProgress.AlarmSeverity,
                StartDate = alarmInProgress.StartDate,
                ManualResolutionDate = alarmInProgress.ManualResolutionDate,
                AlarmCounter = alarmInProgress.AlarmCounter,
                CounterDate = alarmInProgress.CounterDate,
                AutoresolveCounter = alarmInProgress.AutoresolveCounter,
                Configuration = alarmInProgress.Configuration,
                CreationDate = alarmInProgress.CreationDate,
                UpdateDate = alarmInProgress.UpdateDate,

                DeviceDataId = mAlmpDevDataId.DEVDATAID
            };

            return result;
        }        

        public static DailyProcessingAlarmDevice MapDailyProcessingAlarm(M_ALMDLY item, MdmServiceKind service, IMdmContext context)
        {
            var result = new DailyProcessingAlarmDevice()
            {
                AlarmValue = item.VAL,
                ProcessingDay = DateTime.ParseExact(item.DTLY, "yyyyMMdd", CultureInfo.InvariantCulture),
                DeviceId = (new MSEKEY() { IDN = item.IDN, KSE = item.KSE }).GetId(context.Encryptor),
                ServiceKind = service
            };
            
            return result;
        }

        public static AlarmInProgressTimingInfoV1 MapAlarmTimingInfoV1(M_ALMP_Timing mAlmp, IMdmContext context)
        {
            string processingAlarmId = (new M_ALMPKEY() { 
                KSE = mAlmp.KSE,
                VAL = mAlmp.VAL,
                TYP = mAlmp.TYP,
                IDN = mAlmp.IDN
            }).GetId(context.Encryptor);

            string reportingAlarmId = null;
            if (mAlmp.KALM.HasValue)
                reportingAlarmId = (new M_ALMKEY() { ID = mAlmp.KALM.Value }).GetId(context.Encryptor);

            var result = new AlarmInProgressTimingInfoV1()
            {
                Id = processingAlarmId,
                ReportingAlarmId = reportingAlarmId,
                ManualResolution = mAlmp.DTM,
                LastOccurrence = mAlmp.DTO,
                AlarmCounter = mAlmp.ALMN,
                CounterDate = mAlmp.DTN
            };

            return result;
        }

        public static InternalImportedReadingForAlarmV1 MapImportedReadingV1(M_IREAPH item, IMdmContext context)
        {
            var result = new InternalImportedReadingForAlarmV1()
            {
                SamplingDate = item.DTCL,
                Validity = item.FVAL,
                TotalConsumption = item.VTOT
            };

            return result;
        }

        public static InternalDeviceClassAndCategory MapInternalDevicePointCategoryV1(M_MSEEX_CLS_CAT classCatInfo, IMdmContext context)
        {
            MdmSizeClassKind? sizeClassKind = MapDeviceSizeClass(classCatInfo.SIZE_CLASS);

            var result = new InternalDeviceClassAndCategory()
            {
                DeviceId = new MSEKEY() {
                    IDN = classCatInfo.IDN,
                    KSE = classCatInfo.KSE
                }.GetId(context.Encryptor),
                AlarmSizeClass = ReadingV1MappingHelper.MapSizeClassForAlarm(sizeClassKind),
                PhysicalDeliveryPointsCategory = MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(classCatInfo.PPR_FCAT, classCatInfo.RUTG, classCatInfo.RUTH)
            };

            return result;
        }

        public static MdmSizeClassKind? MapDeviceSizeClass(string sizeClass)
        {
            if (sizeClass.IsNullOrEmpty())
                return null;

            MdmSizeClassKind? result = null;

            if (sizeClass == MdmSizeClassKind.G1dot6.GetDbValue()) {
                result = MdmSizeClassKind.G1dot6;
            }
            else if (sizeClass == MdmSizeClassKind.G2dot5.GetDbValue())
            {
                result = MdmSizeClassKind.G2dot5;
            }
            else if (sizeClass == MdmSizeClassKind.G4.GetDbValue())
            {
                result = MdmSizeClassKind.G4;
            }
            else if (sizeClass == MdmSizeClassKind.G5.GetDbValue())
            {
                result = MdmSizeClassKind.G5;
            }
            else if (sizeClass == MdmSizeClassKind.G6.GetDbValue())
            {
                result = MdmSizeClassKind.G6;
            }
            else if (sizeClass == MdmSizeClassKind.G10.GetDbValue())
            {
                result = MdmSizeClassKind.G10;
            }
            else if (sizeClass == MdmSizeClassKind.G16.GetDbValue())
            {
                result = MdmSizeClassKind.G16;
            }
            else if (sizeClass == MdmSizeClassKind.G22.GetDbValue())
            {
                result = MdmSizeClassKind.G22;
            }
            else if (sizeClass == MdmSizeClassKind.G25.GetDbValue())
            {
                result = MdmSizeClassKind.G25;
            }
            else if (sizeClass == MdmSizeClassKind.G40.GetDbValue())
            {
                result = MdmSizeClassKind.G40;
            }
            else if (sizeClass == MdmSizeClassKind.G65.GetDbValue())
            {
                result = MdmSizeClassKind.G65;
            }
            else if (sizeClass == MdmSizeClassKind.G80.GetDbValue())
            {
                result = MdmSizeClassKind.G80;
            }
            else if (sizeClass == MdmSizeClassKind.G100.GetDbValue())
            {
                result = MdmSizeClassKind.G100;
            }
            else if (sizeClass == MdmSizeClassKind.G150.GetDbValue())
            {
                result = MdmSizeClassKind.G150;
            }
            else if (sizeClass == MdmSizeClassKind.G160.GetDbValue())
            {
                result = MdmSizeClassKind.G160;
            }
            else if (sizeClass == MdmSizeClassKind.G200.GetDbValue())
            {
                result = MdmSizeClassKind.G200;
            }
            else if (sizeClass == MdmSizeClassKind.G250.GetDbValue())
            {
                result = MdmSizeClassKind.G250;
            }
            else if (sizeClass == MdmSizeClassKind.G400.GetDbValue())
            {
                result = MdmSizeClassKind.G400;
            }
            else if (sizeClass == MdmSizeClassKind.G650.GetDbValue())
            {
                result = MdmSizeClassKind.G650;
            }
            else if (sizeClass == MdmSizeClassKind.G700.GetDbValue())
            {
                result = MdmSizeClassKind.G700;
            }
            else if (sizeClass == MdmSizeClassKind.G1000.GetDbValue())
            {
                result = MdmSizeClassKind.G1000;
            }
            else if (sizeClass == MdmSizeClassKind.G1600.GetDbValue())
            {
                result = MdmSizeClassKind.G1600;
            }
            else if (sizeClass == MdmSizeClassKind.G2500.GetDbValue())
            {
                result = MdmSizeClassKind.G2500;
            }
            else if (sizeClass == MdmSizeClassKind.Gdm.GetDbValue())
            {
                result = MdmSizeClassKind.Gdm;
            }
            else if (sizeClass == MdmSizeClassKind.Gme.GetDbValue())
            {
                result = MdmSizeClassKind.Gme;
            }
            else if (sizeClass == MdmSizeClassKind.Gism.GetDbValue())
            {
                result = MdmSizeClassKind.Gism;
            }
            else if (sizeClass == MdmSizeClassKind.Gist.GetDbValue())
            {
                result = MdmSizeClassKind.Gist;
            }
            else if (sizeClass == MdmSizeClassKind.Giss.GetDbValue())
            {
                result = MdmSizeClassKind.Giss;
            }
            else if (sizeClass == MdmSizeClassKind.Gemis.GetDbValue())
            {
                result = MdmSizeClassKind.Gemis;
            }
            else if (sizeClass == MdmSizeClassKind.Getis.GetDbValue())
            {
                result = MdmSizeClassKind.Getis;
            }
            else if (sizeClass == MdmSizeClassKind.Gesis.GetDbValue())
            {
                result = MdmSizeClassKind.Gesis;
            }

            return result;
        }
    }
}