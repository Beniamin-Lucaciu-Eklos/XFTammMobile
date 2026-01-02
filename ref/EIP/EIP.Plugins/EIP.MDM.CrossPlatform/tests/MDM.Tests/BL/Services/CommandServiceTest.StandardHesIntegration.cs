using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class CommandServiceTest : MdmNonParallelTester
    {
        #region Masterfiles

        public static IEnumerable<object[]> GetMasterfilesAtlanticaData()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_AddSupplyPointToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddSupplyPointToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.SupplyPoint, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_UpdateSupplyPointToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateSupplyPointToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.SupplyPoint, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_RemoveSupplyPointFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveSupplyPointFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.SupplyPoint, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_AddDeviceToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddDeviceToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_UpdateDeviceToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateDeviceToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_RemoveDeviceFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveDeviceFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_AddDeviceToSupplyPointLinkToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_UpdateDeviceToSupplyPointLinkToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto, DateTime.Now.AddHours(3));
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_RemoveDeviceToSupplyPointLinkFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "MSE", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveDeviceToSupplyPointLinkFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto, DateTime.Now);
                    request.TargetExternalId = cmdSetup.Device.SerialNumber;
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Meter, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_AddOperationalUnitToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddOperationalUnitToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.OperationalUnit, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_UpdateOperationalUnitToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateOperationalUnitToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.OperationalUnit, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_RemoveOperationalUnitFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveOperationalUnitFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0000001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.OperationalUnit, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_AddWorkForceOperatorToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddWorkForceOperatorToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.WorkForceOperator, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_UpdateWorkForceOperatorToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateWorkForceOperatorToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.WorkForceOperator, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetMasterfilesAtlanticaData))]
        public async Task Tamm_RemoveWorkForceOperatorFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaMasterDataInterfaceVsRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveWorkForceOperatorFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.TargetExternalId = "0001";

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.WorkForceOperator, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        #endregion

        #region Low Voltage Network

        public static IEnumerable<object[]> GetLowVoltageNetworkAtlanticaData()
        {
            yield return new object[] { true, CancellationToken.None };
            yield return new object[] { false, CancellationToken.None };
        }

        public static IEnumerable<object[]> GetTerranovaWorkForceLowVoltageNetworkAtlanticaData()
        {
            yield return new object[] { true, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, CancellationToken.None };
            yield return new object[] { false, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, CancellationToken.None };

            yield return new object[] { true, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, CancellationToken.None };
            yield return new object[] { false, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, CancellationToken.None };

            yield return new object[] { true, TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, CancellationToken.None };
            yield return new object[] { false, TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_AddSubstationToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_UpdateSubstationToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateSubstationToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_RemoveSubstationFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveSubstationFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_AddTransformerToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddTransformerToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_RemoveTransformerFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveTransformerFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_AddSupplyPointToTransformerLinkToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_RemoveSupplyPointToTransformerLinkFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_AddLineToTransformerLinkToHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddLineToTransformerLinkToHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);
                    
                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Line, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetLowVoltageNetworkAtlanticaData))]
        public async Task Tamm_RemoveLineToTransformerLinkFromHes_Atlantica_Async(bool hesResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveLineToTransformerLinkFromHesWebStandAloneCommandRequest(setupCompany.Id, uow.Context.Data.Settings.Dto);

                    await Tamm_StandardHesIntegration_WorkFlow_Async(uow, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Line, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_AddSubstationToHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_UpdateSubstationToHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleUpdateSubstationToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_RemoveSubstationFromHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveSubstationFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Substation, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_AddTransformerToHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddTransformerToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_RemoveTransformerFromHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveTransformerFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_AddSupplyPointToTransformerLinkToHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddSupplyPointToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_RemoveSupplyPointToTransformerLinkFromHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD", "UTE");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, SampleORM.SampleCODUTE, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveSupplyPointToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);
                    request.SupplyPointCode = cmdSetup.SupplyPoint.Code;

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Transformer, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_AddLineToTransformerLinkToHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleAddLineToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Line, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetTerranovaWorkForceLowVoltageNetworkAtlanticaData))]
        public async Task TerranovaWorkForce_RemoveLineToTransformerLinkFromHes_Atlantica_Async(bool hesResult, TerranovaWorkForceV1WebApiClientMockExecutionResult wacResult, CancellationToken cancellationToken)
        {
            var sendQueue = new ConcurrentQueue<QueueCommandV1>();

            using (var uowMain = DependencyResolverV1.GetCommandV1UnitOfWork(TestContext))
            using (var uow = new AtlanticaQueuesV1UnitOfWork(uowMain, sendQueue))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_SCMD", "M_CMD");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmServiceKind setupService = MdmServiceKind.Electric;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.Atlantica;

                    var cmdSetup = new StandAloneCommandEnvironmentSetup();
                    cmdSetup.Create(uow, setupService, setupIdn, setupIdnex, null, null, null, null, setupPlugin, null, null);

                    SINFO setupSinfo = cmdSetup.Sinfo;
                    M_PLG setupMplg = cmdSetup.Mplg;
                    CompanyMainInfoV1 setupCompany = cmdSetup.Company;

                    EnableCompanyForContextUser(setupCompany.Id, uow);

                    ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForAtlanticaLVNRemoteManagementSystem);

                    var request = SampleDto.BuildSampleRemoveLineToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(setupIdnex, uow.Context.Data.Settings.Dto);

                    var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                    wacMDMW.ExecutionResult = wacResult;

                    await Erp_StandardHesIntegration_WorkFlow_Async(uow, wacMDMW, hesResult, setupCompany, setupIdn, request, MdmCommandTargetKind.Line, setupPlugin, cancellationToken, uow, sendQueue)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        #endregion

        private async Task Tamm_StandardHesIntegration_WorkFlow_Async(IMdmUnitOfWork uow, bool hesResult, CompanyMainInfoV1 setupCompany, string setupIdn, WebStandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, AtlanticaQueuesV1UnitOfWork uowAtlantica = null, ConcurrentQueue<QueueCommandV1> sendQueue = null)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandService(uow, repoCommands, null, null, null, repoStandardHesIntegrationXml);

            TrnDataOutcome<WebStandAloneCommandV1> enqueued = serviceCmd.EnqueueForWebApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await StandardHesIntegration_FromValidationToProcessOutcome_CommandWithoutPublishWorkFlow_Async(standAlonecommandId, request, hesResult, targetKind, uow, repoStandardHesIntegrationXml, repoCommands, serviceCmd, hesPluginKind, cancellationToken, uowAtlantica, sendQueue)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.Disabled);
        }

        private async Task StandardHesIntegration_FromValidationToProcessOutcome_CommandWithoutPublishWorkFlow_Async(string standAlonecommandId, StandAloneCommandRequestV1 request, bool hesResult, MdmCommandTargetKind targetKind, IMdmUnitOfWork uow, IStandardHesIntegrationCommandV1Repository repoStandardHesIntegrationXml, CommandV1DbRepository repoCommands, ICommandV1Service serviceCmd, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, AtlanticaQueuesV1UnitOfWork uowAtlantica = null, ConcurrentQueue<QueueCommandV1> sendQueue = null)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(!isaCmd.HesCommand.Id.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.New);
            AssertTrue(isaCmd.HesCommand.TargetKind == targetKind);
            AssertTrue(isaCmd.HesCommand.TargetExternalId == request.TargetExternalId);
            string action = null;

            string xmlRequestCode = null;
            switch (hesPluginKind)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        var serviceAtlantica = BuildAtlanticaV1ServiceInterface(uowAtlantica);

                        var enqueueResult = await uowAtlantica.ApplyPopulateQueueFromDbStrategyAsync(uowAtlantica.PopulateSendQueueFromDb, 0, false, cancellationToken).ConfigureAwait(false);

                        QueueCommandV1 queueCommand = null;
                        AssertTrue(sendQueue.TryPeek(out queueCommand));

                        var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                        AssertTrue(queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed);

                        string expectedQueueName;
                        (expectedQueueName, xmlRequestCode, action) = GetActionAndQueueName(request);
                        
                        AssertTrue(hesQueueMessage.QueueName == expectedQueueName);
                        AssertTrue(hesQueueMessage.Value.Contains($":Action=\"{action}\""));
                        AssertTrue(hesQueueMessage.Value.Contains($"<{xmlRequestCode} xmlns"));
                        AssertTrue(hesQueueMessage.Value.Contains($":{action}>"));
                        AssertTrue(hesQueueMessage.Value.Contains($"</{xmlRequestCode}>"));

                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(hesQueueMessage.Value);
                    }
                    break;
            }

            var sentContent = new CommandRequestContentV1 { Raw = "sentrawcontent", Address = "Address" };
            var cmdSentInfo = new InternalSentWithoutResponseCommandInfoV1 { Date = DateTime.Now, Id = isaCmd.HesCommand.Id, RawContent = sentContent.SerializeAsJson(uow.Context), Ticket = isaCmd.HesCommand.HesTicket };

            var commandsSentInfo = new List<InternalSentWithoutResponseCommandInfoV1> { cmdSentInfo };

            var updatedCmds = repoCommands.BulkUpdateForSentCommandsIfAllowed(commandsSentInfo);
            AssertTrue(updatedCmds == 1);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Created);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);
            Validate(isaCmd.HesCommand.RequestSentDate, cmdSentInfo.Date);
            Validate(isaCmd.HesCommand.RequestContent.Raw, sentContent.Raw);
            AssertTrue(isaCmd.HesCommand.RequestContent.Target == sentContent.Target);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Pending);

            FailureInfoV1 failureInfo = null;
            if (!hesResult)
            {
                failureInfo = new FailureInfoV1()
                {
                    Code = StandardHesIntegrationV1GenericErrors.GE01Info.Item1,
                };
            }

            MdmCommandOutcomeSource? mdmCommandOutcomeSource = null;
            switch (hesPluginKind)
            {
                case MdmHesPluginKind.Atlantica:
                    {
                        QueueTextMessageV1 response;
                        (mdmCommandOutcomeSource, response) = BuildCommandResponse(isaCmd, request, hesResult, failureInfo);

                        uowAtlantica.AtlanticaService.ParseResponse(response);
                    }
                    break;
            }

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Pending);
            AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Received);
            AssertTrue(!isaCmd.HesCommand.OutcomeContent.Raw.IsNullOrEmpty());
            AssertTrue(isaCmd.HesCommand.OutcomeContent.Source == mdmCommandOutcomeSource);
            AssertTrue(isaCmd.HesCommand.OutcomeDate.HasValue);

            await serviceCmd.ProcessStandAloneCommandsV1Async(0, 0, cancellationToken)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);
            if (hesResult)
            {
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Completed);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Completed);
            }
            else
            {
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Failed);
                AssertTrue(isaCmd.HesCommand.Status == MdmCommandStatus.Failed);
            }


            AssertTrue(isaCmd.HesCommand.ExecutionDate.HasValue);
            AssertTrue(isaCmd.EndDate.HasValue);

            var webCommand = serviceCmd.SearchForStandAloneCommandWebApi(filters, settings).Data.ConvertTo<List<WebStandAloneCommandV1>>().First();
            AssertTrue(webCommand.ExecutionDate.HasValue);
            Validate(webCommand.ExecutionDate, isaCmd.HesCommand.ExecutionDate);
        }

        private (string expectedQueueName, string xmlRequestCode, string action) GetActionAndQueueName(StandAloneCommandRequestV1 request)
        {
            string expectedQueueName = null;
            string xmlRequestCode = null;
            string action = null;
            switch (request.Code)
            {
                case MdmCommandCode.AddSupplyPointToHes:
                case MdmCommandCode.UpdateSupplyPointToHes:
                case MdmCommandCode.RemoveSupplyPointFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.SupplyPointRequestQueueName;
                        xmlRequestCode = "SupplyPointRequest";

                        if (request.Code.StartsWith("Add"))
                            action = "Create";
                        if (request.Code.StartsWith("Update"))
                            action = "Update";
                        if (request.Code.StartsWith("Remove"))
                            action = "Delete";
                    }
                    break;

                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName;
                        xmlRequestCode = "SupplyPointMeterInventoryRequest";

                        if (request.Code.StartsWith("Add"))
                            action = "AddMeterToSupplyPoint";
                        if (request.Code.StartsWith("Update"))
                            action = "UpdateSupplyPointMeterInfo";
                        if (request.Code.StartsWith("Remove"))
                            action = "RemoveMeterFromSupplyPoint";
                    }
                    break;

                case MdmCommandCode.AddDeviceToHes:
                case MdmCommandCode.UpdateDeviceToHes:
                case MdmCommandCode.RemoveDeviceFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.MeterRequestQueueName;
                        xmlRequestCode = "MeterRequest";

                        if (request.Code.StartsWith("Add"))
                            action = "Create";
                        if (request.Code.StartsWith("Update"))
                            action = "Update";
                        if (request.Code.StartsWith("Remove"))
                            action = "Delete";
                    }
                    break;

                case MdmCommandCode.AddWorkForceOperatorToHes:
                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.OperatorRequestQueueName;
                        xmlRequestCode = "OperatorRequest";

                        if (request.Code.StartsWith("Add"))
                            action = "Create";
                        if (request.Code.StartsWith("Update"))
                            action = "Update";
                        if (request.Code.StartsWith("Remove"))
                            action = "Delete";
                    }
                    break;

                case MdmCommandCode.AddOperationalUnitToHes:
                case MdmCommandCode.UpdateOperationalUnitToHes:
                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.OperationalUnitRequestQueueName;
                        xmlRequestCode = "OperationalUnitRequest";

                        if (request.Code.StartsWith("Add"))
                            action = "Create";
                        if (request.Code.StartsWith("Update"))
                            action = "Update";
                        if (request.Code.StartsWith("Remove"))
                            action = "Delete";
                    }
                    break;


                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                case MdmCommandCode.AddLineToTransformerLinkToHes:
                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    {
                        expectedQueueName = StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName;
                        xmlRequestCode = "LowVoltageNetworkInventoryRequest";

                        if (request.Code == MdmCommandCode.AddSubstationToHes)
                            action = "AddSubstation";
                        if (request.Code == MdmCommandCode.UpdateSubstationToHes)
                            action = "UpdateSubstation";
                        if (request.Code == MdmCommandCode.RemoveSubstationFromHes)
                            action = "RemoveSubstation";
                        if (request.Code == MdmCommandCode.AddTransformerToHes)
                            action = "AddTransformerToSubstation";
                        if (request.Code == MdmCommandCode.RemoveTransformerFromHes)
                            action = "RemoveTransformer";
                        if (request.Code == MdmCommandCode.AddSupplyPointToTransformerLinkToHes)
                            action = "AddSupplyPointToTransformer";
                        if (request.Code == MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes)
                            action = "RemoveSupplyPointFromTransformer";
                        if (request.Code == MdmCommandCode.AddLineToTransformerLinkToHes)
                            action = "AddLineToTransformer";
                        if (request.Code == MdmCommandCode.RemoveLineToTransformerLinkFromHes)
                            action = "RemoveLineFromTransformer";
                    }
                    break;
            }

            return (expectedQueueName, xmlRequestCode, action);
        }

        private (MdmCommandOutcomeSource? mdmCommandOutcomeSource, QueueTextMessageV1 response) BuildCommandResponse(InternalStandAloneCommandV1 isaCmd, StandAloneCommandRequestV1 request, bool hesResult, FailureInfoV1 failureInfo)
        {
            MdmCommandOutcomeSource? mdmCommandOutcomeSource = null;
            QueueTextMessageV1 response = null;
            switch (request.Code)
            {
                case MdmCommandCode.AddSupplyPointToHes:
                case MdmCommandCode.UpdateSupplyPointToHes:
                case MdmCommandCode.RemoveSupplyPointFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.SupplyPointResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildSupplyPointResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointResponse;
                    }
                    break;

                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildSupplyPointMeterInventoryResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationSupplyPointMeterInventoryResponse;
                    }
                    break;

                case MdmCommandCode.AddDeviceToHes:
                case MdmCommandCode.UpdateDeviceToHes:
                case MdmCommandCode.RemoveDeviceFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.MeterResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildMeterResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationMeterResponse;
                    }
                    break;

                case MdmCommandCode.AddWorkForceOperatorToHes:
                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.OperatorResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildOperatorResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationOperatorResponse;
                    }
                    break;

                case MdmCommandCode.AddOperationalUnitToHes:
                case MdmCommandCode.UpdateOperationalUnitToHes:
                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.OperationalUnitResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildOperationalUnitResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationOperationalUnitResponse;
                    }
                    break;

                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                case MdmCommandCode.AddLineToTransformerLinkToHes:
                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    {
                        response = new QueueTextMessageV1()
                        {
                            QueueName = StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName,
                            Value = SampleStandardHesIntegration.BuildLowVoltageNetworkInventoryResponseRawValue(isaCmd.HesCommand.HesTicket.Value.ToString(), hesResult, failureInfo),
                        };
                        mdmCommandOutcomeSource = MdmCommandOutcomeSource.StandardXmlHesIntegrationLowVoltageNetworkInventoryResponse;
                    }
                    break;
            }

            return (mdmCommandOutcomeSource, response);
        }

        private async Task<string> Erp_StandardHesIntegration_WorkFlow_Async(IMdmUnitOfWork uow, TerranovaWorkForceV1WebApiClientMock wacTerranovaWorkForce, bool hesResult, CompanyMainInfoV1 setupCompany, string setupIdn, StandAloneCommandRequestV1 request, MdmCommandTargetKind targetKind, MdmHesPluginKind hesPluginKind, CancellationToken cancellationToken, AtlanticaQueuesV1UnitOfWork uowAtlantica = null, ConcurrentQueue<QueueCommandV1> sendQueue = null)
        {
            var cmdSettings = request.Code.GetCommandCodeSettings();

            CleanUpDbTables(uow, "M_SCMD", "M_CMD");

            switch (request.ErpCode)
            {
                case MdmErpCode.TerranovaWorkForce:
                default:
                    {
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");
                    }
                    break;
            }

            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var serviceCmd = BuildCommandServiceWithFakeEipAuthToken(uow, repoCommands, null, null, wacTerranovaWorkForce, repoStandardHesIntegrationXml);

            TrnDataOutcome<StandAloneCommandMainInfoV1> enqueued = serviceCmd.EnqueueForExternalApi(request);
            var command = enqueued.Data;
            string standAlonecommandId = command.Id;

            AssertTrue(enqueued.Info.Status == TrnDataOutcomeStatus.Success);
            ValidateEnqueueCommand(setupCompany, request, command);

            var filters = new StandAloneCommandV1Filters() { };
            var settings = new TrnSearchSettingsV1();

            var commands = serviceCmd.SearchForWebStandAloneCommands(filters, settings);

            AssertTrue(commands.Count == 1);
            ValidateCommand(setupCompany, request, commands.First());

            var isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            if (cmdSettings.IsValidationNeeded)
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.New);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }
            else
            {
                ValidateCommand(setupCompany, request, isaCmd);
                AssertTrue(isaCmd.Status == MdmStandAloneCommandStatus.Validated);
                AssertTrue(isaCmd.HesCommand?.Id.IsNullOrEmpty() ?? true);
            }

            await StandardHesIntegration_FromValidationToProcessOutcome_CommandWithoutPublishWorkFlow_Async(standAlonecommandId, request, hesResult, targetKind, uow, repoStandardHesIntegrationXml, repoCommands, serviceCmd, hesPluginKind, cancellationToken, uowAtlantica, sendQueue)
                .ConfigureAwait(false);

            isaCmd = serviceCmd.LoadForStandAloneCommandExtended(standAlonecommandId);

            AssertTrue(isaCmd.ErpCommunicationStatus == MdmCommandErpCommunicationStatus.New);

            await ErpCommunicationWorkFlowAsync(serviceCmd, standAlonecommandId, wacTerranovaWorkForce, cancellationToken).ConfigureAwait(false);

            return standAlonecommandId;
        }
    }
}
