using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class CommandV1StandardHesIntegrationRepositoryTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> CommandV1HesStandardIntegrationRepositoryTestData()
        {
            yield return new object[] { MdmWorkOrderExecutionMode.Remote, null };
            yield return new object[] { MdmWorkOrderExecutionMode.Remote, "workorders/customermanagementorders/requests,CMO_REQ_11" };
            yield return new object[] { MdmWorkOrderExecutionMode.WorkForce, null };
            yield return new object[] { MdmWorkOrderExecutionMode.WorkForce, "workorders/customermanagementorders/requests,CMO_REQ_11" };
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreateAccountTransferRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderAccountTransferElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.AccountTransfer,
                        MdmCommandCode.AccountTransfer,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreatSupplyActivationRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSupplyActivationElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.SupplyActivation,
                        MdmCommandCode.SupplyActivation,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreatSupplyActivationPostArrearageRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.SupplyActivationPostArrearage,
                        MdmCommandCode.SupplyActivationPostArrearage,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }


        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreatSupplyDisconnectionRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSupplyDisconnectionElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 0,
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.SupplyDisconnection,
                        MdmCommandCode.SupplyDisconnection,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }


        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreatSupplyDisconnectionForArrearageRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;
                    
                    var content = new WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 0,
                        SupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.SupplyDisconnectionForArrearage,
                        MdmCommandCode.SupplyDisconnectionForArrearage,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreatSupplyReductionForArrearageRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSupplyReductionForArrearageElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 50,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.SupplyReductionForArrearage,
                        MdmCommandCode.SupplyReductionForArrearage,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateInstallationRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderInstallationElectricContentExtendedV1()
                    {
                        ExpectedMeterCode = MdmElectricMeterCode.GIST,
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        null,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.Installation,
                        MdmCommandCode.Installation,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateRemovalRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderRemovalElectricContentExtendedV1()
                    {
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.Removal,
                        MdmCommandCode.Removal,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreateContractDataVariationsRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderContractDataVariationsElectricContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.ContractDataVariations,
                        MdmCommandCode.ContractDataVariations,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreateDeviceReprogrammingRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new DeviceReprogrammingElectricCommandContentExtendedV1()
                    {
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.DeviceReprogramming,
                        MdmCommandCode.DeviceReprogramming,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreateDeviceDisplayReprogrammingRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new DeviceDisplayReprogrammingElectricCommandContentExtendedV1()
                    {
                        DeviceDisplayCode = "DC",
                        PegiCode = "PEGI123",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.DeviceReprogramming,
                        MdmCommandCode.DeviceDisplayReprogramming,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Theory, MemberData(nameof(CommandV1HesStandardIntegrationRepositoryTestData))]
        public void CommandV1HesStandardIntegrationRepository_CreateTariffReprogrammingRequest_OnlyMandatoryParameters(MdmWorkOrderExecutionMode executionMode, string serverFeatures)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new TariffReprogrammingElectricCommandContentExtendedV1()
                    {
                        TariffCode = "423424",
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.DeviceReprogramming,
                        MdmCommandCode.TariffReprogramming,
                        content.SerializeAsJson(uow.Context),
                        executionMode,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, serverFeatures);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateDiagnosticsResetRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new DiagnosticsResetElectricCommandContentExtendedV1()
                    {
                       
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.DeviceReprogramming,
                        MdmCommandCode.DiagnosticsReset,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateSubstitutionRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSubstitutionElectricContentExtendedV1()
                    {
                        ExpectedMeterCode = MdmElectricMeterCode.GIST,
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.Substitution,
                        MdmCommandCode.Substitution,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }

        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateSubstitution1G2GRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderSubstitutionElectricContentExtendedV1()
                    {
                        ExpectedMeterCode = MdmElectricMeterCode.GEMIS,
                        DisconnectableSupply = true,
                        ReductionFactor = 100,
                        SupplyStatus = MdmSupplyStatus.Activated,
                        AvailablePowerT1 = 3000,
                        AvailablePowerT2 = 3000,
                        AvailablePowerT3 = 3000,
                        AvailablePowerT4 = 3000,
                        AvailablePowerT5 = 3000,
                        AvailablePowerT6 = 3000,
                        EngagedPowerT1 = 3000,
                        EngagedPowerT2 = 3000,
                        EngagedPowerT3 = 3000,
                        EngagedPowerT4 = 3000,
                        EngagedPowerT5 = 3000,
                        EngagedPowerT6 = 3000,
                        TariffCode = "423424",
                        Tsen = 1,
                        BidirectionalSupply = true,
                        ReadingDay = 1,
                        ReadingMonth = 1,
                        ReadingRecurrence = 12,
                        BillingPeriodicity = 1,
                        BillingStartDate = new DateTime(2023, 1, 1, 0, 0, 0),
                        CalendarCode = "it",
                        DeviceDisplayCode = "DC",
                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.Substitution,
                        MdmCommandCode.Substitution,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);
                    command.HesProtocolCode = "ENEL_1G_GISM";

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }


        [Fact]
        public void CommandV1HesStandardIntegrationRepository_CreateCompleteMeasuresReadingRequest_OnlyMandatoryParameters()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional((inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;

                    var content = new WorkOrderDataReadingElectricContentExtendedV1()
                    {

                    };

                    SetupTestEnvironment(SampleORM.SampleIDN, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(
                        SampleORM.SampleCODUTE,
                        SampleORM.SampleCODMSE,
                        DateTime.Now,
                        DateTime.Now.AddDays(2),
                        MdmServiceKind.Electric,
                        MdmWorkOrderCode.DataReading,
                        MdmCommandCode.CompleteMeasuresReading,
                        content.SerializeAsJson(uow.Context),
                        MdmWorkOrderExecutionMode.WorkForce,
                        null,
                        null,
                        null);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);

                    inTransaction.Cancel = true;
                }));
            }
        }


        [Theory]
        [ClassData(typeof(MeterRequestCreateForStandardHesIntegrationTheoryData))]
        public void MeterRequest_Create(MeterRequestCreateSampleData sampleData)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                Type outcomeType = null;

                uow.Transactional(inTransaction =>
                {
                    CompanyV1 sampleCompany = null;
                    CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration = null;
                    StandardHesIntegrationV1XmlRepository repoXml = null;
                    string jsonRawContent = null;

                    SetupTestEnvironment(sampleData.CompanyInternalId, ref sampleCompany, ref repoCommandStandardHesIntegration, ref repoXml, uow);

                    var addDevHes = new AddDeviceToHesCommandContentExtendedV1()
                    {
                        DeviceStatusKind = sampleData.DeviceStatus,
                    };
                    jsonRawContent = addDevHes.SerializeAsJson(uow.Context);

                    uow.Logger.WriteInfo($"CommandV1HesStandardIntegrationRepository_MeterRequest_Create: parsing JSON: {jsonRawContent}");

                    InternalCommandHesV1 command = SampleStandardHesIntegration.BuildInternalCommandHes(null, sampleData.MeterSerialNumber, null, DateTime.Now.AddDays(1), MdmServiceKind.Electric, MdmWorkOrderCode.HesUpdate, MdmCommandCode.AddDeviceToHes, jsonRawContent);

                    QueueCommandV1 queueCommand = repoCommandStandardHesIntegration.Enqueue(command, null);

                    try
                    {
                        StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(queueCommand.EnqueuingResponse.RequestContent.Raw);
                        outcomeType = command.GetType();
                    }
                    catch (Exception ex)
                    {
                        outcomeType = ex.GetType();
                    }

                    inTransaction.Cancel = true;
                });

                Assert.Equal(outcomeType, sampleData.ExpectedType);
            }
        }

        public static IEnumerable<object[]> ValidateXmlToBeSent_Data()
        {
            yield return new object[] { "(CMO) CustomerManagementOrderRequest Create Substitution", StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2022-12-30T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0 CustomerManagementOrderRequest-1.0.xsd\"><tm:Create><tm:WorkOrderCode>Substitution</tm:WorkOrderCode><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:SupplyPointGroup>001</tm:SupplyPointGroup><tm:ExecutionMode>WorkForce</tm:ExecutionMode><tm:StartDate>2023-01-01T00:00:00</tm:StartDate><tm:DueDate>2023-01-04T00:00:00</tm:DueDate><tm:ExternalId>CMO-01-01</tm:ExternalId><tm:WorkForceInfo><tm:PositionAddress>Via Siria 96</tm:PositionAddress><tm:PositionMunicipality>Grosseto</tm:PositionMunicipality><tm:OperatorId>24211TG127YUSAYU</tm:OperatorId><tm:OperationalUnitId>2144231421</tm:OperationalUnitId><tm:AppointmentDate>2023-01-01T11:30:00</tm:AppointmentDate><tm:CustomerPhoneNumber>+393334455666</tm:CustomerPhoneNumber><tm:OperatorNotes>Notes for the operator</tm:OperatorNotes></tm:WorkForceInfo><tm:Substitution><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:ExpectedMeterType>GISS</tm:ExpectedMeterType><tm:ExpectedMeterSerialNumber>14T9M5C0000000002</tm:ExpectedMeterSerialNumber><tm:PrimaryElementRatioTransformer>125</tm:PrimaryElementRatioTransformer><tm:SecondaryElementRatioTransformer>5</tm:SecondaryElementRatioTransformer><tm:DisconnectableSupply>true</tm:DisconnectableSupply><tm:ReductionFactor>100</tm:ReductionFactor><tm:SupplyStatus>Activated</tm:SupplyStatus><tm:BidirectionalSupply>false</tm:BidirectionalSupply><tm:Powers><tm:EngagedPowerT1>3</tm:EngagedPowerT1><tm:EngagedPowerT2>3</tm:EngagedPowerT2><tm:EngagedPowerT3>3</tm:EngagedPowerT3><tm:EngagedPowerT4>3</tm:EngagedPowerT4><tm:EngagedPowerT5>3</tm:EngagedPowerT5><tm:EngagedPowerT6>3</tm:EngagedPowerT6><tm:AvailablePowerT1>3.3</tm:AvailablePowerT1><tm:AvailablePowerT2>3.3</tm:AvailablePowerT2><tm:AvailablePowerT3>3.3</tm:AvailablePowerT3><tm:AvailablePowerT4>3.3</tm:AvailablePowerT4><tm:AvailablePowerT5>3.3</tm:AvailablePowerT5><tm:AvailablePowerT6>3.3</tm:AvailablePowerT6></tm:Powers><tm:Tariffs><tm:TariffCode>TARCODE1</tm:TariffCode><tm:WeeklyConfigurations><tm:Monday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Monday><tm:Tuesday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Tuesday><tm:Wednesday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Wednesday><tm:Thursday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Thursday><tm:Friday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Friday><tm:Saturday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Saturday><tm:Sunday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Sunday><tm:Holiday><tm:TariffConfiguration><tm:TariffId>1</tm:TariffId><tm:EndOfTariffHour>12</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration><tm:TariffConfiguration><tm:TariffId>2</tm:TariffId><tm:EndOfTariffHour>0</tm:EndOfTariffHour><tm:EndOfTariffMinutes>0</tm:EndOfTariffMinutes></tm:TariffConfiguration></tm:Holiday></tm:WeeklyConfigurations></tm:Tariffs><tm:PegiCode>001</tm:PegiCode><tm:Tsen>1</tm:Tsen><tm:CalendarCode>ITCAL</tm:CalendarCode><tm:ReadingDay>31</tm:ReadingDay><tm:ReadingMonth>1</tm:ReadingMonth><tm:ReadingRecurrence>1</tm:ReadingRecurrence><tm:SupplyStartDate>2023-01-01T00:00:00</tm:SupplyStartDate><tm:SupplyEndDate>2099-12-31T00:00:00</tm:SupplyEndDate><tm:BillingStartDate>2023-01-01T00:00:00</tm:BillingStartDate><tm:BillingPeriodicity>1</tm:BillingPeriodicity><tm:DeviceDisplay><tm:DisplayCode>DISPCODE01</tm:DisplayCode><tm:CustomMessages><tm:CustomMessage1>Message 1</tm:CustomMessage1><tm:CustomMessage2>Message 2</tm:CustomMessage2><tm:CustomMessage3>Message 3</tm:CustomMessage3><tm:CustomMessage4>Message 4</tm:CustomMessage4><tm:CustomMessage5>Message 5</tm:CustomMessage5></tm:CustomMessages><tm:TraderDescription>Trader</tm:TraderDescription><tm:TraderPhoneNumber>22233444556</tm:TraderPhoneNumber><tm:CustomerCode>23134</tm:CustomerCode><tm:SupplyContractStartDate>2023-01-01T00:00:00</tm:SupplyContractStartDate><tm:MessageMode>Visualization</tm:MessageMode></tm:DeviceDisplay></tm:Substitution></tm:Create></tm:CustomerManagementOrderRequest>" };
            yield return new object[] { "(CMO) CustomerManagementOrderRequest Create Substitution With only mandatory parameters", StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:Action=\"Create\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0 CustomerManagementOrderRequest-1.0.xsd\"><tm:Create><tm:WorkOrderCode>Substitution</tm:WorkOrderCode><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:ExecutionMode>WorkForce</tm:ExecutionMode><tm:StartDate>2023-01-01T00:00:00</tm:StartDate><tm:DueDate>2023-01-04T00:00:00</tm:DueDate><tm:Substitution><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:ExpectedMeterType>GISS</tm:ExpectedMeterType><tm:DisconnectableSupply>true</tm:DisconnectableSupply><tm:ReductionFactor>100</tm:ReductionFactor><tm:SupplyStatus>Activated</tm:SupplyStatus><tm:BidirectionalSupply>false</tm:BidirectionalSupply><tm:Powers><tm:EngagedPowerT1>3</tm:EngagedPowerT1><tm:EngagedPowerT2>3</tm:EngagedPowerT2><tm:EngagedPowerT3>3</tm:EngagedPowerT3><tm:EngagedPowerT4>3</tm:EngagedPowerT4><tm:EngagedPowerT5>3</tm:EngagedPowerT5><tm:EngagedPowerT6>3</tm:EngagedPowerT6><tm:AvailablePowerT1>3.3</tm:AvailablePowerT1><tm:AvailablePowerT2>3.3</tm:AvailablePowerT2><tm:AvailablePowerT3>3.3</tm:AvailablePowerT3><tm:AvailablePowerT4>3.3</tm:AvailablePowerT4><tm:AvailablePowerT5>3.3</tm:AvailablePowerT5><tm:AvailablePowerT6>3.3</tm:AvailablePowerT6></tm:Powers><tm:Tariffs><tm:TariffCode>TARCODE1</tm:TariffCode></tm:Tariffs><tm:Tsen>1</tm:Tsen><tm:CalendarCode>ITCAL</tm:CalendarCode><tm:ReadingDay>31</tm:ReadingDay><tm:ReadingMonth>1</tm:ReadingMonth><tm:ReadingRecurrence>1</tm:ReadingRecurrence><tm:BillingStartDate>2023-01-01T00:00:00</tm:BillingStartDate><tm:BillingPeriodicity>1</tm:BillingPeriodicity><tm:DeviceDisplay><tm:DisplayCode>DISPCODE01</tm:DisplayCode></tm:DeviceDisplay></tm:Substitution></tm:Create></tm:CustomerManagementOrderRequest>" };
            yield return new object[] { "(CMO) CustomerManagementOrderRequest Cancel", StandardHesIntegrationQueueKind.CustomerManagementOrderRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderRequest tm:RequestId=\"091caeec-4578-4568-ad2a-21fbb5001er1\" tm:RequestTimestamp=\"2022-12-30T12:00:00\" tm:Action=\"Cancel\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0 CustomerManagementOrderRequest-1.0.xsd\"><tm:Cancel><tm:WorkOrderCode>Substitution</tm:WorkOrderCode><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId></tm:Cancel></tm:CustomerManagementOrderRequest>" };

            yield return new object[] { "(RRO) ReadingOrderRequest Create", StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2022-12-30T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/requests/1.0 ReadingOrderRequest-1.0.xsd\"><tm:Create tm:OrdersCount=\"2\"><tm:Order tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c51\"><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:ExecutionMode>Auto</tm:ExecutionMode><tm:StartDate>2023-01-01T00:00:00</tm:StartDate><tm:DueDate>2023-01-04T00:00:00</tm:DueDate><tm:ReadingPeriod>LastBillingPeriod</tm:ReadingPeriod><tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity><tm:PhysicalQuantity>ExportedActiveEnergy</tm:PhysicalQuantity><tm:ExternalId>REA-01-01</tm:ExternalId></tm:Order><tm:Order tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c52\"><tm:SupplyPointCode>IT005E00000002</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000002</tm:MeterSerialNumber><tm:ExecutionMode>Auto</tm:ExecutionMode><tm:StartDate>2023-01-01T00:00:00</tm:StartDate><tm:DueDate>2023-01-04T00:00:00</tm:DueDate><tm:ReadingPeriod>LastBillingPeriod</tm:ReadingPeriod><tm:PhysicalQuantity>ImportedActiveEnergy</tm:PhysicalQuantity><tm:ExternalId>REA-01-02</tm:ExternalId></tm:Order></tm:Create></tm:ReadingOrderRequest>" };
            yield return new object[] { "(RRO) ReadingOrderRequest Cancel", StandardHesIntegrationQueueKind.ReadingOrderRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:ReadingOrderRequest tm:RequestId=\"091caeec-4578-4568-ad2a-21fbb5001er1\" tm:RequestTimestamp=\"2022-12-30T12:00:00\" tm:Action=\"Cancel\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/readingorders/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/readingorders/requests/1.0 ReadingOrderRequest-1.0.xsd\"><tm:Cancel tm:OrdersCount=\"2\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c51</tm:RequestId><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c52</tm:RequestId></tm:Cancel></tm:ReadingOrderRequest>" };

            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create AddLineToTransformer", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"AddSupplyPointToTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:AddLineToTransformer><tm:LineExternalId>2312321132</tm:LineExternalId><tm:LineCode>L01</tm:LineCode><tm:TransformerExternalId>1232132131</tm:TransformerExternalId><tm:TransformerCode>01</tm:TransformerCode></tm:AddLineToTransformer></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create AddSubstation", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"AddSubstation\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:AddSubstation><tm:SubstationExternalId>0000558888</tm:SubstationExternalId><tm:SubstationCode>01</tm:SubstationCode><tm:SubstationDescription>Cabina Hes A</tm:SubstationDescription><tm:GeographicalAreaCode>IT</tm:GeographicalAreaCode><tm:Location>Ubicazione cabina</tm:Location><tm:Street>Via Siria</tm:Street><tm:HouseNumber>96</tm:HouseNumber><tm:NormativeArea>Normative Area</tm:NormativeArea></tm:AddSubstation></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create RemoveSupplyPointFromTransformer", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveSupplyPointFromTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:RemoveSupplyPointFromTransformer><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:TransformerExternalId>1232132131</tm:TransformerExternalId></tm:RemoveSupplyPointFromTransformer></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create RemoveLineFromTransformer", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveLineFromTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:RemoveLineFromTransformer><tm:LineExternalId>2312321132</tm:LineExternalId></tm:RemoveLineFromTransformer></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create AddTransformerToSubstation", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"AddTransformerToSubstation\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:AddTransformerToSubstation><tm:TransformerExternalId>1232132131</tm:TransformerExternalId><tm:TransformerCode>01</tm:TransformerCode><tm:TransformerTechnology>ST</tm:TransformerTechnology><tm:SubstationExternalId>0000558888</tm:SubstationExternalId></tm:AddTransformerToSubstation></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create AddSupplyPointToTransformer", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"AddSupplyPointToTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:AddSupplyPointToTransformer><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:Feeder>Feeder</tm:Feeder><tm:NetworkConnectionPoint>112</tm:NetworkConnectionPoint><tm:XCoordinate>9.47564</tm:XCoordinate><tm:YCoordinate>46.13739</tm:YCoordinate><tm:TransformerExternalId>1232132131</tm:TransformerExternalId></tm:AddSupplyPointToTransformer></tm:LowVoltageNetworkInventoryRequest> " };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create xxxxxxxxxxx", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveSubstation\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:RemoveSubstation><tm:SubstationExternalId>0000558888</tm:SubstationExternalId></tm:RemoveSubstation></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create xxxxxxxxxxxxxxxxxxxxx", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveSupplyPointFromTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:RemoveSupplyPointFromTransformer><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:TransformerExternalId>1232132131</tm:TransformerExternalId></tm:RemoveSupplyPointFromTransformer></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create RemoveTransformer", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveTransformer\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:RemoveTransformer><tm:TransformerExternalId>1232132131</tm:TransformerExternalId></tm:RemoveTransformer></tm:LowVoltageNetworkInventoryRequest>" };
            yield return new object[] { "(LVN) LowVoltageNetworkInventoryRequest Create UpdateSubstation", StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:LowVoltageNetworkInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"UpdateSubstation\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/lowvoltagenetwork/inventory/requests/1.0 LowVoltageNetworkInventoryRequest-1.0.xsd\"><tm:UpdateSubstation><tm:SubstationExternalId>0000558888</tm:SubstationExternalId><tm:SubstationCode>01</tm:SubstationCode><tm:SubstationDescription>Cabina Hes A</tm:SubstationDescription><tm:GeographicalAreaCode>IT</tm:GeographicalAreaCode><tm:Location>Nuova ubicazione cabina</tm:Location><tm:Street>Via Siria</tm:Street><tm:HouseNumber>97</tm:HouseNumber></tm:UpdateSubstation></tm:LowVoltageNetworkInventoryRequest>" };

            yield return new object[] { "(UWO) UnplannedOrderResponse Success", StandardHesIntegrationQueueKind.UnplannedOrderResponse_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:UnplannedOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\"	tm:CompanyCode=\"0001\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"	xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/responses/1.0 UnplannedOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:UnplannedOrderResponse>" };
            yield return new object[] { "(UWO) UnplannedOrderResponse Failed", StandardHesIntegrationQueueKind.UnplannedOrderResponse_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:UnplannedOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/unplannedorders/responses/1.0 UnplannedOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Failed</tm:Outcome><tm:ErrorCode>GE01</tm:ErrorCode><tm:ErrorMessage>Non-compliant XML</tm:ErrorMessage></tm:UnplannedOrderResponse>" };

            yield return new object[] { "(SUP) Masterfiles SupplyPoints Create", StandardHesIntegrationQueueKind.SupplyPointRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"    xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/requests/1.0 SupplyPointRequest-1.0.xsd\"><tm:Create><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:SupplyPointRole>Output</tm:SupplyPointRole><tm:LineExternalId>2312321132</tm:LineExternalId><tm:SupplyPointGroup>000001</tm:SupplyPointGroup>  <tm:PositionAddress>Via Siria 96</tm:PositionAddress><tm:PositionMunicipality>Grosseto</tm:PositionMunicipality></tm:Create></tm:SupplyPointRequest>" };
            yield return new object[] { "(SUP) Masterfiles SupplyPoints Delete", StandardHesIntegrationQueueKind.SupplyPointRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Delete\" tm:CompanyCode=\"0001\"    xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/requests/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypoints/requests/1.0 SupplyPointRequest-1.0.xsd\"><tm:Delete>   <tm:SupplyPointCode>IT005E00000002</tm:SupplyPointCode></tm:Delete></tm:SupplyPointRequest>" };

            yield return new object[] { "(MET) Masterfiles Meters Create", StandardHesIntegrationQueueKind.MeterRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:MeterRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0 MeterRequest-1.0.xsd\"><tm:Create><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:MeterInventoryStatus>Available</tm:MeterInventoryStatus></tm:Create></tm:MeterRequest>" };
            yield return new object[] { "(MET) Masterfiles Meters Update", StandardHesIntegrationQueueKind.MeterRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:MeterRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Update\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0 MeterRequest-1.0.xsd\"><tm:Update><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:MeterInventoryStatus>Available</tm:MeterInventoryStatus></tm:Update></tm:MeterRequest>" };
            yield return new object[] { "(MET) Masterfiles Meters Delete", StandardHesIntegrationQueueKind.MeterRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:MeterRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Delete\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"    xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/meters/requests/1.0 MeterRequest-1.0.xsd\"><tm:Delete><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber></tm:Delete></tm:MeterRequest>" };

            yield return new object[] { "(SUPMET) Masterfiles SupplyPointMeterInventory AddMeterToSupplyPoint", StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"AddMeterToSupplyPoint\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0\"  xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0 SupplyPointMeterInventoryRequest-1.0.xsd\"><tm:AddMeterToSupplyPoint><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode>    <tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:InstallationDate>2023-01-01</tm:InstallationDate></tm:AddMeterToSupplyPoint></tm:SupplyPointMeterInventoryRequest>" };
            yield return new object[] { "(SUPMET) Masterfiles SupplyPointMeterInventory UpdateSupplyPointMeterInfo", StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryRequest    tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"UpdateSupplyPointMeterInfo\" tm:CompanyCode=\"0001\"     xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0 SupplyPointMeterInventoryRequest-1.0.xsd\">  <tm:UpdateSupplyPointMeterInfo><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:InstallationDate>2022-02-13</tm:InstallationDate><tm:RemovalDate>2023-01-01</tm:RemovalDate><tm:MeterStatus>Removed</tm:MeterStatus></tm:UpdateSupplyPointMeterInfo></tm:SupplyPointMeterInventoryRequest>" };
            yield return new object[] { "(SUPMET) Masterfiles SupplyPointMeterInventory RemoveMeterFromSupplyPoint", StandardHesIntegrationQueueKind.SupplyPointMeterInventoryRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:SupplyPointMeterInventoryRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"RemoveMeterFromSupplyPoint\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/supplypointmeterinventory/requests/1.0 SupplyPointMeterInventoryRequest-1.0.xsd\"><tm:RemoveMeterFromSupplyPoint><tm:SupplyPointCode>IT005E00000001</tm:SupplyPointCode><tm:MeterSerialNumber>14T9M5C0000000001</tm:MeterSerialNumber><tm:RemovalDate>2023-01-01</tm:RemovalDate></tm:RemoveMeterFromSupplyPoint></tm:SupplyPointMeterInventoryRequest>" };

            yield return new object[] { "(UOP) Masterfiles OperationalUnit Create", StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0 OperationalUnitRequest-1.0.xsd\"><tm:Create><tm:OperationalUnitId>24211TG127YUSAYU</tm:OperationalUnitId><tm:OperationalUnitDescription>Unità operativa interna</tm:OperationalUnitDescription><tm:OperationalUnitKind>Internal</tm:OperationalUnitKind></tm:Create></tm:OperationalUnitRequest>" };
            yield return new object[] { "(UOP) Masterfiles OperationalUnit Update", StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\"  tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Update\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0 OperationalUnitRequest-1.0.xsd\"><tm:Update><tm:OperationalUnitId>24211TG127YUSAYU</tm:OperationalUnitId><tm:OperationalUnitDescription>Unità operativa esterna</tm:OperationalUnitDescription><tm:OperationalUnitKind>External</tm:OperationalUnitKind></tm:Update></tm:OperationalUnitRequest>" };
            yield return new object[] { "(UOP) Masterfiles OperationalUnit Delete", StandardHesIntegrationQueueKind.OperationalUnitRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperationalUnitRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Delete\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operationalunits/requests/1.0 OperationalUnitRequest-1.0.xsd\"><tm:Delete><tm:OperationalUnitId>24211TG127YUSAYU</tm:OperationalUnitId></tm:Delete></tm:OperationalUnitRequest>" };

            yield return new object[] { "(OPE) Masterfiles Operator Create", StandardHesIntegrationQueueKind.OperatorRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Create\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0 OperatorRequest-1.0.xsd\"><tm:Create><tm:OperatorId>24211TG127YUSAYU</tm:OperatorId><tm:OperatorDescription>Mario Rossi</tm:OperatorDescription><tm:OperatorEmail>mario.rossi@terranovasoftware.eu</tm:OperatorEmail><tm:OperationalUnitId>00000001</tm:OperationalUnitId><tm:OperationalUnitId>00000002</tm:OperationalUnitId></tm:Create></tm:OperatorRequest>" };
            yield return new object[] { "(OPE) Masterfiles Operator Update", StandardHesIntegrationQueueKind.OperatorRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Update\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0 OperatorRequest-1.0.xsd\"><tm:Update><tm:OperatorId>24211TG127YUSAYU</tm:OperatorId><tm:OperatorDescription>Antonio Rossi</tm:OperatorDescription><tm:OperatorEmail>antonio.rossi@terranovasoftware.eu</tm:OperatorEmail><tm:OperationalUnitId>00000001</tm:OperationalUnitId></tm:Update></tm:OperatorRequest>" };
            yield return new object[] { "(OPE) Masterfiles Operator Delete", StandardHesIntegrationQueueKind.OperatorRequest_1_0, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><tm:OperatorRequest tm:RequestId=\"9b1caeec-0a17-4568-ad2a-21fbb5001c50\" tm:RequestTimestamp=\"2023-01-01T12:00:00\" tm:Action=\"Delete\" tm:CompanyCode=\"0001\" xmlns:tm=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/masterfiles/operators/requests/1.0 OperatorRequest-1.0.xsd\"><tm:Delete><tm:OperatorId>24211TG127YUSAYU</tm:OperatorId></tm:Delete></tm:OperatorRequest>" };
        }
        [Theory, MemberData(nameof(ValidateXmlToBeSent_Data))]
        public void StandardHesIntegrationV1Xml_ValidateXmlToBeSent(string testCaseName, StandardHesIntegrationQueueKind queueKind, string xmlMessage)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    StandardHesIntegrationQueueXmlInfo queueInfo = null;

                    try
                    {
                        queueInfo = StandardHesIntegrationV1XmlUtils.ValidateXmlToBeSent(xmlMessage);

                        if (queueInfo == null)
                            throw new OperationCanceledException("queueInfo is null");

                        if (queueInfo.Kind != queueKind)
                        {
                            throw new OperationCanceledException($"queue kind aspected:\"{queueKind}\" instead of \"{queueInfo.Kind}\"");
                        }
                    }
                    catch (Exception ex)
                    {
                        Assert.Fail($"testCaseName:\"{testCaseName}\" - invalid xml from queue:\"{queueKind}\", error: {ex.Message}");
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        private void SetupTestEnvironment(string companyInternalId, ref CompanyV1 sampleCompany, ref CommandV1HesStandardIntegrationRepository repoCommandStandardHesIntegration, ref StandardHesIntegrationV1XmlRepository repoXml, IMdmUnitOfWork uow)
        {
            sampleCompany = SampleDto.BuildSampleCompanyV1(companyInternalId, uow.Context);

            repoCommandStandardHesIntegration = SampleStandardHesIntegration.BuildCommandV1HesStandardIntegrationRepository(sampleCompany, uow);

            repoXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
        }
    }
}