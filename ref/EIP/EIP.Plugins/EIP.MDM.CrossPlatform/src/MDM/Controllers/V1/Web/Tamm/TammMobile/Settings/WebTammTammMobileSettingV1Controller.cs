using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.Settings
{
    /// <summary>
    /// Web Tamm license settings (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/tammmobile/settings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammTammMobileSettingV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebTammTammMobileSettingV1Controller()
            : this(null) { }

        public WebTammTammMobileSettingV1Controller(IMdmUnitOfWork uow)
            : base(uow) { }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Tamm Mobile settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="TammMobileSettingsV1"/></returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileSettingsV1>))]
        public TrnWebApiResult Load(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.TammMobile.Setting.LoadForWebApi(companyId, settings);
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
        /// Updates a Tamm Mobile settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="tammMobileSettingsEdit">Tamm Mobile settings to update. See <see cref="TammMobileSettingsEditV1"/></param>
        /// <returns>The updated <see cref="TammMobileSettingsV1"/> settings</returns>
        [Route("{companyId}")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileSettingsV1>))]
        public TrnWebApiResult Update(string companyId, TammMobileSettingsEditV1 tammMobileSettingsEdit)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammMobile.Setting.UpdateForWebApi(companyId, tammMobileSettingsEdit);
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
        /// Search Tamm Mobile settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfileId">Company profile Id</param>
        /// <param name="companyId">Company Id</param>
        /// <returns>A WfmId</returns>
        [Route("wfmid/{companyProfileId}/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<string>))]
        public TrnWebApiResult BuildWfmId(string companyProfileId, string companyId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammMobile.Setting.BuildWfmIdForApi(companyProfileId, companyId);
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