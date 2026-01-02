using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WfmPackages;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.WfmPackages
{
    /// <summary>
    /// Wfm TammMobile: WfmTammMobileWfmPackageInfoV1Controller (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/wfmpackages", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileWfmPackageInfoV1Controller : MdmAuthorizedController<IWfmPackageInfoV1UnitOfWork>
    {
        public WfmTammMobileWfmPackageInfoV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileWfmPackageInfoV1Controller(IWfmPackageInfoV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IWfmPackageInfoV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWfmPackageInfoV1UnitOfWork(context);
        }

        /// <summary>
        /// Load current wfm package info
        /// </summary>
        /// <version>1</version>
        /// <param name="platform">Mobile platform</param>
        /// <returns>List of <see cref="WfmPackageInfoV1"/> that matched the search criteria</returns>
        [Route("{platform}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<WfmPackageInfoV1>))]
        public TrnWebApiResult Load(TammMobilePlatform platform)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.WfmPackageInfoV1Service.Load(platform);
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