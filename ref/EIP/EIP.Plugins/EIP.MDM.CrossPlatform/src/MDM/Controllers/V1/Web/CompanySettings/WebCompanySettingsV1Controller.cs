using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.CompanySettings
{
    [SwaggerTag("WebCompanySettingsV1", AddToDocument = true, Description = "Web: Company settings")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/companysettings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebCompanySettingsV1Controller : MdmAuthorizedController<ISwSettingV1UnitOfWork>
    {
        public WebCompanySettingsV1Controller()
            : this(null)
        {
        }

        public WebCompanySettingsV1Controller(ISwSettingV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwSettingV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwSettingV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates or Updates a list of company sw settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="swSettingBaseInfo">Company settings to create</param>
        /// <returns>The created list of <see cref="SwSettingBaseInfoV1"/></returns>
        [Route("{id}/swsettings/dataset")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwSettingBaseInfoV1>>))]
        public TrnWebApiResult CreateForSwSettingsDataSet(string id, List<SwSettingBaseInfoV1> swSettingBaseInfo)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateForCompanyBaseInfoDataSet(id, swSettingBaseInfo);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Search company sw settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwSettingBaseInfoV1"/> that matched the search criteria</returns>
        [Route("{id}/swsettings")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwSettingBaseInfoV1>>))]
        public TrnWebApiResult SearchForSwSettings(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.SearchForCompanyBaseInfoApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load default company command settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DefaultWorkOrderCommandSettingsV1"/></returns>
        [Route("{id}/defaultcommandsettings")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DefaultWorkOrderCommandSettingsV1>))]
        public TrnWebApiResult LoadForDefaultCommandSettings(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadForDefaultCommandSettingsApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates a default company command settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="commandSettings">Company settings to create or update</param>
        /// <returns>The created or updated command settings <see cref="DefaultWorkOrderCommandSettingsV1"/></returns>
        [Route("{id}/defaultcommandsettings")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<DefaultWorkOrderCommandSettingsV1>))]
        public TrnWebApiResult CreateForDefaultCommandSettings(string id, DefaultWorkOrderCommandSettingsV1 commandSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateForDefaultCommandSettingsApi(id, commandSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load masterfile settings devices
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="DeviceMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/devices")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult LoadForMasterfileSettingsDevices(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadMasterfileSettingsDevicesForApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates device masterfiles management settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="deviceMasterfilesManagementSettings">Device masterfiles management settings to create or update</param>
        /// <returns>The created or updated device masterfiles management settings <see cref="DeviceMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/devices")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult CreateMasterfileSettingsDevices(string id, DeviceMasterfilesManagementSettingsV1 deviceMasterfilesManagementSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateMasterfileSettingsDevicesForApi(id, deviceMasterfilesManagementSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load supplypoints masterfile settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SupplyPointMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/supplypoints")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult LoadSupplyPointMasterfilesManagementSettings(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadSupplyPointMasterfilesManagementSettingsForApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates supplypoints masterfiles management settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="supplyPointMasterfilesManagementSettings">Supplypoints masterfiles management settings to create or update</param>
        /// <returns>The created or updated supplypoints masterfiles management settings <see cref="SupplyPointMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/supplypoints")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult CreateSupplyPointMasterfilesManagementSettings(string id, SupplyPointMasterfilesManagementSettingsV1 supplyPointMasterfilesManagementSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateSupplyPointMasterfilesManagementSettingsForApi(id, supplyPointMasterfilesManagementSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load operational unit masterfile settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="OperationalUnitMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/operationalunits")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<OperationalUnitMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult LoadOperationalUnitMasterfilesManagementSettings(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadOperationalUnitMasterfilesManagementSettingsForApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates operational unit masterfiles management settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="operationalUnitMasterfilesManagementSettings">Operational unit masterfiles management settings to create or update</param>
        /// <returns>The created or updated operational unit masterfiles management settings <see cref="OperationalUnitMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/operationalunits")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<OperationalUnitMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult CreateOperationalUnitMasterfilesManagementSettings(string id, OperationalUnitMasterfilesManagementSettingsV1 operationalUnitMasterfilesManagementSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateOperationalUnitMasterfilesManagementSettingsForApi(id, operationalUnitMasterfilesManagementSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load operator masterfiles management settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="OperatorMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/workforceoperators")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<OperatorMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult LoadOperatorMasterfilesManagementSettingsV1(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadOperatorMasterfilesManagementSettingsForApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates operator masterfiles management settings
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="operatorMasterfilesManagementSettings">Operator masterfiles management settings to create or update</param>
        /// <returns>The created or updated operator masterfiles management settings<see cref="OperatorMasterfilesManagementSettingsV1"/></returns>
        [Route("{id}/masterfilesettings/workforceoperators")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<OperatorMasterfilesManagementSettingsV1>))]
        public TrnWebApiResult CreateOperatorMasterfilesManagementSettingsV1(string id, OperatorMasterfilesManagementSettingsV1 operatorMasterfilesManagementSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateOperatorMasterfilesManagementSettingsForApi(id, operatorMasterfilesManagementSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Load trigger settings management
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="TriggerManagementSettingsV1"/></returns>
        [Route("{id}/triggersettings")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<TriggerManagementSettingsV1>))]
        public TrnWebApiResult LoadTriggerSettings(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadTriggerManagementSettingsForApi(id, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Creates or Updates trigger settings management
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Company Id</param>
        /// <param name="triggerManagementSettings">trigger settings management to create or update</param>
        /// <returns>The created or updated trigger settings management<see cref="TriggerManagementSettingsV1"/></returns>
        [Route("{id}/triggersettings")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<TriggerManagementSettingsV1>))]
        public TrnWebApiResult CreateTriggerSettings(string id, TriggerManagementSettingsV1 triggerManagementSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateTriggerManagementSettingsForApi(id, triggerManagementSettings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}