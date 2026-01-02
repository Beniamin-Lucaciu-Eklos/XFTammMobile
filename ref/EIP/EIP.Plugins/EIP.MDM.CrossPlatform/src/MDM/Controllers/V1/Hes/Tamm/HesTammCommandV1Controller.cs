using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.Tamm
{
    [SwaggerTag("HesTammCommandV1", AddToDocument = true, Description = @"Tamm Hes: Commands")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "hes/tamm/commands", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class HesTammCommandV1Controller : MdmAuthorizedController<ICommandV1UnitOfWork>
    {
        public HesTammCommandV1Controller()
            : this(null)
        {
        }

        public HesTammCommandV1Controller(ICommandV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICommandV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCommandV1UnitOfWork(context);
        }

        [Route("dataset/")]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>>))]
        public TrnWebApiResult UpdateForDataSet(IEnumerable<TammHesCommandActionRequestV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.CommandV1Service.UpdateForDataSet(requests, settings);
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