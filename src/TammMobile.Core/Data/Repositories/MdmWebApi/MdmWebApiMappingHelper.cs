using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.App;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xamarin.Essentials;
using static System.FormattableString;

namespace TammMobile.Core.Data
{
    public static class MdmWebApiMappingHelper
    {
        public static HandHeldInfoV1 BuildV1()
        {
            string serialNumber = null;
            string imei = null;
            string description = DeviceInfo.Name;

            return new HandHeldInfoV1
            {
                Brand = DeviceInfo.Manufacturer,
                Model = DeviceInfo.Model,
                OsVersion = DeviceInfo.VersionString,
                SerialNumber = serialNumber,
                Imei = imei,
                Description = description
            };
        }

        public static ITammMobileHandHeldRequestV1 BuildTammMobileHandHeldRequestV1(this ITMContext context)
        {
            var appOptions = context.Application.Options;

            var request = new TammMobileHandHeldRequestV1
            {
                HandHeldId = appOptions.HandHeldId,
                DeviceId = appOptions.DeviceId,
                HandHeldInfo = BuildV1(),
                ApplicationVersion = appOptions.Version.FullVersion,
                Platform = context.Application.PlatformService.GetCurrentTammMobilePlatform()
            };

            return request;
        }

        public static TammMobileInfoV1 GetApplicationInfo(ITMContext context)
        {
            var handHeldRequest = BuildTammMobileHandHeldRequestV1(context);
            TammMobileInfoV1 applicationInfo = new TammMobileInfoV1
            {
                HandHeldId = handHeldRequest.HandHeldId,
                DeviceId = handHeldRequest.DeviceId,
                ApplicationVersion = handHeldRequest.ApplicationVersion,
                HandHeldInfo = handHeldRequest.HandHeldInfo,
                Platform = handHeldRequest.Platform,
            };
            return applicationInfo;
        }

        public static TammMobileLicenseRequestV1 BuildTammMobileLicenseRequestV1(this ITMContext context, string activationKey)
        {
            var request = new TammMobileLicenseRequestV1();

            ITammMobileHandHeldRequestV1 handHeldRequest = BuildTammMobileHandHeldRequestV1(context);

            request.Acquire(handHeldRequest);
            request.WfmId = context.Application.Options.WfmId;
            request.ActivationKey = activationKey;
            request.Operator = context.User.Name.IfNullOrWhiteSpace(() => context.Application.Options.LastLoggedInUserName);

            return request;
        }

        public static TrnLoginInfoV1 MapLoginInfoV1(string userName, string password, TrnAuthenticationKind authenticationKind)
        {
            return new TrnLoginInfoV1
            {
                UserName = userName,
                Password = password,
                Application = "@AMM",
                AuthenticationKind = authenticationKind
            };
        }

        public static TammMobileDeviceSecurityKeysRequestV1 BuildDeviceSecurityKeysRequest(this ITMContext context, ITammMobileActivityInfoV1 activityInfo)
        {
            var request = new TammMobileDeviceSecurityKeysRequestV1();

            ITammMobileHandHeldRequestV1 handHeldRequest = BuildTammMobileHandHeldRequestV1(context);

            request.Acquire(handHeldRequest);
            request.Acquire(activityInfo);

            return request;
        }

        public static ITammMobileActivityInfoV1 BuildTammMobileActivityInfoV1(string serialNumber, string supplyPointCode,
                                                                                IDeviceModel deviceModel,
                                                                                TammMobileHandHeldRequestSource requestSource,
                                                                                string sourceId, string sourceExternalId,
                                                                                string sourceCode, string sourceActivityCode)
        {
            var activityInfo = new TammMobileActivityInfoV1
            {
                DeviceSerialNumber = serialNumber,
                SupplyPointCode = supplyPointCode,
                DeviceModelCode = deviceModel?.Kind.GetDbValue(),
                DeviceKind = deviceModel?.DeviceKind,
                Source = requestSource,
                SourceId = sourceId,
                SourceExternalId = sourceExternalId,
                SourceCode = sourceCode,
                SourceActivityCode = sourceActivityCode,
            };

            return activityInfo;
        }

        public static List<WorkForceOrderActionRequestV1> MapActivitiesToUpdateStatusRequests(IEnumerable<DbWorkForceActivity> activities,
                                                                                                MdmWorkForceOrderRequestedStatus status,
                                                                                                ITMContext context)
        {
            return activities.Select(x => new WorkForceOrderActionRequestV1
            {
                Id = x.Id,
                Action = MdmWorkForceOrderActionKind.UpdateStatus,
                Content = new WorkOrderContentV1
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = new WorkForceOrderUpdateStatusActionContentV1
                    {
                        DownloadDate = DateTime.Now,
                        Status = status,
                        Note = x.OperatorNotes
                    }.SerializeAsJson(context)
                },
                HandHeldInfo = BuildV1()
            }).ToList();
        }

        public static List<WfmWorkForceDataReadingOrderOutcomeV1> MapDbWorkForceDataReadingActivityToWfmWorkForceDataReadingOrderOutcomeV1(
                                                                                           IEnumerable<DbWorkForceDataReadingActivity> activities)
        {
            var ret = new List<WfmWorkForceDataReadingOrderOutcomeV1>();
            foreach (var a in activities)
            {
                var walkByData = a.OutcomeData.DeserializeJson<WalkByData>(TrnJsonSettings.Default);
                ret.Add(new WfmWorkForceDataReadingOrderOutcomeV1
                {
                    Id = a.ActivitiesId,
                    OutcomeRawContent = a.OutcomeData,
                    Reading = new Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.ReadingRawDataV1
                    {
                        DeviceSerialNumber = walkByData.OmsData.Ldn,
                        Origin = Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.MdmReadingOrigin.DataReading,
                        ReadingType = Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.MdmReadingType.Instantaneous,
                        ValidationStatus = walkByData.WaterMeterBusData is not null ? Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.MdmReadingValidity.Ok : Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.MdmReadingValidity.Invalid,
                        Timestamp = walkByData.Timestamp,
                        PhysicalQuantity = Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings.MdmReadingMeasureType.Tot_Volume_Measured,
                        Value = (walkByData.WaterMeterBusData is not null ? walkByData.WaterMeterBusData.Totalizer.Value : 0.0)
                    }
                });
            }
            return ret;
        }

        public static WfmMassiveWorkForceDataReadingOrderActionRequestV1 MapMassiveWorkForceDataReadingOrderToUpdateStatusRequests(
                                                                                         DbMassiveWorkForceDataReadingOrder order,
                                                                                         MdmMassiveWorkForceDataReadingOrderActionKind action,
                                                                                         MdmMassiveWorkForceDataReadingOrderRequestedStatus status,
                                                                                         ITMContext context)
        {
            return new WfmMassiveWorkForceDataReadingOrderActionRequestV1
            {
                Id = order.WorkOrder.Id,
                Action = action,
                Status = status
            };
        }

        public static WfmMassiveWorkForceDataReadingOrderActionRequestV1 MapMassiveWorkForceDataReadingOrderToUpdateStatusRequests(
                                                                                             DbMassiveWorkForceDataReadingOrder order,
                                                                                               IEnumerable<DbWorkForceDataReadingActivity> activities,
                                                                                               MdmMassiveWorkForceDataReadingOrderActionKind action, ITMContext context)
        {
            return new WfmMassiveWorkForceDataReadingOrderActionRequestV1
            {
                Id = order.WorkOrder.Id,
                Action = action,
                DownloadedOrders = activities.Select(a => a.ActivitiesId).ToList()
            };
        }

        public static List<WorkForceOrderActionRequestV1> MapActivitiesToFinalizeRequests(IEnumerable<DbWorkForceActivity> activities, ITMContext context)
        {
            return activities.Select(x => new WorkForceOrderActionRequestV1
            {
                Id = x.Id,
                Action = MdmWorkForceOrderActionKind.Finalize,
                Content = new WorkOrderContentV1
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = new WorkForceOrderFinalizeActionContentV1
                    {
                        WorkForceResult = AppToAppOutcomingData.GetRawContent(x.OutcomeActivities, context.Data.Options.Dto.Json),
                        Note = x.OperatorNotes
                    }.SerializeAsJson(context)
                },
                HandHeldInfo = BuildV1()
            }).ToList();
        }

        public static List<WfmWorkForceOrderRequestV1> MapAppActivitiesToUploadRequests(IEnumerable<DbWorkForceActivity> activities, ITMContext context)
        {
            return activities.Select(x => new WfmWorkForceOrderRequestV1
            {
                Code = x.Code,
                CompanyId = x.WorkOrder.CompanyId,
                ExternalId = x.ExternalId,
                DeviceSerialNumber = x.DeviceSerialNumber,
                SupplyPointCode = x.SupplyPointCode,
                Service = x.WorkOrder.Service,
                Note = x.OperatorNotes,
                WorkForceData = x.WorkOrder.SafeEncode(context.Data.Options.Dto),
                WorkForceOperatorId = x.OperatorId,
                WorkForceResult = AppToAppOutcomingData.GetRawContent(x.OutcomeActivities, context.Data.Options.Dto.Json)
            }).ToList();
        }


        public static TammMobileReadingRawDataV1 MapToTammMobileReading(DbDeviceReadingRawData dbItem, string companyId)
        {
            IDeviceModel model = KnownDeviceModels.Instance.Find(dbItem.ModelKind);

            var rawData = new TammMobileReadingRawDataV1
            {
                CompanyId = companyId,
                Service = model.Service,
                SupplyPointCode = dbItem.SupplyPointCode,
                Id = Invariant($"{dbItem.Id}"),
                DeviceSerialNumber = dbItem.SerialNumber,
                RemoteReadingId = DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(dbItem.SerialNumber, dbItem.SupplyPointCode, model),
                ValidationStatus = MapToMdmReadingValidity(dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is null or DeviceMeasureTariff.All)?.Validity ?? DeviceMeasureValidity.Null),
                Origin = MdmReadingOrigin.Spontaneous,
                PhysicalQuantity = Map(dbItem.MeasureKind, dbItem.Representation),
                ReadingType = Map(dbItem.SamplingKind),
                Timestamp = dbItem.Timestamp,
                Value = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is null or DeviceMeasureTariff.All)?.Value ?? 0,
                ValueRate1 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T1)?.Value ?? null,
                ValueRate2 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T2)?.Value ?? null,
                ValueRate3 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T3)?.Value ?? null,
                ValueRate4 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T4)?.Value ?? null,
                ValueRate5 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T5)?.Value ?? null,
                ValueRate6 = dbItem.MeasureSamples.FirstOrDefault(x => x.Tariff is DeviceMeasureTariff.T6)?.Value ?? null,
            };

            rawData.Value = ApplyValueConversionIfNeeded(rawData.Value, dbItem.UnitOfMeasure, model);
            rawData.ValueRate1 = ApplyValueConversionIfNeeded(rawData.ValueRate1, dbItem.UnitOfMeasure, model);
            rawData.ValueRate2 = ApplyValueConversionIfNeeded(rawData.ValueRate2, dbItem.UnitOfMeasure, model);
            rawData.ValueRate3 = ApplyValueConversionIfNeeded(rawData.ValueRate3, dbItem.UnitOfMeasure, model);
            rawData.ValueRate4 = ApplyValueConversionIfNeeded(rawData.ValueRate4, dbItem.UnitOfMeasure, model);
            rawData.ValueRate5 = ApplyValueConversionIfNeeded(rawData.ValueRate5, dbItem.UnitOfMeasure, model);
            rawData.ValueRate6 = ApplyValueConversionIfNeeded(rawData.ValueRate6, dbItem.UnitOfMeasure, model);

            return rawData;
        }

        private static double ApplyValueConversionIfNeeded(double value, UnitMeasure um, IDeviceModel model)
        {
            return ApplyValueConversionIfNeededCore(value, um, model).Value;
        }

        private static double? ApplyValueConversionIfNeeded(double? value, UnitMeasure um, IDeviceModel model)
        {
            return ApplyValueConversionIfNeededCore(value, um, model);
        }

        private static double? ApplyValueConversionIfNeededCore(double? value, UnitMeasure um, IDeviceModel model)
        {
            double? convertedValue = value;

            switch (um)
            {
                case UnitMeasure.ccf:
                    {
                        if (model.Kind == DeviceModelKind.FiorentiniSsmIcon250Lte)
                        {
                            if (value.HasValue)
                                convertedValue = FiorentiniHelper.ConvertCcfToSMcVolumeForSSMIcon250Lte(value.Value);
                        }
                    }
                    break;

                case UnitMeasure.kW:
                case UnitMeasure.kWh:
                case UnitMeasure.kVAr:
                case UnitMeasure.kVArh:
                case UnitMeasure.kVAh:
                    {
                        if (value.HasValue)
                            convertedValue = value * 1000;
                    }
                    break;
            }
            ;

            return convertedValue;
        }

        public static MdmReadingType Map(DeviceMeasureSamplingKind item)
        {
            return item switch
            {
                DeviceMeasureSamplingKind.Instantaneous => MdmReadingType.Instantaneous,
                DeviceMeasureSamplingKind.Daily => MdmReadingType.Daily,
                DeviceMeasureSamplingKind.BillingPeriod => MdmReadingType.BillingPeriod,

                _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureSamplingKind)}.{item} to {nameof(MdmReadingType)}")
            };
        }

        public static MdmReadingMeasureType Map(DeviceMeasureKind kind, DeviceMeasureRepresentation representation)
        {
            /*TIA = Environment_Temperature,
                   --PMM = MaxFlow_Measured,
                   PNM = MinFlow_Measured,
                   --PMC = MaxFlow_Corrected,
                   PNC = MinFlow_Corrected,
                   --MFL = Flow_Measured,
                   VBM = Tot_VolumeBackflow_Measured*/

            if (representation == DeviceMeasureRepresentation.Index)
            {
                return kind switch
                {
                    DeviceMeasureKind.ImportedActiveEnergy => MdmReadingMeasureType.Tot_EnActive_Wit,
                    DeviceMeasureKind.ExportedActiveEnergy => MdmReadingMeasureType.Tot_EnActive_Exc,
                    DeviceMeasureKind.ImportedReactiveInductiveEnergy => MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                    DeviceMeasureKind.ImportedReactiveCapacitiveEnergy => MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                    DeviceMeasureKind.ExportedReactiveInductiveEnergy => MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                    DeviceMeasureKind.ExportedReactiveCapacitiveEnergy => MdmReadingMeasureType.Tot_CapReactiveEn_Exc,

                    DeviceMeasureKind.MeasuredVolume => MdmReadingMeasureType.Tot_Volume_Measured,
                    DeviceMeasureKind.CompensatedVolume => MdmReadingMeasureType.Tot_Volume_Corrected,
                    DeviceMeasureKind.MeasuredVolumeInError => MdmReadingMeasureType.Tot_VolumeInError_Measured,
                    DeviceMeasureKind.CompensatedVolumeInError => MdmReadingMeasureType.Tot_VolumeInError_Corrected,

                    DeviceMeasureKind.Pressure => MdmReadingMeasureType.InstantaneousPressure,
                    DeviceMeasureKind.Temperature => MdmReadingMeasureType.InstantaneousTemperature,

                    _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureKind)}.{kind} - {nameof(DeviceMeasureRepresentation)}.{representation} to {nameof(MdmReadingMeasureType)}")
                };
            }
            else if (representation == DeviceMeasureRepresentation.Max)
            {
                return kind switch
                {
                    DeviceMeasureKind.ImportedActivePower => MdmReadingMeasureType.PeakPower_Active_Wit,
                    DeviceMeasureKind.ExportedActivePower => MdmReadingMeasureType.PeakPower_Active_Exc,
                    DeviceMeasureKind.ImportedReactiveInductivePower => MdmReadingMeasureType.PeakPower_IndReactive_Wit,
                    DeviceMeasureKind.ImportedReactiveCapacitivePower => MdmReadingMeasureType.PeakPower_CapReactive_Wit,
                    DeviceMeasureKind.ExportedReactiveInductivePower => MdmReadingMeasureType.PeakPower_IndReactive_Exc,
                    DeviceMeasureKind.ExportedReactiveCapacitivePower => MdmReadingMeasureType.PeakPower_CapReactive_Exc,

                    _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureKind)}.{kind} - {nameof(DeviceMeasureRepresentation)}.{representation} to {nameof(MdmReadingMeasureType)}")
                };
            }
            else
            {
                throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureKind)}.{kind} - {nameof(DeviceMeasureRepresentation)}.{representation} to {nameof(MdmReadingMeasureType)}");
            }
        }

        public static MdmReadingValidity? MapToMdmReadingValidity(DeviceMeasureValidity item)
        {
            return item switch
            {
                DeviceMeasureValidity.Valid => MdmReadingValidity.Ok,
                DeviceMeasureValidity.Invalid => MdmReadingValidity.Invalid,
                DeviceMeasureValidity.OutOfRange => MdmReadingValidity.Invalid,
                DeviceMeasureValidity.Null => MdmReadingValidity.Null,

                DeviceMeasureValidity.SkipSavingForBug => MdmReadingValidity.Invalid,
                DeviceMeasureValidity.Outage => MdmReadingValidity.Invalid,

                _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureValidity)}.{item} to {nameof(MdmReadingValidity)}"),
            };
        }

        public static TammMobileDeviceEventRawDataV1 MapToTammMobileDeviceEvent(DbDeviceEventRawData dbItem, string companyId)
        {
            IDeviceModel model = KnownDeviceModels.Instance.Find(dbItem.ModelKind);

            var deviceEvent = new TammMobileDeviceEventRawDataV1
            {
                Id = Invariant($"{dbItem.Id}"),
                CompanyId = companyId,
                DeviceSerialNumber = dbItem.SerialNumber,
                RemoteReadingId = DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(dbItem.SerialNumber, dbItem.SupplyPointCode, model),
                SupplyPointCode = dbItem.SupplyPointCode,
                Service = model.Service,
                Timestamp = dbItem.Timestamp,
                Info = dbItem.DeviceEvent.Info,
                DeviceCommunicationDate = null,
                FurtherInfo = null,
            };

            return deviceEvent;
        }

        public static QuarterHourLoadProfileRawDataV1 MapToQuarterHour(DbDeviceTraceRawData dbItem)
        {
            IDeviceModel model = KnownDeviceModels.Instance.Find(dbItem.ModelKind);

            return new QuarterHourLoadProfileRawDataV1
            {
                ExternalId = Invariant($"{dbItem.Id}"),
                DeviceSerialNumber = dbItem.SerialNumber,
                RemoteReadingId = DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(dbItem.SerialNumber, dbItem.SupplyPointCode, model),
                Timestamp = dbItem.Timestamp,
                PhysicalQuantity = MapToQuarterHourType(dbItem.MeasureKind),
                Values = dbItem.MeasureSamples.Select(x => x.Value).ToArray(),
                Checks = dbItem.MeasureSamples.Select(x => MapToMdmLoadProfileValidityRawData(x.Validity)).ToArray(),
            };
        }

        public static TammMobileHourlyLoadProfileRawDataV1 MapToTammMobileHourly(DbDeviceTraceRawData dbItem, string companyId)
        {
            IDeviceModel model = KnownDeviceModels.Instance.Find(dbItem.ModelKind);

            return new TammMobileHourlyLoadProfileRawDataV1
            {
                ExternalId = Invariant($"{dbItem.Id}"),
                CompanyId = companyId,
                DeviceSerialNumber = dbItem.SerialNumber,
                RemoteReadingId = DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(dbItem.SerialNumber, dbItem.SupplyPointCode, model),
                SupplyPointCode = dbItem.SupplyPointCode,
                Service = model.Service,
                Timestamp = dbItem.Timestamp,
                PhysicalQuantity = MapToHourlyType(dbItem.MeasureKind),
                Values = dbItem.MeasureSamples.Select(x => x.Value).ToArray(),
                Checks = dbItem.MeasureSamples.Select(x => MapToMdmLoadProfileValidityRawData(x.Validity)).ToArray(),
            };
        }

        public static MdmQuarterHourLoadProfileMeasureType MapToQuarterHourType(DeviceMeasureKind item)
        {
            return item switch
            {
                DeviceMeasureKind.ImportedActiveEnergy => MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                DeviceMeasureKind.ExportedActiveEnergy => MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                DeviceMeasureKind.ImportedReactiveInductiveEnergy => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                DeviceMeasureKind.ImportedReactiveCapacitiveEnergy => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                DeviceMeasureKind.ExportedReactiveInductiveEnergy => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                DeviceMeasureKind.ExportedReactiveCapacitiveEnergy => MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,

                _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureKind)}.{item} to {nameof(MdmQuarterHourLoadProfileMeasureType)}")
            };
        }

        public static MdmHourlyLoadProfilePhysicalQuantity MapToHourlyType(DeviceMeasureKind item)
        {
            return item switch
            {
                DeviceMeasureKind.MeasuredFlow => MdmHourlyLoadProfilePhysicalQuantity.MeasuredFlow,
                DeviceMeasureKind.CompensatedFlow => MdmHourlyLoadProfilePhysicalQuantity.CompensatedFlow,
                DeviceMeasureKind.Pressure => MdmHourlyLoadProfilePhysicalQuantity.Pressure,
                DeviceMeasureKind.Temperature => MdmHourlyLoadProfilePhysicalQuantity.Temperature,

                _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureKind)}.{item} to {nameof(MdmHourlyLoadProfilePhysicalQuantity)}")
            };
        }

        public static MdmLoadProfileValidityRawData? MapToMdmLoadProfileValidityRawData(DeviceMeasureValidity item)
        {
            return item switch
            {
                DeviceMeasureValidity.Valid => MdmLoadProfileValidityRawData.Ok,
                DeviceMeasureValidity.Invalid => MdmLoadProfileValidityRawData.Invalid,
                DeviceMeasureValidity.OutOfRange => MdmLoadProfileValidityRawData.OutOfRange,
                DeviceMeasureValidity.Null => MdmLoadProfileValidityRawData.Null,

                DeviceMeasureValidity.SkipSavingForBug => MdmLoadProfileValidityRawData.Invalid,
                DeviceMeasureValidity.Outage => MdmLoadProfileValidityRawData.OutageLongerThan1Minute,

                _ => throw new System.InvalidOperationException($"Unable to map {nameof(DeviceMeasureValidity)}.{item} to {nameof(MdmLoadProfileValidityRawData)}"),
            };
        }

        public static string DeviceSerialNumberToMdmSerialNumber(string serialNumber, IDeviceModel model)
        {
            char[] normalizedSerialNumber = serialNumber.ToCharArray();

            if (model.Service == MdmServiceKind.Electric)
            {
                switch (model.Kind)
                {
                    case DeviceModelKind.ActarisSL7000:
                    case DeviceModelKind.IskraMT880:
                        if (serialNumber.Length > 8)
                        {
                            normalizedSerialNumber = normalizedSerialNumber.Skip(serialNumber.Length - 8).ToArray();
                        }
                        break;

                    case DeviceModelKind.IskraMT831:
                    case DeviceModelKind.IskraMT851:
                    case DeviceModelKind.IskraMT860:
                        break;

                    case DeviceModelKind.EmhLZQJ:
                        if (serialNumber.StartsWith(KnownDeviceModels.ManufacturerEmh))
                        {
                            normalizedSerialNumber = normalizedSerialNumber.Skip(3).ToArray();
                        }
                        break;

                    case DeviceModelKind.LandisGyrZmdDlms:
                    case DeviceModelKind.LandisGyrZmdIec:
                        if (serialNumber.StartsWith(KnownDeviceModels.ManufacturerLandisGyr))
                        {
                            normalizedSerialNumber = normalizedSerialNumber.Skip(3).ToArray();
                        }
                        break;
                }
            }

            string normalizedText = new string(normalizedSerialNumber);
            return normalizedText;
        }

        public static string DeviceSerialNumberOrSupplyPointCodeToRemoteReadingId(string serialNumber, string supplyPointCode, IDeviceModel model)
        {
            if (model == null)
                return null;

            if (model.Kind == DeviceModelKind.LandisGyrZmdDlms)
            {
                return serialNumber;
            }

            if (model.Protocol == TammMobileDeviceProtocolKind.Ctr)
            {
                return supplyPointCode.IfNullOrEmpty(() => serialNumber);
            }

            char[] normalizedSerialNumber = serialNumber.ToCharArray();

            if (model.Service == MdmServiceKind.Gas)
            {
                char? normalizedValue = null;

                switch (model.CommProfile)
                {
                    case CommunicationProfile.NBIoT:
                    case CommunicationProfile.RF:
                        normalizedValue = '*';
                        break;
                }

                if (normalizedValue is null)
                {
                    switch (model.Kind)
                    {
                        case DeviceModelKind.ZennerGsm:
                            normalizedValue = '*';
                            break;
                    }
                }

                if (normalizedValue is not null)
                    normalizedSerialNumber[3] = normalizedValue.Value;
            }
            else
            {
                switch (model.Kind)
                {
                    case DeviceModelKind.IskraMT880:
                        if (serialNumber.Length > 8)
                        {
                            normalizedSerialNumber = normalizedSerialNumber.Skip(serialNumber.Length - 8).ToArray();
                        }
                        break;

                    case DeviceModelKind.IskraMT831:
                    case DeviceModelKind.IskraMT851:
                    case DeviceModelKind.IskraMT860:
                        break;

                    case DeviceModelKind.EmhLZQJ:
                        if (serialNumber.StartsWith(KnownDeviceModels.ManufacturerEmh))
                        {
                            normalizedSerialNumber = normalizedSerialNumber.Skip(3).ToArray();
                        }
                        break;
                }
            }

            string normalizedText = new string(normalizedSerialNumber);
            return normalizedText;
        }

        public static string LandisGYRZMDSerialNumberToRemoteReadingIdWithLANDISGYR_IEC62056Protocol(string serialNumber)
        {
            if (serialNumber.StartsWith(KnownDeviceModels.ManufacturerLandisGyr))
            {
                char[] normalizedSerialNumber = serialNumber.ToCharArray();
                normalizedSerialNumber = normalizedSerialNumber.Skip(3).ToArray();
                string normalizedText = new string(normalizedSerialNumber);
                return normalizedText;
            }
            else
                return serialNumber;
        }
    }
}
