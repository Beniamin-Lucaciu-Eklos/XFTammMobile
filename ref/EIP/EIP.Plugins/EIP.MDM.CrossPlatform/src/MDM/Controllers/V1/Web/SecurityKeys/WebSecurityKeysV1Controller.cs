using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Security
{
    [SwaggerTag("WebSecurityKeysV1", AddToDocument = true, Description = "Keys Import")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/securitykeys", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebSecurityKeysV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebSecurityKeysV1Controller() : this(null)
        {
        }

        public WebSecurityKeysV1Controller(IMdmUnitOfWork uow) : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Enqueue a massive device security import keys  
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="request">See <see cref="SecurityKeysImportRequestV1"/></param>
        /// <returns>Returns a SwMassiveOperationInfoV1</returns>
        [Route("{service}/imports")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueImport(MdmServiceKind service, SecurityKeysImportRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    request = request ?? new SecurityKeysImportRequestV1();

                    var userFile = UnitOfWork.Framework.LoadUserFile(request.FileId);

                    InternalSwMassiveOperationInfoV1 operation = new()
                    {
                        PluginCode = PluginSettings.TAMMPluginCode,
                        Kind = TrnOperationKind.Import,
                        Target = TrnOperationTarget.NewData,
                        DataType = MdmOperationDataType.ImportSecuritykeys,
                        Service = service,
                        UserId = UnitOfWork.Context.User.Id,
                        OperatorId = UnitOfWork.Context.User.OperatorId,
                        File = userFile,
                        CompanyId = request.CompanyId,                        
                    };

                    var outcome = UnitOfWork.Telemanagement.EnqueueDeviceSecurityKeysImportRequest(operation, request);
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
        /// Enqueue a massive device security check keys 
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="request">See <see cref="SecurityKeysImportRequestV1"/></param>
        /// <returns>Returns a SwMassiveOperationInfoV1</returns>
        [Route("{service}/imports/check")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<SwMassiveOperationInfoV1>))]
        public TrnWebApiResult EnqueueCheck(MdmServiceKind service, SecurityKeysImportRequestV1 request)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    request = request ?? new SecurityKeysImportRequestV1();

                    var userFile = UnitOfWork.Framework.LoadUserFile(request.FileId);

                    InternalSwMassiveOperationInfoV1 operation = new()
                    {
                        PluginCode = PluginSettings.TAMMPluginCode,
                        Kind = TrnOperationKind.Import,
                        Target = TrnOperationTarget.CheckData,
                        DataType = MdmOperationDataType.CheckSecuritykeys,
                        Service = service,
                        UserId = UnitOfWork.Context.User.Id,
                        OperatorId = UnitOfWork.Context.User.OperatorId,
                        File = userFile,
                        CompanyId = request.CompanyId,
                    };

                    var outcome = UnitOfWork.Telemanagement.EnqueueDeviceSecurityKeysImportRequest(operation, request);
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