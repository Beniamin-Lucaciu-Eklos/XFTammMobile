using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwModulesActivations
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/swmodulesactivations", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwModuleActivationInfoV1Controller : MdmAuthorizedController<ISwModuleActivationInfoV1UnitOfWork>
    {
        public WebFrameworkSwModuleActivationInfoV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwModuleActivationInfoV1Controller(ISwModuleActivationInfoV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwModuleActivationInfoV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwModuleActivationInfoV1UnitOfWork(context);
        }

        /// <summary>
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Sw module Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwModuleActivationInfoV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwModuleActivationInfoV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwModuleActivationInfoV1Service.LoadForApi(id, settings);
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
        /// Search sw modules
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwModuleActivationInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of sw modules that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwModuleActivationInfoV1>>))]
        public TrnWebApiResult Search([FromUri] SwModuleActivationInfoV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwModuleActivationInfoV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwModuleActivationInfoV1Service.SearchForApi(filters, settings);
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
        /// Updates a module
        /// </summary>
        /// <version>1</version>
        /// <param name="moduleActivationInfo">Module to update</param>
        /// <returns>The updated <see cref="SwModuleActivationInfoV1" /></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<SwModuleActivationInfoV1>))]
        public TrnWebApiResult Update(SwModuleActivationInfoV1 moduleActivationInfo)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwModuleActivationInfoV1Service.Update(moduleActivationInfo);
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
        /// Updates a module
        /// </summary>
        /// <version>1</version>
        /// <param name="moduleActivationInfos">Module to update</param>
        /// <returns>The updated <see cref="SwModuleActivationInfoV1" /> items</returns>
        [Route("dataset/")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwModuleActivationInfoV1>>))]
        public TrnWebApiResult UpdateForDataSet(List<SwModuleActivationInfoV1> moduleActivationInfos)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwModuleActivationInfoV1Service.UpdateForDataSetApi(moduleActivationInfos);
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
        /// Enqueue a report
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwModuleActivationInfoV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnReportSettingsV1"/></param>
        /// <returns>The enqueued Report info</returns>
        [Route("reports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueReport([FromUri] SwModuleActivationInfoV1Filters filters, [FromBody] TrnReportSettingsV1 settings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    filters = filters ?? new SwModuleActivationInfoV1Filters();
                    settings = settings ?? new TrnReportSettingsV1();

                    var outcome = UnitOfWork.CreateReport(PluginSettings.TAMMPluginCode, TrnConstraints.Empty, filters, settings,
                                                            new SwMassiveOperationBroadcaster(), new NotificationBroadcaster(),
                                                            isAsync: AsyncAllowed);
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