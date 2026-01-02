using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins
{
    public class HesPluginV1Service : MdmV1Service<IMdmUnitOfWork>, IHesPluginV1Service
    {
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly IEventTriggerRepository _repoEventTrigger;

        public HesPluginV1Service(IHesPluginV1Repository repoPlugins, IEventTriggerRepository repoEventTrigger)
        {
            _repoPlugins = repoPlugins;
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoPlugins.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public InternalHesPluginV1 LoadOrCompanyDefault(string deviceSerialNumber, string supplyPointCode, string remoteReadingId, string companyId)
        {
            try
            {
                InternalHesPluginV1 plugin = null;

                var pluginFilters = new InternalHesPluginV1Filters();

                if (!deviceSerialNumber.IsNullOrWhiteSpace())
                    pluginFilters.DeviceSerialNumber = new TrnStringArrayFilter(deviceSerialNumber);

                if (!supplyPointCode.IsNullOrWhiteSpace())
                    pluginFilters.SupplyPointCode = new TrnStringArrayFilter(supplyPointCode);

                if (!remoteReadingId.IsNullOrWhiteSpace())
                    pluginFilters.RemoteReadingId = new TrnStringArrayFilter(remoteReadingId);

                if (pluginFilters.DeviceSerialNumber.IsApplicable() || pluginFilters.SupplyPointCode.IsApplicable() || pluginFilters.RemoteReadingId.IsApplicable())
                {
                    plugin = _repoPlugins.Search(pluginFilters).FirstOrDefault();
                }

                if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                {
                    plugin = LoadCompanyDefault(companyId);
                    if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                        throw new TrnCriticalException(UnitOfWork.Resources, $"Could not retrieve plugin for: ( SupplyPointCode: {supplyPointCode}, DeviceSerialNumber: {deviceSerialNumber}, RemoteReadingId: {remoteReadingId}, CompanyId: {companyId} )", null, null);
                }

                return plugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 LoadOrCompanyDefault(string id, string companyId)
        {
            try
            {
                InternalHesPluginV1 plugin = null;

                if (!id.IsNullOrEmpty())
                    plugin = Load(id);

                if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                {
                    plugin = LoadCompanyDefault(companyId);
                    if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                        throw new TrnCriticalException(UnitOfWork.Resources, $"Could not retrieve plugin for: CompanyId: {companyId}", null, null);
                }

                return plugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 LoadByDeviceIdOrCompanyDefault(string deviceId, string companyId)
        {
            try
            {
                InternalHesPluginV1 plugin = null;

                if (!deviceId.IsNullOrEmpty())
                    plugin = LoadByDeviceId(deviceId);

                if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                {
                    plugin = LoadCompanyDefault(companyId);
                    if (plugin == null || plugin.Id.IsNullOrWhiteSpace())
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, $"Could not retrieve plugin for: CompanyId: {companyId}");
                }

                return plugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadByDeviceIdOrCompanyDefaultForApi(string deviceId, string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                var ihp = LoadByDeviceIdOrCompanyDefault(deviceId, companyId);
                var hesPlugin = ihp.ToHesPluginV1(UnitOfWork.Context);
                TrnDto dto = hesPlugin.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 LoadCompanyDefault(string companyId)
        {
            try
            {
                var defaultPlugin = _repoPlugins.SearchPrimaryCompanyPlugin(companyId);
                return defaultPlugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadByDeviceSerialNumberForApi(string deviceSerialNumber, TrnSearchSettingsV1 settings)
        {
            try
            {
                var ihp = LoadByDeviceSerialNumber(deviceSerialNumber);
                var hesPlugin = ihp.ToHesPluginV1(UnitOfWork.Context);
                TrnDto dto = hesPlugin.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalHesPluginV1 LoadByDeviceSerialNumber(string deviceSerialNumber)
        {
            try
            {
                if (deviceSerialNumber.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

                var item = _repoPlugins.Search(new InternalHesPluginV1Filters() { DeviceSerialNumber = new TrnStringArrayFilter(deviceSerialNumber) })?.FirstOrDefault();
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber.ToKvp(deviceSerialNumber));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, TrnProperty.Id);

                var item = _repoPlugins.Load(id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, TrnProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalHesPluginV1 LoadByDeviceId(string deviceId)
        {
            try
            {
                if (deviceId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, TrnProperty.Id);

                var item = _repoPlugins.LoadHesPluginForDevice(deviceId);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<HesPluginV1> items = Search(true, constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<HesPluginV1> items = Search(true, constraints, filters, settings);

                var wfmItems = new List<HesPluginMainInfoV1>();
                items.Each(x =>
                {
                    var mi = new HesPluginMainInfoV1();
                    mi.Acquire(x);
                    wfmItems.Add(mi);
                });

                TrnDtoCollection dtoItems = wfmItems.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalHesPluginV1> SearchForInternal(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(applyLoggedUserRules, constraints);

                ValidateSearchFilters(filters);

                var internalPluginV1Filters = new InternalHesPluginV1Filters()
                {
                    CompanyId = new TrnStringArrayFilter(constraints.CompanyId),
                    Id = filters.Id,
                    Description = filters.Description,
                    Kind = filters.Kind
                };

                List<InternalHesPluginV1> items = _repoPlugins.Search(internalPluginV1Filters);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<HesPluginV1> Search(bool applyLoggedUserRules, HesPluginV1Constraints constraints, HesPluginV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<HesPluginV1> result = new();

                List<InternalHesPluginV1> items = SearchForInternal(applyLoggedUserRules, constraints, filters, settings);

                if (!items.IsNullOrEmpty())
                    items.ForEach(item => result.Add(item.ToHesPluginV1(UnitOfWork.Context)));

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadCompanySettingsForApi(HesPluginV1Constraints constraints, TrnSearchSettingsV1 settings)
        {
            try
            {
                HesPluginCompanySettingsV1 item = LoadCompanySettings(constraints);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadDefaultCompanyHesPluginForApi(HesPluginV1Constraints constraints, TrnSearchSettingsV1 settings)
        {
            try
            {
                var ihesPlugin = UnitOfWork.Masterfiles.LoadDefaultCompanyHesPlugin(constraints.CompanyId);
                var dtoItem = ihesPlugin.ToHesPluginV1(UnitOfWork.Context);
                TrnDto dto = dtoItem.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private HesPluginCompanySettingsV1 LoadCompanySettings(HesPluginV1Constraints constraints)
        {
            try
            {
                ValidateSearchConstraints(true, constraints);

                var company = UnitOfWork.Framework.SearchCompanies(false, new CompanyV1Filters { CompanyId = new TrnStringArrayFilter(constraints.CompanyId) }, new TrnSearchSettingsV1()).FirstOrDefault();
                if (company == null || company.Id.IsNullOrWhiteSpace())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(constraints.CompanyId));

                var iplg = _repoPlugins.Search(new InternalHesPluginV1Filters() { CompanyId = new TrnStringArrayFilter(constraints.CompanyId) });
                var primaryHesPlugin = iplg.Where(x => x.IsPrimary).FirstOrDefault();
                var secondaryHesPlugin = iplg.Where(x => !x.IsPrimary).FirstOrDefault();

                var settings = new HesPluginCompanySettingsV1
                {
                    Company = company,
                    PrimaryHesPlugin = primaryHesPlugin?.ToHesPluginV1(UnitOfWork.Context),
                    IsPrimaryHesPluginEnabled = primaryHesPlugin != null,
                    SecondaryHesPlugin = secondaryHesPlugin?.ToHesPluginV1(UnitOfWork.Context),
                    IsSecondaryHesPluginEnabled = secondaryHesPlugin != null,
                };

                return settings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(bool applyLoggedUserRules, HesPluginV1Constraints constraints)
        {
            if (constraints.CompanyId.IsNullOrWhiteSpace())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(constraints.CompanyId));

            if (applyLoggedUserRules)
                UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(constraints.CompanyId);
        }

        public void ValidateSearchFilters(HesPluginV1Filters filters)
        {
            filters.Id?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.Kind?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal }, TrnFilterMode.Equal);
            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
        }

        public TrnDataOutcome<HesPluginCompanySettingsV1> UpdateForApi(HesPluginCompanySettingsV1 dto)
        {
            try
            {
                ValidateBaseIcomingData(dto);

                ValidateIcomingData(dto);

                var existingSettings = LoadCompanySettings(new HesPluginV1Constraints { CompanyId = dto.Company.Id });

                if (existingSettings == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.CompanyId.ToKvp(dto.Company.Id));

                ValidateBusinessRules(existingSettings, dto);

                HesPluginCompanySettingsV1 updatedSettings = null;

                Func<bool?, bool?, bool> mustDelete = (isExistingEnabled, isRequestedEnabled) =>
                {
                    return !isRequestedEnabled.IfNull(() => false) && isExistingEnabled.IfNull(() => false);
                };

                Func<bool?, bool?, bool> mustCreate = (isExistingEnabled, isRequestedEnabled) =>
                {
                    return isRequestedEnabled.IfNull(() => false) && !isExistingEnabled.IfNull(() => false);
                };

                Func<bool?, bool?, bool> mustUpdate = (isExistingEnabled, isRequestedEnabled) =>
                {
                    return isRequestedEnabled.IfNull(() => false) && isExistingEnabled.IfNull(() => false);
                };

                Func<string, string, string> encryptIfNeeded = (value, existingValue) =>
                {
                    if ((existingValue.IsNullOrEmpty() && !value.IsNullOrEmpty()) || (!existingValue.IsNullOrEmpty() && !value.IsNullOrEmpty() && existingValue != value))
                        return UnitOfWork.Encryptor.Encrypt(value);
                    else
                        return value;
                };

                UnitOfWork.Transactional(inTransaction =>
                {
                    var triggerSettingValue = UnitOfWork.Framework.LoadCompanySwSetting(dto.Company.Id, MdmSwSettingConstants.ParamCodeForTriggerManagementSettings);

                    bool hesProtocolTriggerEnabled = false;
                    if (!triggerSettingValue.IsNullOrWhiteSpace())
                    {
                        var triggerSettings = triggerSettingValue.TryDeserializeJson<TriggerManagementSettingsV1>(UnitOfWork.Context);
                        hesProtocolTriggerEnabled = triggerSettings?.EnabledTriggers?.Contains(MdmEventTriggerAction.TrnHesProtocolCodesUpdate) ?? false;
                    }

                    if (mustCreate(existingSettings.IsPrimaryHesPluginEnabled, dto.IsPrimaryHesPluginEnabled))
                    {
                        var ihp = new InternalHesPluginV1(existingSettings.Company.Id, dto.PrimaryHesPlugin, true);
                        ihp.ClientCertificatePassword = encryptIfNeeded(ihp.ClientCertificatePassword, null);
                        ihp.ServiceCertificatePassword = encryptIfNeeded(ihp.ServiceCertificatePassword, null);
                        ihp.QueueSystemPassword = encryptIfNeeded(ihp.QueueSystemPassword, null);

                        var createdPlugin = _repoPlugins.Create(ihp);

                        dto.PrimaryHesPlugin.Id = createdPlugin.Id;
                        CreateHesProtocolCodesUpdateTriggerIfNeeded(dto.PrimaryHesPlugin, hesProtocolTriggerEnabled);
                    }
                    else if (mustDelete(existingSettings.IsPrimaryHesPluginEnabled, dto.IsPrimaryHesPluginEnabled))
                    {
                        _repoPlugins.Delete(existingSettings.PrimaryHesPlugin.Id);
                    }
                    else if (mustUpdate(existingSettings.IsPrimaryHesPluginEnabled, dto.IsPrimaryHesPluginEnabled))
                    {
                        var ihp = new InternalHesPluginV1(existingSettings.Company.Id, dto.PrimaryHesPlugin, true);
                        ihp.ClientCertificatePassword = encryptIfNeeded(ihp.ClientCertificatePassword, existingSettings.PrimaryHesPlugin.ClientCertificatePassword);
                        ihp.ServiceCertificatePassword = encryptIfNeeded(ihp.ServiceCertificatePassword, existingSettings.PrimaryHesPlugin.ServiceCertificatePassword);
                        ihp.QueueSystemPassword = encryptIfNeeded(ihp.QueueSystemPassword, existingSettings.PrimaryHesPlugin.QueueSystemPassword);
                        _repoPlugins.Update(ihp);

                        CreateProtocolCodesUpdateTriggerIfNeeded(existingSettings.PrimaryHesPlugin, dto.PrimaryHesPlugin, hesProtocolTriggerEnabled);
                    }

                    if (mustCreate(existingSettings.IsSecondaryHesPluginEnabled, dto.IsSecondaryHesPluginEnabled))
                    {
                        var ihp = new InternalHesPluginV1(existingSettings.Company.Id, dto.SecondaryHesPlugin, false);
                        ihp.ClientCertificatePassword = encryptIfNeeded(ihp.ClientCertificatePassword, null);
                        ihp.ServiceCertificatePassword = encryptIfNeeded(ihp.ServiceCertificatePassword, null);
                        ihp.QueueSystemPassword = encryptIfNeeded(ihp.QueueSystemPassword, null);

                        var createdPlugin = _repoPlugins.Create(ihp);

                        dto.SecondaryHesPlugin.Id = createdPlugin.Id;
                        CreateHesProtocolCodesUpdateTriggerIfNeeded(dto.SecondaryHesPlugin, hesProtocolTriggerEnabled);
                    }
                    else if (mustDelete(existingSettings.IsSecondaryHesPluginEnabled, dto.IsSecondaryHesPluginEnabled))
                    {
                        _repoPlugins.Delete(existingSettings.SecondaryHesPlugin.Id);
                    }
                    else if (mustUpdate(existingSettings.IsSecondaryHesPluginEnabled, dto.IsSecondaryHesPluginEnabled))
                    {
                        var ihp = new InternalHesPluginV1(existingSettings.Company.Id, dto.SecondaryHesPlugin, false);
                        ihp.ClientCertificatePassword = encryptIfNeeded(ihp.ClientCertificatePassword, existingSettings.SecondaryHesPlugin.ClientCertificatePassword);
                        ihp.ServiceCertificatePassword = encryptIfNeeded(ihp.ServiceCertificatePassword, existingSettings.SecondaryHesPlugin.ServiceCertificatePassword);
                        ihp.QueueSystemPassword = encryptIfNeeded(ihp.QueueSystemPassword, existingSettings.SecondaryHesPlugin.QueueSystemPassword);

                        _repoPlugins.Update(ihp);

                        CreateProtocolCodesUpdateTriggerIfNeeded(existingSettings.SecondaryHesPlugin, dto.SecondaryHesPlugin, hesProtocolTriggerEnabled);
                    }

                    updatedSettings = LoadCompanySettings(new HesPluginV1Constraints { CompanyId = dto.Company.Id });
                });

                var outcome = updatedSettings.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateBaseIcomingData(HesPluginCompanySettingsV1 item)
        {
            if (item == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HesPluginCompanySettings);

            if (item.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (item.Company.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company, MdmProperty.Id);

            if (!item.IsPrimaryHesPluginEnabled.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.IsPrimaryHesPluginEnabled);

            if (!item.IsSecondaryHesPluginEnabled.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.IsSecondaryHesPluginEnabled);
        }

        private void ValidateIcomingData(HesPluginCompanySettingsV1 requestedSettings)
        {
            if (requestedSettings.IsPrimaryHesPluginEnabled.Value)
            {
                ValidateHesPlugin(requestedSettings.PrimaryHesPlugin, MdmProperty.PrimaryHesPlugin);
            }

            if (requestedSettings.IsSecondaryHesPluginEnabled.Value)
            {
                ValidateHesPlugin(requestedSettings.SecondaryHesPlugin, MdmProperty.SecondaryHesPlugin);
            }

            if (requestedSettings.IsPrimaryHesPluginEnabled.Value && requestedSettings.IsSecondaryHesPluginEnabled.Value)
            {
                bool IsAtlanticaEnabled = requestedSettings.PrimaryHesPlugin.Kind.Value == MdmHesPluginKind.Atlantica || requestedSettings.SecondaryHesPlugin.Kind.Value == MdmHesPluginKind.Atlantica;
                bool IsEnelTwoBeatEnabled = requestedSettings.PrimaryHesPlugin.Kind.Value == MdmHesPluginKind.EnelTwoBeat || requestedSettings.SecondaryHesPlugin.Kind.Value == MdmHesPluginKind.EnelTwoBeat;
                bool IsZeccaEnabled = requestedSettings.PrimaryHesPlugin.Kind.Value == MdmHesPluginKind.Zecca || requestedSettings.SecondaryHesPlugin.Kind.Value == MdmHesPluginKind.Zecca;
                bool IsIBMEnabled = requestedSettings.PrimaryHesPlugin.Kind.Value == MdmHesPluginKind.IBM || requestedSettings.SecondaryHesPlugin.Kind.Value == MdmHesPluginKind.IBM;

                var exclusiveKindsEnabled = 0;
                if (IsAtlanticaEnabled)
                    exclusiveKindsEnabled++;
                if (IsEnelTwoBeatEnabled)
                    exclusiveKindsEnabled++;
                if (IsZeccaEnabled)
                    exclusiveKindsEnabled++;
                if (IsIBMEnabled)
                    exclusiveKindsEnabled++;

                if (exclusiveKindsEnabled > 1)
                {
                    string errorMessage = "Cannot configure more than one HES type among Atlantica, Enel Two Beat, Zecca and IBM on the same Company";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, errorMessage, errorMessage, MdmProperty.Kind.ToKvp(MdmHesPluginKind.Atlantica), MdmProperty.Kind.ToKvp(MdmHesPluginKind.EnelTwoBeat), MdmProperty.Kind.ToKvp(MdmHesPluginKind.Zecca), MdmProperty.Kind.ToKvp(MdmHesPluginKind.IBM));
                }
            }
        }

        private void ValidateHesPlugin(HesPluginV1 hesPlugin, string additionalInformations)
        {
            if (hesPlugin == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, additionalInformations);

            if (hesPlugin.Description.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, additionalInformations, MdmProperty.Description);

            if (!hesPlugin.Kind.HasValue())
                throw new TrnMissingParameterException(UnitOfWork.Resources, additionalInformations, MdmProperty.Kind);

            var messageNotImplementedYet = "not implemented yet";

            if (hesPlugin.Kind.Value == MdmHesPluginKind.Terranova)
            {
                if (!hesPlugin.PrimaryAddressFeatures.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.PrimaryAddressFeatures.ToKvp(hesPlugin.PrimaryAddressFeatures));
                }

                if (!hesPlugin.SecondaryAddress.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.SecondaryAddress.ToKvp(hesPlugin.SecondaryAddress));
                }

                if (!hesPlugin.SecondaryAddressFeatures.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.SecondaryAddressFeatures.ToKvp(hesPlugin.SecondaryAddressFeatures));
                }

                if (!hesPlugin.ConnectionFactory.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ConnectionFactory.ToKvp(hesPlugin.ConnectionFactory));
                }

                if (hesPlugin.SecurityImplementationKind.HasDefinedValue() && hesPlugin.SecurityImplementationKind.Value != MdmHesMeterKeyClientSecurityImplementationKind.None)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.SecurityImplementationKind.ToKvp(hesPlugin.SecurityImplementationKind.Value));
                }

                if (!hesPlugin.AccessTokenUrl.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.AccessTokenUrl.ToKvp(hesPlugin.AccessTokenUrl));
                }

                if (!hesPlugin.AccessTokenUserId.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.AccessTokenUserId.ToKvp(hesPlugin.AccessTokenUserId));
                }

                if (!hesPlugin.ClientCertificatePassword.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ClientCertificatePassword.ToKvp(hesPlugin.ClientCertificatePassword));
                }

                if (!hesPlugin.ServiceCertificatePassword.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ServiceCertificatePassword.ToKvp(hesPlugin.SecondaryAddressFeatures));
                }

                if (hesPlugin.ClientCertificateRawContent != null)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ClientCertificateRawContent.ToKvp(hesPlugin.ClientCertificateRawContent));
                }

                if (hesPlugin.ServiceCertificateRawContent != null)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ServiceCertificateRawContent.ToKvp(hesPlugin.ServiceCertificateRawContent));
                }

                if (!hesPlugin.HesProtocolCodesEnabled.IsNullOrEmpty())
                {
                    // convert to upper case
                    hesPlugin.HesProtocolCodesEnabled = hesPlugin.HesProtocolCodesEnabled.Select(pc => pc.ToUpper());
                }
            }

            if (hesPlugin.Kind.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                if (hesPlugin.SecurityImplementationKind.HasDefinedValue() && hesPlugin.SecurityImplementationKind.Value == MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken)
                {
                    if (hesPlugin.AccessTokenUrl.IsNullOrEmpty())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, additionalInformations, MdmProperty.AccessTokenUrl);

                    if (hesPlugin.AccessTokenUserId.IsNullOrEmpty())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, additionalInformations, MdmProperty.AccessTokenUserId);
                }

                if (!hesPlugin.HesProtocolCodesEnabled.IsNullOrEmpty() && hesPlugin.HesProtocolCodesEnabled.ToList().Count > 0)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.HesProtocolCodesEnabled.ToKvp(hesPlugin.HesProtocolCodesEnabled));
                }
            }

            if (hesPlugin.Kind.Value == MdmHesPluginKind.Atlantica)
            {
                if (hesPlugin.SecurityImplementationKind.HasDefinedValue())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.SecurityImplementationKind.ToKvp(hesPlugin.SecurityImplementationKind.Value));
                }

                if (!hesPlugin.AccessTokenUrl.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.AccessTokenUrl.ToKvp(hesPlugin.AccessTokenUrl));
                }

                if (!hesPlugin.AccessTokenUserId.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.AccessTokenUserId.ToKvp(hesPlugin.AccessTokenUserId));
                }

                if (!hesPlugin.ClientCertificatePassword.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ClientCertificatePassword.ToKvp(hesPlugin.ClientCertificatePassword));
                }

                if (!hesPlugin.ServiceCertificatePassword.IsNullOrEmpty())
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ServiceCertificatePassword.ToKvp(hesPlugin.SecondaryAddressFeatures));
                }

                if (hesPlugin.ClientCertificateRawContent != null)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ClientCertificateRawContent.ToKvp(hesPlugin.ClientCertificateRawContent));
                }

                if (hesPlugin.ServiceCertificateRawContent != null)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.ServiceCertificateRawContent.ToKvp(hesPlugin.ServiceCertificateRawContent));
                }

                if (!hesPlugin.HesProtocolCodesEnabled.IsNullOrEmpty() && hesPlugin.HesProtocolCodesEnabled.ToList().Count > 0)
                {
                    throw new TrnWrongParameterException(UnitOfWork.Resources, additionalInformations, messageNotImplementedYet, MdmProperty.HesProtocolCodesEnabled.ToKvp(hesPlugin.HesProtocolCodesEnabled));
                }
            }
        }

        private void ValidateBusinessRules(HesPluginCompanySettingsV1 existingSettings, HesPluginCompanySettingsV1 requestedSettings)
        {
            var availableCompanies = UnitOfWork.Context.User.CompanyIdAvailableItems;

            if (availableCompanies.Count() == 0 || !availableCompanies.Contains(existingSettings.Company.Id))
            {
                var message = $"Configuration not accessible!";
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
            }

            if (!requestedSettings.IsPrimaryHesPluginEnabled.Value && requestedSettings.IsSecondaryHesPluginEnabled.Value)
            {
                var message = "The primary Hes plugin must be configured!";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.IsPrimaryHesPluginEnabled.ToKvp(requestedSettings.IsPrimaryHesPluginEnabled), MdmProperty.IsSecondaryHesPluginEnabled.ToKvp(requestedSettings.IsSecondaryHesPluginEnabled));
            }

            if (existingSettings.IsPrimaryHesPluginEnabled.IfNull(() => false))
            {
                if (requestedSettings.PrimaryHesPlugin.Id.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PrimaryHesPlugin, MdmProperty.Id);

                if (requestedSettings.PrimaryHesPlugin.Id != existingSettings.PrimaryHesPlugin.Id)
                {
                    var message = "Wrong primary Hes plugin Id!";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Id.ToKvp(requestedSettings.PrimaryHesPlugin.Id));
                }

                if (!requestedSettings.IsPrimaryHesPluginEnabled.Value)
                {
                    ValidateDeletion(existingSettings.PrimaryHesPlugin);
                }
            }

            if (existingSettings.IsSecondaryHesPluginEnabled.IfNull(() => false))
            {
                if (requestedSettings.PrimaryHesPlugin.Id.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SecondaryHesPlugin, MdmProperty.Id);

                if (requestedSettings.SecondaryHesPlugin.Id != existingSettings.SecondaryHesPlugin.Id)
                {
                    var message = "Wrong secondary Hes plugin Id!";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.Id.ToKvp(requestedSettings.SecondaryHesPlugin.Id));
                }

                if (!requestedSettings.IsSecondaryHesPluginEnabled.Value)
                {
                    ValidateDeletion(existingSettings.SecondaryHesPlugin);
                }
            }
        }

        private void ValidateDeletion(HesPluginV1 hesPlugin)
        {
            bool isLinkedToDevice = _repoPlugins.IsLinkedToDevices(hesPlugin.Id);

            if (isLinkedToDevice)
            {
                var message = $"The configuration \"{hesPlugin.Description}\" is connected to one or more devices!";
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
            }
        }

        /// <summary>
        /// Create a trigger to update the Hes protocol codes of the requested Terranova plugin, if some code has changed.
        /// </summary>
        /// <param name="existingHesPlugin"></param>
        /// <param name="requestedHesPlugin"></param>
        private void CreateProtocolCodesUpdateTriggerIfNeeded(HesPluginV1 existingHesPlugin, HesPluginV1 requestedHesPlugin, bool hesProtocolTriggerEnabled)
        {
            try
            {
                if (!hesProtocolTriggerEnabled)
                    return;

                if ((existingHesPlugin == null) || (requestedHesPlugin == null))
                    return;

                if ((existingHesPlugin.Kind.Value != MdmHesPluginKind.Terranova) || (requestedHesPlugin.Kind.Value != MdmHesPluginKind.Terranova))
                    return;

                var isTriggerRequired = false;
                var existingProtocolCodes = existingHesPlugin.HesProtocolCodesEnabled ?? new List<string>();
                var requestedProtocolCodes = requestedHesPlugin.HesProtocolCodesEnabled ?? new List<string>();

                if (existingProtocolCodes.Count() != requestedProtocolCodes.Count())
                {
                    isTriggerRequired = true;
                }
                else
                {
                    foreach (string existingProtocolCode in existingProtocolCodes)
                    {
                        if (!requestedProtocolCodes.Contains(existingProtocolCode))
                        {
                            isTriggerRequired = true;
                            break;
                        }
                    }
                }

                if (isTriggerRequired)
                {
                    var protocolCodesConfiguration = new InternalHesConfigurationTriggerInfo()
                    {
                        Id = requestedHesPlugin.Id,
                        Kind = requestedHesPlugin.Kind?.Value ?? MdmHesPluginKind.Terranova,
                        OldHesProtocolCodesEnabled = existingProtocolCodes,
                        HesProtocolCodesEnabled = requestedProtocolCodes,
                    };

                    CreateHesProtocolCodesUpdateTrigger(existingHesPlugin.Id, protocolCodesConfiguration);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot check and create the trigger to update the protocol codes list of plugin {requestedHesPlugin.Id}");
                throw;
            }
        }

        /// <summary>
        /// Create a trigger to update the Hes protocol codes of the requested Terranova plugin, if some protocol is specified.
        /// </summary>
        /// <param name="requestedHesPlugin"></param>
        private void CreateHesProtocolCodesUpdateTriggerIfNeeded(HesPluginV1 requestedHesPlugin, bool hesProtocolTriggerEnabled)
        {
            try
            {
                if (!hesProtocolTriggerEnabled)
                    return;

                if (requestedHesPlugin == null)
                    return;

                if (requestedHesPlugin.Kind.Value != MdmHesPluginKind.Terranova)
                    return;

                if (requestedHesPlugin.HesProtocolCodesEnabled.IsNullOrEmpty())
                    return;

                var existingProtocolCodes = new List<string>();
                var requestedProtocolCodes = requestedHesPlugin.HesProtocolCodesEnabled;

                var hesConfiguration = new InternalHesConfigurationTriggerInfo()
                {
                    Id = requestedHesPlugin.Id,
                    Kind = requestedHesPlugin.Kind?.Value ?? MdmHesPluginKind.Terranova,
                    OldHesProtocolCodesEnabled = existingProtocolCodes,
                    HesProtocolCodesEnabled = requestedProtocolCodes,
                };

                CreateHesProtocolCodesUpdateTrigger(requestedHesPlugin.Id, hesConfiguration);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot check and create the trigger to notify the protocol codes list of plugin {requestedHesPlugin.Id}");
                throw;
            }
        }

        private void CreateHesProtocolCodesUpdateTrigger(string hesPluginId, InternalHesConfigurationTriggerInfo hesConfiguration)
        {
            try
            {
                var triggerType = MdmEventTriggerType.HesConfiguration;
                var triggerAction = MdmEventTriggerAction.TrnHesProtocolCodesUpdate;

                var eventTrigger = new EventTriggerForCreationV1()
                {
                    SourceId = hesPluginId,
                    Type = triggerType,
                    Action = triggerAction,
                    AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(hesConfiguration, UnitOfWork.Context)
                };

                _repoEventTrigger.CreateForDataSet(new List<EventTriggerForCreationV1>() { eventTrigger });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Cannot create the trigger to update the protocol codes list");
                throw;
            }
        }
    }
}