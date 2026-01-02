using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Licenses
{
    /// <summary>
    /// Wfm TammMobile: operators (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/licenses", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileLicenseV1Controller : MdmUnauthorizedController<IMdmUnitOfWork>
    {
        public WfmTammMobileLicenseV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileLicenseV1Controller(IMdmUnitOfWork uow)
            : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Activate TSML library license
        /// </summary>
        /// <version>1</version>
        /// <param name="licenseRequest">See <see cref="TammMobileLicenseRequestV1"/></param>
        /// <returns>A created <see cref="TammMobileLicenseV1"/> license</returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileLicenseV1>))]
        public TrnWebApiResult Create(TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    licenseRequest = licenseRequest ?? new TammMobileLicenseRequestV1();

                    var outcome = UnitOfWork.TammMobile.License.CreateForWfmApi(licenseRequest);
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
        /// Search TSML library license
        /// </summary>
        /// <version>1</version>
        /// <param name="licenseRequest">See <see cref="TammMobileLicenseRequestV1"/></param>
        /// <returns>List of <see cref="TammMobileLicenseV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileLicenseV1>))]
        public TrnWebApiResult Search([FromUri] TammMobileLicenseRequestV1 licenseRequest)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    licenseRequest = licenseRequest ?? new TammMobileLicenseRequestV1();
                    var outcome = UnitOfWork.TammMobile.License.SearchForWfmApi(licenseRequest);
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