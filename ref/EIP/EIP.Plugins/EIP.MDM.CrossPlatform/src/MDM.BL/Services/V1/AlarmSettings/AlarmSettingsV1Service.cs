using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Query.V1;
namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings
{
    public partial class AlarmSettingsV1Service : MdmV1Service<IMdmUnitOfWork>, IAlarmSettingsV1Service
    {
        private const int Max_Value_Allowed_For_InvalidTrace = 96;
        private const int Max_Value_Allowed_For_InvalidTotalizer = 10;
        
        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();
        }

        public AlarmSettingsV1Service()
        {
        }

        public DeviceAlarmElectricSettingsV1 LoadDeviceAlarmElectricSettings(string companyId)
        {
            try
            {
                DeviceAlarmElectricSettingsV1 item = null;

                var val = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceAlarmElectricConfiguration);

                if (!val.IsNullOrWhiteSpace())
                    item = val.TryDeserializeJson<DeviceAlarmElectricSettingsV1>(UnitOfWork.Context);

                return item ?? new DeviceAlarmElectricSettingsV1();

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadDeviceAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var item = LoadDeviceAlarmElectricSettings(companyId);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceEventAlarmElectricSettingsV1 LoadDeviceEventAlarmElectricSettings(string companyId)
        {
            try
            {
                DeviceEventAlarmElectricSettingsV1 item = null;

                var val = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceEventAlarmElectricConfiguration);

                if (!val.IsNullOrWhiteSpace())
                    item = val.TryDeserializeJson<DeviceEventAlarmElectricSettingsV1>(UnitOfWork.Context);

                return item ?? new DeviceEventAlarmElectricSettingsV1();

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadDeviceEventAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var item = LoadDeviceEventAlarmElectricSettings(companyId);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MeasurementAlarmElectricSettingsV1 LoadMeasurementAlarmElectricSettings(string companyId)
        {
            try
            {
                MeasurementAlarmElectricSettingsV1 item = null;

                var val = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceMeasurementAlarmElectricConfiguration);

                if (!val.IsNullOrWhiteSpace())
                    item = val.TryDeserializeJson<MeasurementAlarmElectricSettingsV1>(UnitOfWork.Context);

                return item ?? new MeasurementAlarmElectricSettingsV1();

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadMeasurementAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var item = LoadMeasurementAlarmElectricSettings(companyId);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DeviceAlarmElectricSettingsV1> UpdateDeviceAlarmElectricSettingsForApi(string companyId, DeviceAlarmElectricSettingsV1 dto)
        {
            try
            {
                var updatedDto = UpdateDeviceAlarmElectricSettings(companyId, dto);
                var outcome = updatedDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceAlarmElectricSettingsV1 UpdateDeviceAlarmElectricSettings(string companyId, DeviceAlarmElectricSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, nameof(DeviceAlarmElectricSettingsV1));

                if (dto.Clock != null)
                {
                    if (dto.Clock.Misalignment?.IsEnabled == true)
                    {
                        if (!dto.Clock.Misalignment.SecThreshold.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Clock, MdmProperty.Misalignment, MdmProperty.SecThreshold);
                        }
                        if (!dto.Clock.Misalignment.Severity.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Clock, MdmProperty.Misalignment, MdmProperty.Severity);
                        }
                    }
                }

                if (dto.Communications != null)
                {
                    if (dto.Communications.DeviceCommunicationsStability?.IsEnabled == true)
                    {
                        if (!dto.Communications.DeviceCommunicationsStability.DaysThreshold.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.DeviceCommunicationsStability, MdmProperty.DaysThreshold);
                        }
                        if (!dto.Communications.DeviceCommunicationsStability.Severity.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.DeviceCommunicationsStability, MdmProperty.Severity);
                        }
                    }
                    if (dto.Communications.FailedDeviceCommunications?.IsEnabled == true)
                    {
                        if (!dto.Communications.FailedDeviceCommunications.CounterThreshold.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.FailedDeviceCommunications, MdmProperty.CounterThreshold);
                        }
                        if (!dto.Communications.FailedDeviceCommunications.Severity.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.FailedDeviceCommunications, MdmProperty.Severity);
                        }
                    }
                    if (dto.Communications.DeviceNeverCommunicating?.IsEnabled == true)
                    {
                        if (!dto.Communications.DeviceNeverCommunicating.Severity.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.DeviceNeverCommunicating, MdmProperty.Severity);
                        }
                    }
                    if (dto.Communications.MissingDeviceCommunications?.IsEnabled == true)
                    {
                        if (!dto.Communications.MissingDeviceCommunications.CounterThreshold.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.MissingDeviceCommunications, MdmProperty.CounterThreshold);
                        }
                        if (!dto.Communications.MissingDeviceCommunications.Severity.HasValue)
                        {
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Communications, MdmProperty.MissingDeviceCommunications, MdmProperty.Severity);
                        }
                    }
                }

                string value = dto.SerializeAsJson(UnitOfWork.Context);
                var swSettings = UnitOfWork.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceAlarmElectricConfiguration, value);

                if (swSettings == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(companyId));

                var updatedDto = LoadDeviceAlarmElectricSettings(companyId);
                return updatedDto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DeviceEventAlarmElectricSettingsV1> UpdateDeviceEventAlarmElectricSettingsForApi(string companyId, DeviceEventAlarmElectricSettingsV1 dto)
        {
            try
            {
                var updatedDto = UpdateDeviceEventAlarmElectricSettings(companyId, dto);
                var outcome = updatedDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceEventAlarmElectricSettingsV1 UpdateDeviceEventAlarmElectricSettings(string companyId, DeviceEventAlarmElectricSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, nameof(DeviceEventAlarmElectricSettingsV1));

                var groupedSettings = dto.Settings.GroupBy(tt => tt.Category).ToList();

                var categoryCount = groupedSettings.Where(tt => tt.Count() > 3).Count();

                if (categoryCount > 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Category);


                foreach (var groupedSetting in groupedSettings)
                {
                    foreach (var settings in groupedSetting)
                    {
                        if (settings.IsEnabled)
                        {
                            if (!settings.Severity.HasValue)
                            {
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Severity);
                            }
                            if (settings.Events.IsNullOrEmpty())
                            {
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Events);
                            }
                        }
                    }

                    foreach (var deviceEvent in groupedSetting.SelectMany(tt => tt.Events))
                    {
                        var eventCategory = deviceEvent.GetDeviceEventSettings()?.Category;
                        if (eventCategory.HasValue && eventCategory.Value != groupedSetting.Key)
                        {
                            string message = $"No match between event and category";
                            throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Events.ToKvp(eventCategory), MdmProperty.Category.ToKvp(groupedSetting.Key));
                        }
                    }

                    var severitys = groupedSetting.Select(tt => tt.Severity).GroupBy(tt => tt).Where(tt => tt.Count() > 1).ToList();
                    if (severitys.Count > 0)
                    {
                        string message = "It is not possible to set the same severity level in multiple configurations";
                        throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
                    }

                    var elements = groupedSetting.SelectMany(tt => tt.Events).ToList();
                    if (elements.GroupBy(tt => tt).Where(tt2 => tt2.Count() > 1).Count() > 0)
                    {
                        string message = "It is not possible to set the same event in multiple configurations";
                        throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
                    }
                }

                string value = dto.SerializeAsJson(UnitOfWork.Context);
                var swSettings = UnitOfWork.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceEventAlarmElectricConfiguration, value);

                if (swSettings == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(companyId));

                var updatedDto = LoadDeviceEventAlarmElectricSettings(companyId);
                return updatedDto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<MeasurementAlarmElectricSettingsV1> UpdateMeasurementAlarmElectricSettingsForApi(string companyId, MeasurementAlarmElectricSettingsV1 dto)
        {
            try
            {
                var updatedDto = UpdateMeasurementAlarmElectricSettings(companyId, dto);
                var outcome = updatedDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MeasurementAlarmElectricSettingsV1 UpdateMeasurementAlarmElectricSettings(string companyId, MeasurementAlarmElectricSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, nameof(MeasurementAlarmElectricSettingsV1));

                if (dto.Consumption == null)
                {
                    throw new TrnMissingParameterException(UnitOfWork.Resources, nameof(ConsumptionAlarmElectricSettingsV1));
                }
                if (dto.Consumption.AnomalousTrace?.ActiveEnergyExport?.IsEnabled == true)
                {
                    ValidateAnomalousTrace(dto.Consumption.AnomalousTrace?.ActiveEnergyExport, MdmProperty.ActiveEnergyExport);
                }
                if (dto.Consumption.AnomalousTrace?.ActiveEnergyImport?.IsEnabled == true)
                {
                    ValidateAnomalousTrace(dto.Consumption.AnomalousTrace?.ActiveEnergyImport, MdmProperty.ActiveEnergyImport);
                }


                if (dto.Consumption.InvalidTrace?.ActiveEnergyImport?.IsEnabled == true)
                {
                    ValidateInvalidSampleOrTraceAlarm(dto.Consumption.InvalidTrace?.ActiveEnergyImport, MdmProperty.InvalidTrace, MdmProperty.ActiveEnergyImport, Max_Value_Allowed_For_InvalidTrace);
                }
                if (dto.Consumption.InvalidTrace?.ActiveEnergyExport?.IsEnabled == true)
                {
                    ValidateInvalidSampleOrTraceAlarm(dto.Consumption.InvalidTrace?.ActiveEnergyExport, MdmProperty.InvalidTrace, MdmProperty.ActiveEnergyExport, Max_Value_Allowed_For_InvalidTrace);
                }


                if (dto.Consumption.InvalidTotalizer?.ActiveEnergyImport?.IsEnabled == true)
                {
                    ValidateInvalidSampleOrTraceAlarm(dto.Consumption.InvalidTotalizer?.ActiveEnergyImport, MdmProperty.InvalidTotalizer, MdmProperty.ActiveEnergyImport, Max_Value_Allowed_For_InvalidTotalizer);
                }
                if (dto.Consumption.InvalidTotalizer?.ActiveEnergyExport?.IsEnabled == true)
                {
                    ValidateInvalidSampleOrTraceAlarm(dto.Consumption.InvalidTotalizer?.ActiveEnergyExport, MdmProperty.InvalidTotalizer, MdmProperty.ActiveEnergyExport, Max_Value_Allowed_For_InvalidTotalizer);
                }

                if (dto.Consumption.DaysWithoutConsumption?.GmeDevice?.IsEnabled == true)
                {
                    ValidateDaysWithoutConsumptionAlarm(dto.Consumption.DaysWithoutConsumption?.GmeDevice, MdmProperty.DaysWithoutConsumption, MdmProperty.GmeDevice);
                }
                if (dto.Consumption.DaysWithoutConsumption?.MonoPhaseDevice?.IsEnabled == true)
                {
                    ValidateDaysWithoutConsumptionAlarm(dto.Consumption.DaysWithoutConsumption?.MonoPhaseDevice, MdmProperty.DaysWithoutConsumption, MdmProperty.MonoPhaseDevice);
                }
                if (dto.Consumption.DaysWithoutConsumption?.SemiDirectDevice?.IsEnabled == true)
                {
                    ValidateDaysWithoutConsumptionAlarm(dto.Consumption.DaysWithoutConsumption?.SemiDirectDevice, MdmProperty.DaysWithoutConsumption, MdmProperty.SemiDirectDevice);
                }
                if (dto.Consumption.DaysWithoutConsumption?.ThreePhaseDevice?.IsEnabled == true)
                {
                    ValidateDaysWithoutConsumptionAlarm(dto.Consumption.DaysWithoutConsumption?.ThreePhaseDevice, MdmProperty.DaysWithoutConsumption, MdmProperty.ThreePhaseDevice);
                }

                string value = dto.SerializeAsJson(UnitOfWork.Context);
                var swSettings = UnitOfWork.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForDeviceMeasurementAlarmElectricConfiguration, value);

                if (swSettings == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(companyId));

                var updatedDto = LoadMeasurementAlarmElectricSettings(companyId);
                return updatedDto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateAnomalousTrace(AnomalousSampleAlarmSettingsV1 data, string activeEnergyPropertyName)
        {
            if(data == null)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, MdmProperty.AnomalousTrace, activeEnergyPropertyName);
            }
            if (!data.CounterThreshold.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, MdmProperty.AnomalousTrace, activeEnergyPropertyName, MdmProperty.CounterThreshold);
            }
            if (data.CounterThreshold <= 0)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CounterThreshold.ToKvp(data.CounterThreshold));
            }
            if (!data.ValidSamplesCounterThresholdForAutoResolution.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, MdmProperty.AnomalousTrace, activeEnergyPropertyName, MdmProperty.ValidSamplesCounterThresholdForAutoResolution);
            }
            if (data.ValidSamplesCounterThresholdForAutoResolution <= 0)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ValidSamplesCounterThresholdForAutoResolution.ToKvp(data.ValidSamplesCounterThresholdForAutoResolution));
            }
            if (!data.Severity.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, MdmProperty.AnomalousTrace, activeEnergyPropertyName, MdmProperty.Severity);
            }
        }

        private void ValidateInvalidSampleOrTraceAlarm(InvalidSampleAlarmSettingsV1 data, string invalidTypePropertyName, string activeEnergyPropertyName, int maxValueAllowed)
        {
            if (data == null)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName);
            }
            if (!data.CounterThreshold.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName, MdmProperty.CounterThreshold);
            }
            if (data.CounterThreshold <= 0)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CounterThreshold.ToKvp(data.CounterThreshold));
            }
            if (!data.ValidSamplesCounterThresholdForAutoResolution.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName, MdmProperty.ValidSamplesCounterThresholdForAutoResolution);
            }
            if (data.ValidSamplesCounterThresholdForAutoResolution <= 0 || data.ValidSamplesCounterThresholdForAutoResolution > maxValueAllowed)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ValidSamplesCounterThresholdForAutoResolution.ToKvp(data.ValidSamplesCounterThresholdForAutoResolution));
            }
            if (!data.Severity.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName, MdmProperty.Severity);
            }
        }


        private void ValidateDaysWithoutConsumptionAlarm(DaysWithoutConsumptionAlarmSettingsV1 data, string invalidTypePropertyName, string activeEnergyPropertyName)
        {
            if (data == null)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName);
            }
            if (!data.DaysThreshold.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName, MdmProperty.CounterThreshold);
            }
            if (data.DaysThreshold <= 0)
            {
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DaysThreshold.ToKvp(data.DaysThreshold));
            }
            if (!data.Severity.HasValue)
            {
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Consumption, invalidTypePropertyName, activeEnergyPropertyName, MdmProperty.Severity);
            }
        }
    }
}