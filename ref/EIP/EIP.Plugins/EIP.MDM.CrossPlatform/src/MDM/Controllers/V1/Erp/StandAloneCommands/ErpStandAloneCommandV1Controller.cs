using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.StandAloneCommands
{
    [SwaggerTag("ErpStandAloneCommandV1", AddToDocument = true,
        Description =
        @"Erp: Stand-alone commands.
        Manages requests from an Erp to create a stand-alone commands.")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/standalonecommands", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpStandAloneCommandV1Controller : MdmAuthorizedController<ICommandV1UnitOfWork>
    {
        public ErpStandAloneCommandV1Controller()
            : this(null)
        {
        }

        public ErpStandAloneCommandV1Controller(ICommandV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICommandV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCommandV1UnitOfWork(context);
        }

        /// <summary>
        /// Enqueues a Stand-alone command request. Return value represents just a \"take in charge\" of the request.
        /// Command outcome will be returned by a scheduler method.
        /// An Erp - MDM integration is needed, because MDM needs to know the return API to invoke.
        /// </summary>
        /// <version>1</version>
        /// <param name="request">Command to enqueue</param>
        /// <returns>The enqueued <see cref="StandAloneCommandMainInfoV1"/></returns>
        [Route()]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<StandAloneCommandMainInfoV1>))]
        public TrnWebApiResult Enqueue(StandAloneCommandRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CommandV1Service.EnqueueForExternalApi(request);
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