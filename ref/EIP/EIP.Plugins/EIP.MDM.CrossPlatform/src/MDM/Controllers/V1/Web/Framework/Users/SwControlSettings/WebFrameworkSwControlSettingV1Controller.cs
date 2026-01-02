using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwControlSettings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.SwControlSettings
{
    /// <summary>
    /// Web: user control settings (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/userswcontrolsettings", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkControlSettingV1Controller : MdmAuthorizedController<ISwControlSettingV1UnitOfWork>
    {
        public WebFrameworkControlSettingV1Controller()
            : this(null)
        {
        }

        public WebFrameworkControlSettingV1Controller(ISwControlSettingV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwControlSettingV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwControlSettingV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a control setting
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Control setting Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SwControlSettingV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SwControlSettingV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwControlSettingV1Service.LoadForApi(id, settings);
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
        /// Search control settings
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="SwControlSettingV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SwControlSettingV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwControlSettingV1>>))]
        public TrnWebApiResult Search([FromUri] SwControlSettingV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new SwControlSettingV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwControlSettingV1Service.SearchForApi(filters, settings);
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
        /// Creates a control setting
        /// </summary>
        /// <version>1</version>
        /// <param name="swControlSetting">Control setting to create</param>
        /// <returns>The created <see cref="SwControlSettingV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwControlSettingV1>))]
        public TrnWebApiResult Create(SwControlSettingV1 swControlSetting)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwControlSettingV1Service.Create(swControlSetting);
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
        /// Creates or Updates a list of control settings
        /// </summary>
        /// <version>1</version>
        /// <param name="swControlSettings">Control settings to create</param>
        /// <returns>The created list of <see cref="SwControlSettingV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwControlSettingV1>>))]
        public TrnWebApiResult CreateForDataSet(List<SwControlSettingV1> swControlSettings)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwControlSettingV1Service.CreateForDataSet(swControlSettings);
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
        /// Updates a control setting
        /// </summary>
        /// <version>1</version>
        /// <param name="swControlSetting">Control setting to update</param>
        /// <returns>The updated <see cref="SwControlSettingV1"/></returns>
        [Route()]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<SwControlSettingV1>))]
        public TrnWebApiResult Update(SwControlSettingV1 swControlSetting)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwControlSettingV1Service.Update(swControlSetting);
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
        /// Deletes a Control Setting
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Control setting Id<see cref="SwControlSettingV1"/> to delete</param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult Delete(string id)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwControlSettingV1Service.Delete(id);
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