using HesTerranova;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{

    [Collection(NonParallelCollection)]
    public class TerranovaHesIntegrationVirtualServiceTester : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetTerranovaHesIntegrationCommandWithOutcomeTestData()
        {
            yield return new object[] { 0, MdmCommandStatus.Pending, CancellationToken.None };
            yield return new object[] { 10, MdmCommandStatus.Pending, CancellationToken.None };
            yield return new object[] { 11, MdmCommandStatus.New, CancellationToken.None };
            yield return new object[] { 1, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 2, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 3, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 4, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 5, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 6, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 7, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 8, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 9, MdmCommandStatus.Failed, CancellationToken.None };
        }

        public static IEnumerable<object[]> GetTerranovaHesIntegrationCommandWithoutOutcomeTestData()
        {
            yield return new object[] { 0, MdmCommandStatus.Received, CancellationToken.None };
            yield return new object[] { 10, MdmCommandStatus.Received, CancellationToken.None };
            yield return new object[] { 11, MdmCommandStatus.New, CancellationToken.None };
            yield return new object[] { 1, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 2, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 3, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 4, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 5, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 6, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 7, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 8, MdmCommandStatus.Failed, CancellationToken.None };
            yield return new object[] { 9, MdmCommandStatus.Failed, CancellationToken.None };
        }

        [Theory(), MemberData(nameof(GetTerranovaHesIntegrationCommandWithOutcomeTestData))]
        public async Task TerranovaHesIntegrationCommandWithOutcomeTest2Async(int hesErrorCode, MdmCommandStatus expectedStatus, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                        var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                        var serviceCmd = BuildCommandService(uow, repoCommands);

                        var cmdSetup = new StandAloneCommandEnvironmentSetup();
                        cmdSetup.Create(uow, MdmServiceKind.Electric, SampleORM.SampleIDN, SampleORM.SampleIDN, "123456", null, null, null, MdmHesPluginKind.Terranova, null, null, "ACTARIS", "123456");
                        EnableCompanyForContextUser(cmdSetup.Company.Id, uow);
                        var request = SampleDto.BuildSampleOutboundCallWebStandAloneCommandRequest(cmdSetup.Company.Id, uow.Context.Data.Settings.Dto);
                        request.RequestId = "ReqId";
                        request.TargetExternalId = cmdSetup.Device.SerialNumber;
                        request.SupplyPointCode = null;

                        var enqueued = serviceCmd.EnqueueForWebApi(request);

                        await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                        MockTerranovaHes(hesErrorCode);
                        await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        Func<IInternalStandAloneCommandV1> load = () =>
                        {
                            var cmd = serviceCmd.LoadForStandAloneCommandExtended(enqueued.Data.Id);
                            return cmd;
                        };

                        var cmd = load().HesCommand;

                        AssertTrue(cmd.Status == expectedStatus, $"Expected status {expectedStatus} instead {cmd.Status} with Code {hesErrorCode}");


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetTerranovaHesIntegrationCommandWithoutOutcomeTestData))]
        public async Task TerranovaHesIntegrationCommandWithoutOutcomeTest2Async(int hesErrorCode, MdmCommandStatus expectedStatus, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_CMD", "M_PROCLOG", "M_IUTD", "M_PLG", "M_PLGMSE", "M_MSEEX");

                        var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                        var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                        var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands, null, null);

                        var woSetup = new WorkOrderEnvironmentSetup();
                        woSetup.Create(uow, MdmServiceKind.Electric, SampleORM.SampleIDN, SampleORM.SampleIDN, "123456", "123456789", DateTime.Today.AddMonths(-6), null, MdmHesPluginKind.Terranova, null, null, "ACTARIS");

                        var setupUTE = woSetup.Ute;
                        var setupDevice = woSetup.Device;

                        DateTime requestDueDate = DateTime.Today.AddDays(3);
                        string requestErpCode = MdmErpCode.Tamm;
                        MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                        string requestOperatorDescription = "UT";
                        DateTime requestStartDate = DateTime.Today;

                        var content = new WorkOrderOutboundCallingSlotsConfigurationElectricContentV1()
                        {
                            StartTime = 10,
                            EndTime = 12,
                            AttemptCallWindow = 1,
                            InterruptWindow = 0,
                        };
                        WebWorkOrderRequestV1 request = WorkOrders
                                        .WebRequest(MdmServiceKind.Electric, woSetup.SupplyPoint.Id, woSetup.SupplyPoint.Code, woSetup.Device.Id, woSetup.Device.SerialNumber, uow.Context.Data.Settings.Dto)
                                        .OutboundCallingSlotsConfigurationForElectricService(content);

                        request.DueDate = requestDueDate;
                        request.ErpCode = requestErpCode;
                        request.ExecutionMode = requestMode;
                        request.CompanyId = woSetup.Company.Id;
                        request.ExternalId = "EXT";
                        request.LinkedId = null;
                        request.OperatorDescription = requestOperatorDescription;
                        request.StartDate = requestStartDate;
                        request.CreationStrategy = MdmWorkOrderCreationStrategy.RetrieveExistingIfAlreadyCreated;

                        uow.Context.User.CompanyIdItems.Clear();
                        uow.Context.User.CompanyIdItems.Add(woSetup.Company.Id);

                        var result = serviceWo.EnqueueForWebApi(request, true);

                        await serviceWo.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken).ConfigureAwait(false);

                        MockTerranovaHes(hesErrorCode);
                        await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        Func<InternalCommandV1> load = () =>
                        {
                            var cmdWo = repoCommands.SearchForWorkOrder(result.Data.Id, new TrnSearchSettingsV1()).First();
                            return cmdWo;
                        };

                        var cmd = load();

                        AssertTrue(cmd.Status == expectedStatus, $"Expected status {expectedStatus} instead {cmd.Status} with Code {hesErrorCode}");


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetTerranovaHesIntegrationCommandWithOutcomeTestData))]
        public async Task TerranovaHesIntegrationCommandWithOutcomeTest1Async(int hesErrorCode, MdmCommandStatus expectedStatus, CancellationToken cancellationToken)
        {
            try
            {
                var context = TestContext;
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "M_MSEEX");

                        var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                        var serviceCmd = BuildCommandService(uow, repoCommands);

                        var cmdSetup = new StandAloneCommandEnvironmentSetup();
                        cmdSetup.Create(uow, MdmServiceKind.Electric, SampleORM.SampleIDN, SampleORM.SampleIDN, "123456", null, null, null, MdmHesPluginKind.Terranova, null, null, "ACTARIS", "123456");

                        EnableCompanyForContextUser(cmdSetup.Company.Id, uow);

                        var request = SampleDto.BuildSamplePartialLoadProfileRecoveryWebStandAloneCommandRequest(cmdSetup.Company.Id, uow.Context.Data.Settings.Dto);
                        request.RequestId = "ReqId";
                        request.TargetExternalId = cmdSetup.Device.SerialNumber;
                        request.SupplyPointCode = null;

                        var enqueued = serviceCmd.EnqueueForWebApi(request);

                        await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken).ConfigureAwait(false);

                        MockTerranovaHes(hesErrorCode);
                        await uow.Telemanagement.SendCommandsToTerranovaHesAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        Func<IInternalStandAloneCommandV1> load = () =>
                        {
                            var cmd = serviceCmd.LoadForStandAloneCommandExtended(enqueued.Data.Id);
                            return cmd;
                        };

                        var cmd = load().HesCommand;

                        AssertTrue(cmd.Status == expectedStatus, $"Expected status {expectedStatus} instead {cmd.Status} with Code {hesErrorCode}");


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void MockTerranovaHes(int errorCode = 0, string errorDescription = null)
        {
            CommandV1HesResolver.SetRepository(MdmHesPluginKind.Terranova,
                    (InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow) =>
                    {
                        var channelISacService = new Mock<HesTerranova.ISACService>();

                        channelISacService.Setup(tt => tt.ConfiguraPdrMultipli(It.IsAny<ConfiguraPdrMultipliRequest>())).Returns((HesTerranova.ConfiguraPdrMultipliRequest request) =>
                        {
                            HesTerranova.ConfiguraPdrMultipliResponse response = new ConfiguraPdrMultipliResponse();

                            List<HesTerranova.CommandRequestResult> tmp = new List<CommandRequestResult>();
                            foreach (var item in request.requests)
                            {
                                tmp.Add(new CommandRequestResult() { TKT = item.requestedTicket, error_code = errorCode, error_description = errorDescription });
                            }

                            response.ConfiguraPdrMultipliResult = tmp.ToArray();
                            return response;
                        });

                        var mockHesTerranovaRepo = MockUtils.CreateCommandV1HesTerranovaRepositoryMock(plugin, uow, channelISacService);
                        return mockHesTerranovaRepo.Object;
                    });
        }
    }
}