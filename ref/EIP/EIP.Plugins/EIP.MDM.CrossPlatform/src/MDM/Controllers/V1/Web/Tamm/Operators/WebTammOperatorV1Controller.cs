using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Operators
{
    /// <summary>
    /// Web: tamm operators (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/operators", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammOperatorV1Controller : MdmAuthorizedController<IOperatorV1UnitOfWork>
    {
        public WebTammOperatorV1Controller()
            : this(null)
        {
        }

        public WebTammOperatorV1Controller(IOperatorV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IOperatorV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetOperatorV1UnitOfWork(context);
        }

        /// <summary>
        /// Search operators not linked to specified holding
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfileId">Company Profile Id</param>
        /// <param name="filters">See <see cref="UnlinkedOperatorV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="OperatorV1"/> that matched the search criteria</returns>
        [Route("unlinked/{companyProfileId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<OperatorV1>>))]
        public TrnWebApiResult SearchForUnlinked(string companyProfileId, [FromUri] UnlinkedOperatorV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.OperatorV1Service.SearchForUnlinkedForApi(companyProfileId, null, filters, settings);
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
        /// Search operators not linked to specified account of specified company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfileId">Company Profile Id</param>
        /// /// <param name="userId">User Id</param>
        /// <param name="filters">See <see cref="UnlinkedOperatorV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="OperatorV1"/> that matched the search criteria</returns>
        [Route("unlinked/{companyProfileId}/{userId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<OperatorV1>>))]
        public TrnWebApiResult SearchForUnlinked(string companyProfileId, string userId, [FromUri] UnlinkedOperatorV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.OperatorV1Service.SearchForUnlinkedForApi(companyProfileId, userId, filters, settings);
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
        /// Updates a operator
        /// </summary>
        /// <version>1</version>
        /// <param name="operatorEdit">Operator properties to update. See <see cref="OperatorEditV1"/></param>
        /// <returns>The updated <see cref="OperatorV1"/> resource info</returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<OperatorV1>))]
        public TrnWebApiResult Update(OperatorEditV1 operatorEdit)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.OperatorV1Service.UpdateForApi(operatorEdit);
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