using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SwSettings
{
    /// <summary>
    /// Wfm TammMobile: SwSettings (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/swsettings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileSwSettingV1Controller : MdmUnauthorizedController<IMdmUnitOfWork>
    {
        public WfmTammMobileSwSettingV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileSwSettingV1Controller(IMdmUnitOfWork uow)
            : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Tamm mobile software settings
        /// </summary>
        /// <version>1</version>
        /// <param name="wfmId">Wfm Id</param>
        /// <returns>List of <see cref="SwSettingV1"/> that matched the search criteria</returns>
        [Route("{wfmId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwSettingV1>>))]
        public TrnWebApiResult Search(string wfmId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammMobile.Setting.SearchForWfmApi(wfmId);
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