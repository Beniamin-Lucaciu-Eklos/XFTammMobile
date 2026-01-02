using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwVersion
{
    /// <summary>
    /// Web: SwVersion
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/swversion", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwVersionV1Controller : MdmUnauthorizedController<IMdmUnitOfWork>
    {
        public WebFrameworkSwVersionV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwVersionV1Controller(IMdmUnitOfWork uow)
             : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Get plugin version
        /// </summary>
        /// <version>1</version>
        /// <returns>Plugin version</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<string>))]
        public TrnWebApiResult Version()
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    Version version = typeof(WebFrameworkSwVersionV1Controller).Assembly.GetName().Version;                   
                    return new TrnDataOutcome<string>(version.ToString(), 1, 1, true, TrnDataOutcomeStatus.Success);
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