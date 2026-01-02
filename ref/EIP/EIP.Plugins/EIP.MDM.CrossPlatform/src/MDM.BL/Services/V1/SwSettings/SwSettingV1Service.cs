using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings
{
    public class SwSettingV1Service : MdmV1Service<IMdmUnitOfWork>, ISwSettingV1Service
    {
        private readonly ISwSettingV1Repository _repoSwSetting;

        public SwSettingV1Service(ISwSettingV1Repository repoSwSetting)
        {
            _repoSwSetting = repoSwSetting;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwSetting.Use(UnitOfWork);
        }

        public SwSettingV1 Load(string id)
        {
            return _repoSwSetting.Load(id);
        }

        public List<SwSettingV1> SearchByParam(string companyId, string param)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (param.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Param);

                List<SwSettingV1> items = _repoSwSetting.SearchByParams(companyId, param);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 CreateOrUpdate(string companyId, string param, string value)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (param.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Param);

                SwSettingV1 updatedItem = null;

                SwSettingV1 item = new SwSettingV1()
                {
                    Company = new CompanyMainInfoV1()
                    {
                        Id = companyId
                    },
                    Key = param,
                    Value = value
                };

                updatedItem = _repoSwSetting.CreateOrUpdate(item);
                return updatedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<SwSettingBaseInfoV1>> CreateForCompanyBaseInfoDataSet(string companyId, List<SwSettingBaseInfoV1> dtoItems)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dtoItems == null || dtoItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwCompanySetting);

                List<SwSettingBaseInfoV1> items = new List<SwSettingBaseInfoV1>();

                var knownItems = dtoItems.Where(x => MdmSwSettingConstants.GeneralPurposeCodes.Contains(x.Key)).ToList();

                UnitOfWork.Transactional(inTransaction =>
                {
                    foreach (SwSettingBaseInfoV1 item in knownItems)
                    {
                        _repoSwSetting.Delete(companyId, item.Key);
                        var createdSetting = _repoSwSetting.Create(companyId, item);
                        items.Add(createdSetting);
                    }
                });

                var outcome = items.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForCompanyBaseInfoApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                List<SwSettingBaseInfoV1> items = Search(companyId, new TrnStringArrayFilter());

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                var outcome = dtoItems.AsCompleted();

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForDefaultCommandSettingsApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadDefaultCommandSettings(companyId);
                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DefaultWorkOrderCommandSettingsV1 LoadDefaultCommandSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var defaultSettings = _repoSwSetting.SearchForCompanyDefaultWorkOrderCommandSettings(companyId);
                return defaultSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DefaultWorkOrderCommandSettingsV1> CreateForDefaultCommandSettingsApi(string companyId, DefaultWorkOrderCommandSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DefaultCommandSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                dto = CreateDefaultCommandSettings(companyId, dto);

                var outcome = dto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DefaultWorkOrderCommandSettingsV1 CreateDefaultCommandSettings(string companyId, DefaultWorkOrderCommandSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DefaultCommandSettings);

                dto = _repoSwSetting.Create(companyId, dto);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwSettingBaseInfoV1> Search(string companyId, TrnStringArrayFilter parameters)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (!parameters.IsApplicable())
                {
                    parameters = new TrnStringArrayFilter(MdmSwSettingConstants.GeneralPurposeCodes.ToArray());
                }

                List<SwSettingBaseInfoV1> items = _repoSwSetting.Search(companyId, parameters);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceMasterfilesManagementSettingsV1 LoadMasterfilesettingsDevices(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForDeviceMasterfilesManagement).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<DeviceMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadMasterfileSettingsDevicesForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadMasterfilesettingsDevices(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<DeviceMasterfilesManagementSettingsV1> CreateMasterfileSettingsDevicesForApi(string companyId, DeviceMasterfilesManagementSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceMasterfilesManagementSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForDeviceMasterfilesManagement, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<DeviceMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointMasterfilesManagementSettingsV1 LoadForSupplyPointMasterfilesManagementSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForSupplyPointMasterfilesManagement).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<SupplyPointMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadSupplyPointMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadForSupplyPointMasterfilesManagementSettings(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<SupplyPointMasterfilesManagementSettingsV1> CreateSupplyPointMasterfilesManagementSettingsForApi(string companyId, SupplyPointMasterfilesManagementSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointMasterfilesManagementSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForSupplyPointMasterfilesManagement, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<SupplyPointMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperationalUnitMasterfilesManagementSettingsV1 LoadOperationalUnitMasterfilesManagementSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForOperationalUnitMasterfilesManagement).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<OperationalUnitMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadOperationalUnitMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadOperationalUnitMasterfilesManagementSettings(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<OperationalUnitMasterfilesManagementSettingsV1> CreateOperationalUnitMasterfilesManagementSettingsForApi(string companyId, OperationalUnitMasterfilesManagementSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperationalUnitMasterfilesManagementSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForOperationalUnitMasterfilesManagement, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<OperationalUnitMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public OperatorMasterfilesManagementSettingsV1 LoadOperatorMasterfilesManagementSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForWorkForceOperatorMasterfilesManagement).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<OperatorMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadOperatorMasterfilesManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadOperatorMasterfilesManagementSettings(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<OperatorMasterfilesManagementSettingsV1> CreateOperatorMasterfilesManagementSettingsForApi(string companyId, OperatorMasterfilesManagementSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorMasterfilesManagementSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForWorkForceOperatorMasterfilesManagement, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<OperatorMasterfilesManagementSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted(); ;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadTriggerManagementSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadTriggerManagementSettings(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TriggerManagementSettingsV1 LoadTriggerManagementSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForTriggerManagementSettings).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<TriggerManagementSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TriggerManagementSettingsV1> CreateTriggerManagementSettingsForApi(string companyId, TriggerManagementSettingsV1 dto)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TriggerManagementSettings);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForTriggerManagementSettings, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<TriggerManagementSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted(); ;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var defaultSettings = LoadAutomaticMassiveWorkOrderElectricSettings(companyId);

                TrnDto dto = defaultSettings.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AutomaticMassiveWorkOrderElectricSettingsV1 LoadAutomaticMassiveWorkOrderElectricSettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderConfiguration).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<AutomaticMassiveWorkOrderElectricSettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<AutomaticMassiveWorkOrderElectricSettingsV1> CreateAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, AutomaticMassiveWorkOrderElectricSettingsV1 dto, bool forceCheckRetiMode)
        {
            try
            {

                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.AutomaticMassiveWorkOrderElectricSettings);

                if (forceCheckRetiMode)
                {
                    bool isRetiErpMode = UnitOfWork.Framework.IsRetiErpMode(companyId);
                    if (!isRetiErpMode)
                    {
                        throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Reti mode not active");
                    }
                }

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, MdmSwSettingConstants.ModuleCodeForEnhancedManagementOfMeasurementDataExport);
                if (enabledModules.IsNullOrEmpty())
                {
                    UnitOfWork.Framework.ThrowForAbsenceOfModule("T-ECON003");
                }

                var createdDto = CreateOrUpdate(companyId, MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderConfiguration, dto.SerializeAsJson(UnitOfWork.Context));

                dto = createdDto?.Value.TryDeserializeJson<AutomaticMassiveWorkOrderElectricSettingsV1>(UnitOfWork.Context);

                return dto.AsCompleted(); ;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteAutomaticMassiveWorkOrderElectricSettingsForApi(string companyId, bool forceCheckRetiMode)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (forceCheckRetiMode)
                {
                    bool isRetiErpMode = UnitOfWork.Framework.IsRetiErpMode(companyId);
                    if (!isRetiErpMode)
                    {
                        throw new TrnUnauthorizeException(UnitOfWork.Resources, $"Reti mode not active");
                    }
                }

                UnitOfWork.Context.User.ThrowIfCompanyIdIsNotAvailable(companyId);

                var enabledModules = UnitOfWork.Framework.SearchForEnabledModuleCodes(companyId, MdmSwSettingConstants.ModuleCodeForEnhancedManagementOfMeasurementDataExport);
                if (enabledModules.IsNullOrEmpty())
                {
                    UnitOfWork.Framework.ThrowForAbsenceOfModule("T-ECON003");
                }

                var deleted = _repoSwSetting.Delete(companyId, MdmProperty.AutomaticMassiveWorkOrderElectricSettings);

                return deleted.AsCompleted(); ;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public RetiAmmProxySettingsV1 LoadRetiAmmProxySettings(string companyId)
        {
            try
            {
                if (companyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                var settings = SearchByParam(companyId, MdmSwSettingConstants.ParamCodeFormTammProxySettings).FirstOrDefault();

                var dto = settings?.Value.TryDeserializeJson<RetiAmmProxySettingsV1>(UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}