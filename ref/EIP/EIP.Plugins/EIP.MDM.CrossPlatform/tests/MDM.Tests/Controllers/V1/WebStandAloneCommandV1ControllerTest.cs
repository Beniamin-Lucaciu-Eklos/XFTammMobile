using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.StandAloneCommands;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebStandAloneCommandV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void EnqueueSearchLoadAddSubstationToHesWebStandAloneCommand()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "M_SCMD", "M_CMD");

                    string idn = SampleORM.SampleIDN;
                    var company = CreateAndEnableCompanyForContextUser(idn, uow);

                    var controller = new WebStandAloneCommandV1Controller(uow).SetupForTest();

                    var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(company.Id, uow.Context.Data.Settings.Dto);

                    Action<WebStandAloneCommandRequestV1, WebStandAloneCommandV1> validateEnqueueCommand = (req, enqueueResult) =>
                    {
                        Validate(req.Code, enqueueResult.Code);
                        Validate(req.CompanyId, enqueueResult.Company.Id);
                        Validate(company.Description, enqueueResult.Company.Description);
                        Validate(req.DueDate, enqueueResult.DueDate);
                        Validate(req.ErpCode, enqueueResult.ErpCode);
                        Validate(req.ExternalId, enqueueResult.ExternalId);
                        Validate(req.OperatorDescription, enqueueResult.OperatorDescription);
                        Validate(req.RequestId, enqueueResult.RequestId);
                        AssertTrue(req.Service.Value == enqueueResult.Service.Value);
                        AssertTrue(enqueueResult.StartDate.HasValue);
                        Validate(req.SupplyPointCode, enqueueResult.SupplyPointCode);
                        Validate(req.TargetExternalId, enqueueResult.Target.ExternalId);
                    };

                    var resultCreate = controller.Enqueue(request) as TrnWebApiResult<WebStandAloneCommandV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.NotEqual(HttpStatusCode.OK, responseCreate.StatusCode);

                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

                    resultCreate = controller.Enqueue(request) as TrnWebApiResult<WebStandAloneCommandV1>;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    var enqueuedItem = resultCreate.Content.Data;

                    validateEnqueueCommand(request, enqueuedItem);

                    Func<StandAloneCommandV1Filters, WebStandAloneCommandV1> searchAndValidateRequest = (flt) =>
                    {
                        var resultSearch = controller.Search(flt, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                        var responseSearch = resultSearch.ExecuteAsync(CancellationToken.None).Result;

                        Assert.Equal(HttpStatusCode.OK, responseSearch.StatusCode);

                        var commands = resultSearch.Content.Data.ConvertTo<List<WebStandAloneCommandV1>>();
                        AssertTrue(commands.Count == 1);
                        return commands.First();
                    };

                    var filters = new StandAloneCommandV1Filters();
                    var command = searchAndValidateRequest(filters);

                    validateEnqueueCommand(request, command);
                    Validate(enqueuedItem.Id, command.Id);

                    filters = new StandAloneCommandV1Filters()
                    {
                        Code = new TrnStringArrayFilter(request.Code),
                        CompanyId = new TrnStringArrayFilter(company.Id),
                        ErpCode = new TrnStringArrayFilter(request.ErpCode),
                        RequestId = new TrnStringFilter(request.RequestId),
                        Service = new TrnEnumArrayFilter<MdmServiceKind>(request.Service.Value),
                        TargetExternalId = new TrnStringArrayFilter(request.TargetExternalId),
                        Status = new TrnEnumArrayFilter<MdmStandAloneCommandStatus>(enqueuedItem.Status.Value.Value),
                    };

                    command = searchAndValidateRequest(filters);
                    validateEnqueueCommand(request, command);
                    Validate(enqueuedItem.Id, command.Id);


                    var wrongFilters = new StandAloneCommandV1Filters()
                    {
                        Code = new TrnStringArrayFilter(MdmCommandCode.Removal),
                    };
                    var rsearch = controller.Search(wrongFilters, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                    var respsearch = rsearch.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, respsearch.StatusCode);

                    AssertTrue(rsearch.Content.Info.Count == 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void EnqueueWithRetrieveExistingIfAlreadyCreatedStrategy()
        {
            using (var uow = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "M_SCMD", "M_CMD");

                    string idn = SampleORM.SampleIDN;
                    var company = CreateAndEnableCompanyForContextUser(idn, uow);
                    ActivateModule(uow, idn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeatLVNRemoteManagementSystem);

                    var controller = new WebStandAloneCommandV1Controller(uow).SetupForTest();

                    var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(company.Id, uow.Context.Data.Settings.Dto);
                    request.CreationStrategy = MdmStandAloneCommandCreationStrategy.RetrieveExistingIfAlreadyCreated;

                    var resultCreate = controller.Enqueue(request) as TrnWebApiResult<WebStandAloneCommandV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    string enqueuedItemId = resultCreate.Content.Data.Id;

                    resultCreate = controller.Enqueue(request) as TrnWebApiResult<WebStandAloneCommandV1>;
                    responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    string enqueuedItemId2 = resultCreate.Content.Data.Id;

                    AssertTrue(enqueuedItemId == enqueuedItemId2);

                    inTransaction.Cancel = true;
                });
            }
        }
    }

}