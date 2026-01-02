using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration
{
    public class MdmSettingV1Service : MdmV1Service<IMdmUnitOfWork>, IMdmSettingV1Service
    {
        private readonly IMdmSettingV1Repository _repo;

        public MdmSettingV1Service(IMdmSettingV1Repository repo)
        {
            _repo = repo;
        }

        public MdmSettingV1 Create(MdmSettingV1 item)
        {
            return _repo.Create(item);
        }

        public MdmSettingV1 Load(string param, string hostId)
        {
            return _repo.Load(param, hostId);
        }

        public T GetConfigurationByHostIdOrDefault<T>(string param, string hostId)
        {
            var configurationDb = Load(param, hostId);

            if (configurationDb != null && !string.IsNullOrWhiteSpace(configurationDb.Configuration))
            {
                try
                {
                    return configurationDb.Configuration.DeserializeJson<T>(UnitOfWork.Context);
                }
                catch (Exception)
                {
                    UnitOfWork.Logger.WriteError("Error on Deserialize Json config");
                }
            }
            configurationDb = Load(param, MdmConstants.AllHostsId);

            if (configurationDb != null && !string.IsNullOrWhiteSpace(configurationDb.Configuration))
            {
                try
                {
                    return configurationDb.Configuration.DeserializeJson<T>(UnitOfWork.Context);
                }
                catch (Exception)
                {
                    UnitOfWork.Logger.WriteError("Error on Deserialize Json config");
                }
            }
            return "{}".DeserializeJson<T>(UnitOfWork.Context);
        }

        public Dictionary<string, string> GetConfigurationByHostIdOrDefault(string param, string hostId)
        {
            var configurationDb = Load(param, hostId);

            if (configurationDb != null && !string.IsNullOrWhiteSpace(configurationDb.Configuration))
            {
                try
                {
                    return configurationDb.Configuration.DeserializeJson<Dictionary<string, string>>(UnitOfWork.Context);
                }
                catch (Exception)
                {
                    UnitOfWork.Logger.WriteError("Error on Deserialize Json config");
                }
            }
            configurationDb = Load(param, MdmConstants.AllHostsId);

            if (configurationDb != null && !string.IsNullOrWhiteSpace(configurationDb.Configuration))
            {
                try
                {
                    return configurationDb.Configuration.DeserializeJson<Dictionary<string, string>>(UnitOfWork.Context);
                }
                catch (Exception)
                {
                    UnitOfWork.Logger.WriteError("Error on Deserialize Json config");
                }
            }
            return new Dictionary<string, string>();
        }

        public List<MdmSettingV1> Search(string param)
        {
            return _repo.Search(param);
        }

        public EipAuthenticationConfigurationV1 LoadEipAuthenticationParameters(bool decryptPassword)
        {
            EipAuthenticationConfigurationV1 result = null;
            MdmSettingV1 serviceItem = null;

            serviceItem = Load(MdmSwSettingConstants.ParamCodeForEipAuthentication, MdmConstants.AllHostsId);
            if (serviceItem?.Configuration != null)
            {
                result = serviceItem.Configuration.DeserializeJson<EipAuthenticationConfigurationV1>(UnitOfWork.Context);
            }
            if (result != null && result.IsPasswordEncrypted && decryptPassword)
            {
                result.Password = UnitOfWork.Encryptor.Decrypt(result.Password);
                result.IsPasswordEncrypted = false;
            }

            return result;
        }

        public void SaveEipAuthenticationParameters(EipAuthenticationConfigurationV1 authConfiguration)
        {
            if (authConfiguration == null)
                throw new TrnMissingParameterException(UnitOfWork.Context.Resources, MdmProperty.AuthInfo);

            EipAuthenticationConfigurationV1 encrAuthConfig = authConfiguration;
            if (!authConfiguration.IsPasswordEncrypted)
            {
                encrAuthConfig = authConfiguration.Acquire();
                encrAuthConfig.Password = UnitOfWork.Encryptor.Encrypt(authConfiguration.Password);
                encrAuthConfig.IsPasswordEncrypted = true;
            }

            var settings = new MdmSettingV1()
            {
                Param = MdmSwSettingConstants.ParamCodeForEipAuthentication,
                Configuration = encrAuthConfig.SerializeAsJson(UnitOfWork.Context),
                HostId = MdmConstants.AllHostsId
            };
            Create(settings);
        }

        public MdmMetricsSettings LoadMetricsSettings(string hostId)
        {
            MdmMetricsSettings metricSettings = null;
            MdmSettingV1 mdmSetting;

            try
            {
                mdmSetting = Load(MdmSwSettingConstants.ParamCodeForMetricsSettings, hostId);

                if (mdmSetting?.Configuration != null)
                {
                    try
                    {
                        metricSettings = mdmSetting.Configuration.DeserializeJson<MdmMetricsSettings>(UnitOfWork.Context);
                        metricSettings.HostId = hostId;
                    }
                    catch
                    {
                        UnitOfWork.Logger.WriteError($"Error deserializing Metrics Json configuration for host {hostId}", MetricsLogTags.LoadSettings);
                    }
                }

                if (metricSettings == null)
                {
                    mdmSetting = Load(MdmSwSettingConstants.ParamCodeForMetricsSettings, MdmConstants.AllHostsId);
                    if (mdmSetting?.Configuration != null)
                    {
                        try
                        {
                            metricSettings = mdmSetting.Configuration.DeserializeJson<MdmMetricsSettings>(UnitOfWork.Context);
                            metricSettings.HostId = MdmConstants.AllHostsId;
                        }
                        catch
                        {
                            UnitOfWork.Logger.WriteError($"Error deserializing Metrics Json configuration for host {MdmConstants.AllHostsId}", MetricsLogTags.LoadSettings);
                        }
                    }
                }

                if (metricSettings != null)
                {
                    metricSettings.ServiceName = MdmConstants.MetricsMdmServiceName;
                    metricSettings.ServiceVersion = MdmConstants.MetricsMdmServiceVersion1;
                    metricSettings.StartValidityDate = mdmSetting.StartValidityDate;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, MetricsLogTags.LoadSettings);
                metricSettings = null;
            }

            return metricSettings;
        }

        public void ReloadMetricsSettingsIfNeeded(string hostId)
        {
            try
            {
                var savedSettings = LoadMetricsSettings(hostId);

                var currentSettings = UnitOfWork.Metrics.Settings;

                if
                (
                    (savedSettings == null && currentSettings.IsValid)
                    || (savedSettings != null && savedSettings.IsValid && !currentSettings.IsValid)
                    || (savedSettings?.StartValidityDate.PackDateTimeyyyyMMddHHmmss() != currentSettings.StartValidityDate.PackDateTimeyyyyMMddHHmmss())
                )
                {
                    UnitOfWork.Context.MetricsFactory.ForceReload();
                    UnitOfWork.Logger.WriteInfo("Metrics Reloaded", MetricsLogTags.ReloadSettings);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, MetricsLogTags.ReloadSettings);
            }
        }

        public void SaveMetricsSettings(MdmMetricsSettings metricsSettings, string hostId)
        {
            try
            {
                if (metricsSettings == null)
                    throw new TrnMissingParameterException(UnitOfWork.Context.Resources, MdmProperty.MetricsSettings);

                var mdmSetting = new MdmSettingV1()
                {
                    Param = MdmSwSettingConstants.ParamCodeForMetricsSettings,
                    Configuration = metricsSettings.SerializeAsJson(UnitOfWork.Context),
                    HostId = hostId
                };

                Create(mdmSetting);

                UnitOfWork.Logger.WriteInfo("Metrics settings saved", MetricsLogTags.SaveSettings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, MetricsLogTags.SaveSettings);
                throw;
            }
        }

        public List<string> GetCustomMetricsConfigurationServers()
        {
            return _repo.LoadCustomConfigurationServers(MdmSwSettingConstants.ParamCodeForMetricsSettings);
        }

        public void InvalidateMetricsSettings(string hostId)
        {
            try
            {
                _repo.InvalidateConfiguration(MdmSwSettingConstants.ParamCodeForMetricsSettings, hostId);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, TracesLogTags.SaveSettings);
            }
        }

        public MdmTracesSettings LoadTracesSettings(string hostId)
        {
            var traceSettings = TryLoadTracesSettings(hostId)?.TracesSettings;
            return traceSettings;
        }

        public InternalMdmTracesSettingsOutcomeV1 TryLoadTracesSettings(string hostId)
        {
            bool outcome;
            bool outcomeIsFalseForGenericError = false;
            bool outcomeIsFalseForDeserializeErrorByHostId = false;
            bool outcomeIsFalseForDeserializeErrorByAllHostsId = false;
            MdmSettingV1 mdmSetting = null;
            MdmTracesSettings traceSettings = null;

            try
            {
                mdmSetting = Load(MdmSwSettingConstants.ParamCodeForTracesSettings, hostId);

                if (mdmSetting?.Configuration != null)
                {
                    try
                    {
                        traceSettings = mdmSetting.Configuration.DeserializeJson<MdmTracesSettings>(UnitOfWork.Context);
                        traceSettings.HostId = hostId;
                    }
                    catch
                    {
                        outcomeIsFalseForDeserializeErrorByHostId = true;
                        UnitOfWork.Logger.WriteError($"Error deserializing Traces Json configuration for host {hostId}", TracesLogTags.LoadSettings);
                    }
                }

                if (traceSettings == null)
                {
                    mdmSetting = Load(MdmSwSettingConstants.ParamCodeForTracesSettings, MdmConstants.AllHostsId);
                    if (mdmSetting?.Configuration != null)
                    {
                        try
                        {
                            traceSettings = mdmSetting.Configuration.DeserializeJson<MdmTracesSettings>(UnitOfWork.Context);
                            traceSettings.HostId = MdmConstants.AllHostsId;
                        }
                        catch
                        {
                            outcomeIsFalseForDeserializeErrorByAllHostsId = true;
                            UnitOfWork.Logger.WriteError($"Error deserializing Traces Json configuration for host {MdmConstants.AllHostsId}", TracesLogTags.LoadSettings);
                        }
                    }
                }

                if (traceSettings != null)
                {
                    traceSettings.ServiceName = MdmConstants.TracesMdmServiceName;
                    traceSettings.ServiceVersion = MdmConstants.TracesMdmServiceVersion1;
                    traceSettings.StartValidityDate = mdmSetting.StartValidityDate;
                }

                outcome = !outcomeIsFalseForGenericError && !outcomeIsFalseForDeserializeErrorByHostId && !outcomeIsFalseForDeserializeErrorByAllHostsId;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, TracesLogTags.LoadSettings);
                outcome = false;
                traceSettings = null;
                outcomeIsFalseForGenericError = true;
            }

            var tracesSettingsOutcome = new InternalMdmTracesSettingsOutcomeV1()
            {
                Outcome = outcome,
                OutcomeIsFalseForGenericError = outcomeIsFalseForGenericError,
                OutcomeIsFalseForDeserializeError = outcomeIsFalseForDeserializeErrorByHostId && outcomeIsFalseForDeserializeErrorByAllHostsId,
                MdmSetting = mdmSetting,
                TracesSettings = traceSettings,
            };
            return tracesSettingsOutcome;
        }

        public void ReloadTracesSettingsIfNeeded(string hostId)
        {
            try
            {
                var savedSettings = LoadTracesSettings(hostId);

                var currentSettings = UnitOfWork.Traces.Settings;

                if
                (
                    (savedSettings == null && currentSettings.IsValid)
                    || (savedSettings != null && savedSettings.IsValid && !currentSettings.IsValid)
                    || (savedSettings?.StartValidityDate.PackDateTimeyyyyMMddHHmmss() != currentSettings.StartValidityDate.PackDateTimeyyyyMMddHHmmss())
                )
                {
                    UnitOfWork.Context.TracesFactory.ForceReload();
                    UnitOfWork.Logger.WriteInfo("Traces Reloaded", TracesLogTags.ReloadSettings);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, TracesLogTags.ReloadSettings);
            }
        }

        public void SaveTracesSettings(MdmTracesSettings tracesSettings, string hostId, bool disableSavedConfiguration = false)
        {
            try
            {
                if (!disableSavedConfiguration && tracesSettings == null)
                    throw new TrnMissingParameterException(UnitOfWork.Context.Resources, MdmProperty.TracesSettings);

                string emptySetting = string.Empty;

                var mdmSetting = new MdmSettingV1()
                {
                    Param = MdmSwSettingConstants.ParamCodeForTracesSettings,
                    Configuration = disableSavedConfiguration ? emptySetting : tracesSettings.SerializeAsJson(UnitOfWork.Context),
                    HostId = hostId
                };

                Create(mdmSetting);

                UnitOfWork.Logger.WriteInfo("Traces settings saved", TracesLogTags.SaveSettings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, TracesLogTags.SaveSettings);
                throw;
            }
        }

        public MdmHealthSettings LoadHealthSettings(string hostId)
        {
            var healthSettings = TryLoadHealthSettings(hostId)?.HealthSettings;
            return healthSettings;
        }

        public InternalMdmHealthSettings TryLoadHealthSettings(string hostId)
        {
            // Health configuration is an aggregation values taken from different parameters
            // The start validity date refers to the last validity of the aggregated parameters
            var loadedSettings = new InternalMdmHealthSettings()
            {
                MdmSetting = new MdmSettingV1()
                {
                    HostId = hostId,
                    Param = null, // not applicable
                    Configuration = null, // not applicable
                    StartValidityDate = DateTime.MinValue,
                },
                HealthSettings = new MdmHealthSettings()
                {
                    HostId = hostId,
                    ServiceName = MdmConstants.HealthMdmServiceName,
                    ServiceVersion = MdmConstants.HealthMdmServiceVersion1,
                    StartValidityDate = DateTime.MinValue,
                    TaskDelayThresholdDeltaSec = MdmHealthSettings.DefaultTaskDelayThresholdDeltaSec,
                },
            };

            TryLoadVirtualServiceHealthSettings<TelemanagementVirtualServiceConfiguration>(
                hostId, VirtualServicesKeys.TelemanagementVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.WorkOrdersValidateAndProcessIncomingRequests.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.WorkOrdersValidationTaskName, config.WorkOrdersValidateAndProcessIncomingRequests.Delay.Value);

                    if (config.CommandsProcessStandAloneCommands.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ProcessStandaloneCommandsTaskName, config.CommandsProcessStandAloneCommands.Delay.Value);
                });

            TryLoadVirtualServiceHealthSettings<MeasurementsVirtualServiceConfiguration>(
                hostId, VirtualServicesKeys.MeasurementsVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.PerformPrevalidationReadingElaborated.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ReadingPrevalidationTaskName, config.PerformPrevalidationReadingElaborated.Delay.Value);

                    if (config.QuarterHourLoadProfilesPrevalidation.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.LoadProfilePrevalidationTaskName, config.QuarterHourLoadProfilesPrevalidation.Delay.Value);
                });

            TryLoadVirtualServiceHealthSettings<RetiEnergiaVirtualServiceConfiguration>(
                hostId, VirtualServicesKeys.RetiEnergiaVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.NotifyStandAloneCommandsOutcomeToErp.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.NotifyStandaloneCommandsOutcomeTaskName, config.NotifyStandAloneCommandsOutcomeToErp.Delay.Value);

                    if (config.WorkOrdersNotifyOutcomeToErp.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.NotifyStandardWorkOrderOutcomeTaskName, config.WorkOrdersNotifyOutcomeToErp.Delay.Value);

                    if (config.DataExportSendQuarterHourLoadProfileToErp.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMDMMTaskName, config.DataExportSendQuarterHourLoadProfileToErp.Delay.Value);
                });

            TryLoadVirtualServiceHealthSettings<McdmIntegrationVirtualServiceConfiguration>(
                hostId, VirtualServicesKeys.McdmIntegrationVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.SendQuarterlyHourLoadProfiles.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendQuarterHourLoadProfileToMCDMTaskName, config.SendQuarterlyHourLoadProfiles.Delay.Value);

                    if (config.SendToValidationAndReconstructionModule.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendReadingsToMCDMTaskName, config.SendToValidationAndReconstructionModule.Delay.Value);
                });

            // EnelTB virtual service cannot be configured
            loadedSettings.HealthSettings.ExecutionSettings.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendToJMSEnelTBTaskName, EnelTwoBeatQueuesV1UnitOfWork.HealthMaxSec);
            loadedSettings.HealthSettings.ExecutionSettings.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ReceiveFromJMSEnelTBTaskName, EnelTwoBeatQueuesV1UnitOfWork.HealthMaxSec);

            // Atlantica virtual service cannot be configured
            loadedSettings.HealthSettings.ExecutionSettings.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendToJMSAtlanticaTaskName, AtlanticaQueuesV1UnitOfWork.HealthMaxSec);
            loadedSettings.HealthSettings.ExecutionSettings.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ReceiveFromJMSAtlanticaTaskName, AtlanticaQueuesV1UnitOfWork.HealthMaxSec);

            TryLoadVirtualServiceHealthSettings<QueueVirtualServiceConfiguration>(
                hostId, QueueVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.QueueProcessing.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendToZeccaTaskName, config.QueueProcessing.Delay.Value);

                    if (config.QueueProcessing.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ReceiveFromZeccaTaskName, config.QueueProcessing.Delay.Value);
                });

            TryLoadVirtualServiceHealthSettings<QueueVirtualServiceConfiguration>(
                hostId, QueueVirtualServiceConfiguration.ServiceName, loadedSettings,
                (config, executionSetting) => {
                    if (config.QueueProcessing.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.SendToIBMTaskName, config.QueueProcessing.Delay.Value);

                    if (config.QueueProcessing.Delay.HasValue)
                        executionSetting.TryUpdateTaskDelayIfExists(MdmHealthTaskExecutionKeys.ReceiveFromIBMTaskName, config.QueueProcessing.Delay.Value);
                });

            return loadedSettings;
        }

        private void TryLoadVirtualServiceHealthSettings<TConfiguration>(string hostId, string configParamName, InternalMdmHealthSettings loadedSettings, Action<TConfiguration, MdmHealthExecutionSettings> applyConfiguration)
            where TConfiguration : IVirtualServiceConfiguration
        {
            if (loadedSettings?.MdmSetting == null || loadedSettings?.HealthSettings == null)
                return;

            MdmSettingV1 mdmSetting = null;

            try
            {
                mdmSetting = Load(configParamName, hostId);

                if (mdmSetting?.Configuration == null && hostId != MdmConstants.AllHostsId)
                    mdmSetting = Load(configParamName, MdmConstants.AllHostsId);

                if (mdmSetting != null)
                {
                    if (mdmSetting?.StartValidityDate != null &&
                        mdmSetting.StartValidityDate > loadedSettings.MdmSetting.StartValidityDate)
                    {
                        loadedSettings.MdmSetting.StartValidityDate = mdmSetting.StartValidityDate;
                        loadedSettings.HealthSettings.StartValidityDate = mdmSetting.StartValidityDate;
                    }

                    var virtualServiceConfig = LoadVirtualServiceConfiguration<TConfiguration>(configParamName);

                    applyConfiguration(virtualServiceConfig, loadedSettings.HealthSettings.ExecutionSettings);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, HealthLogTags.LoadSettings);
            }
        }

        private TConfiguration LoadVirtualServiceConfiguration<TConfiguration>(string serviceName)
            where TConfiguration : IVirtualServiceConfiguration
        {
            var configuration = UnitOfWork.Framework.GetVirtualServiceConfigurationByHostIdOrDefault<TConfiguration>(serviceName, UnitOfWork.Context.Application.Settings.HostId);

            var defaultConfiguration = configuration.GetDefault();

            UtilsService.SetDefaultValue(configuration, defaultConfiguration);

            return configuration;
        }

        public void ReloadHealthSettingsIfNeeded(string hostId)
        {
            try
            {
                var savedSettings = LoadHealthSettings(hostId);

                var currentSettings = UnitOfWork.Health.Settings;

                if
                (
                    (savedSettings == null && currentSettings.IsValid)
                    || (savedSettings != null && savedSettings.IsValid && !currentSettings.IsValid)
                    || (savedSettings?.StartValidityDate.PackDateTimeyyyyMMddHHmmss() != currentSettings.StartValidityDate.PackDateTimeyyyyMMddHHmmss())
                )
                {
                    UnitOfWork.Context.HealthFactory.ForceReload();
                    UnitOfWork.Logger.WriteInfo("Forcing Health Reload", HealthLogTags.ReloadSettings);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, HealthLogTags.ReloadSettings);
            }
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        List<HealthItemVirtualService> IMdmSettingV1Service.SearchActiveVirtualServiceConfiguration(string virtualServiceName)
        {
            return _repo.SearchActiveVirtualServiceConfiguration(virtualServiceName);
        }

        void IMdmSettingV1Service.SaveActiveVirtualServiceConfiguration(HealthItemVirtualService param)
        {
            _repo.SaveActiveVirtualServiceConfiguration(param);
        }
        public void RemoveTaskVirtualServiceConfiguration(string virtualServiceName, string taskName)
        {
            _repo.RemoveTaskVirtualServiceConfiguration(virtualServiceName, taskName);
        }
        public void RemoveTaskVirtualServiceConfiguration(string virtualServiceName)
        {
            RemoveTaskVirtualServiceConfiguration(virtualServiceName, null);
        }

        public List<string> GetCustomVirtualServiceConfigurationServers(string virtualServiceName)
        {
            return _repo.LoadCustomConfigurationServers(virtualServiceName);
        }
    }
}