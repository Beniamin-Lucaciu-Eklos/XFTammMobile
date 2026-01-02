using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class CommunicationsTraceLoggedV1ServiceTest : MdmNonParallelTester
    {
        private const string Override = "override";
        private static DateTime CommunicationTimestamp = new DateTime(2023, 10, 27, 15, 44, 30);
        private const string CommunicationStatusDetails = "test";
        private const string Url = "t3://jms_svil.asmterni.it:7003";
        private const string Address = "workorders/customermanagementorders/requests";
        private const string AdditionalInfo = "{\"outcome\":\"True\",\"errorMessage\":\"\"}";
        private const string CommunicationRawValue = "<?xml version=\"1.0\" encoding=\"utf-8\"?><CustomerManagementOrderRequest xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" d1p1:RequestId=\"628ecac3-6c23-4d80-a2c4-7f78968c6bb4\" d1p1:RequestTimestamp=\"2023-10-03T09:00:38\" d1p1:Action=\"Create\" xmlns:d1p1=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\" xmlns=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/requests/1.0\"><d1p1:Create><d1p1:WorkOrderCode>DeviceReprogramming</d1p1:WorkOrderCode><d1p1:SupplyPointCode>CODUTETEST000</d1p1:SupplyPointCode><d1p1:ExecutionMode>Remote</d1p1:ExecutionMode><d1p1:StartDate>2023-06-21T14:59:15</d1p1:StartDate><d1p1:DueDate>2023-07-06T08:59:15</d1p1:DueDate><d1p1:DeviceReprogramming><d1p1:MeterSerialNumber>03141418</d1p1:MeterSerialNumber><d1p1:DisconnectableSupply>false</d1p1:DisconnectableSupply><d1p1:ReductionFactor>15</d1p1:ReductionFactor><d1p1:SupplyStatus>Activated</d1p1:SupplyStatus><d1p1:BidirectionalSupply>false</d1p1:BidirectionalSupply><d1p1:Powers><d1p1:EngagedPowerT1>0.001</d1p1:EngagedPowerT1><d1p1:EngagedPowerT2>0.001</d1p1:EngagedPowerT2><d1p1:EngagedPowerT3>0.001</d1p1:EngagedPowerT3><d1p1:EngagedPowerT4>0.001</d1p1:EngagedPowerT4><d1p1:EngagedPowerT5>0.001</d1p1:EngagedPowerT5><d1p1:EngagedPowerT6>0.001</d1p1:EngagedPowerT6><d1p1:AvailablePowerT1>0.001</d1p1:AvailablePowerT1><d1p1:AvailablePowerT2>0.001</d1p1:AvailablePowerT2><d1p1:AvailablePowerT3>0.001</d1p1:AvailablePowerT3><d1p1:AvailablePowerT4>0.001</d1p1:AvailablePowerT4><d1p1:AvailablePowerT5>0.001</d1p1:AvailablePowerT5><d1p1:AvailablePowerT6>0.001</d1p1:AvailablePowerT6></d1p1:Powers><d1p1:Tariffs><d1p1:TariffCode>EDYM3FM</d1p1:TariffCode></d1p1:Tariffs><d1p1:PegiCode>ND</d1p1:PegiCode><d1p1:Tsen>1</d1p1:Tsen><d1p1:CalendarCode>it_cal</d1p1:CalendarCode><d1p1:ReadingDay>31</d1p1:ReadingDay><d1p1:ReadingMonth>1</d1p1:ReadingMonth><d1p1:ReadingRecurrence>1</d1p1:ReadingRecurrence><d1p1:SupplyStartDate>2001-01-01T00:00:00</d1p1:SupplyStartDate><d1p1:SupplyEndDate>2099-12-31T00:00:00</d1p1:SupplyEndDate><d1p1:BillingStartDate>2023-06-01T00:00:00</d1p1:BillingStartDate><d1p1:BillingPeriodicity>1</d1p1:BillingPeriodicity><d1p1:DeviceDisplay><d1p1:MessageMode>Visualization</d1p1:MessageMode></d1p1:DeviceDisplay></d1p1:DeviceReprogramming></d1p1:Create></CustomerManagementOrderRequest>";


        public static IEnumerable<object[]> QueueAtlanticaHesRequestTestData()
        {
            yield return new object[] { "filter new null", new CommunicationsTraceLoggedV1Filters(), true };

            yield return new object[] { "CommunicationId Equal Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationId = new TrnStringArrayFilter() { Value = new List<string>() { Override }, Mode = TrnFilterMode.Equal } }, true };

            yield return new object[] { "CompanyId Equal Ok", new CommunicationsTraceLoggedV1Filters() { CompanyId = new TrnStringArrayFilter() { Value = new List<string>() { Override }, Mode = TrnFilterMode.Equal } }, true };

            yield return new object[] { "ExternalSystem Equal Ok", new CommunicationsTraceLoggedV1Filters() { ExternalSystem = new TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem>() { Value = new List<MdmCommunicationsTraceExternalSystem>() { MdmCommunicationsTraceExternalSystem.AtlanticaHes }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "ExternalSystem Equal Ko", new CommunicationsTraceLoggedV1Filters() { ExternalSystem = new TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem>() { Value = new List<MdmCommunicationsTraceExternalSystem>() { MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "Technology Equal Ok", new CommunicationsTraceLoggedV1Filters() { Technology = new TrnEnumArrayFilter<MdmCommunicationsTraceTechnology>() { Value = new List<MdmCommunicationsTraceTechnology>() { MdmCommunicationsTraceTechnology.Queue }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "Technology Equal Ko", new CommunicationsTraceLoggedV1Filters() { Technology = new TrnEnumArrayFilter<MdmCommunicationsTraceTechnology>() { Value = new List<MdmCommunicationsTraceTechnology>() { MdmCommunicationsTraceTechnology.WebService }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "CommunicationTypeForQueueTechnology Equal Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationTypeForQueueTechnology = new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { Value = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "CommunicationTypeForQueueTechnology Equal Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationTypeForQueueTechnology = new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { Value = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "Direction Equal Ok", new CommunicationsTraceLoggedV1Filters() { Direction = new TrnEnumArrayFilter<MdmCommunicationsTraceDirection>() { Value = new List<MdmCommunicationsTraceDirection>() { MdmCommunicationsTraceDirection.Outcoming }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "Direction Equal Ko", new CommunicationsTraceLoggedV1Filters() { Direction = new TrnEnumArrayFilter<MdmCommunicationsTraceDirection>() { Value = new List<MdmCommunicationsTraceDirection>() { MdmCommunicationsTraceDirection.Incoming }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "CommunicationStatus Equal Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationStatus = new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus>() { Value = new List<MdmCommunicationsTraceCommunicationStatus>() { MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "CommunicationStatus Equal Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationStatus = new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus>() { Value = new List<MdmCommunicationsTraceCommunicationStatus>() { MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "ContentType Equal Ok", new CommunicationsTraceLoggedV1Filters() { ContentType = new TrnEnumArrayFilter<MdmCommunicationsTraceContentType>() { Value = new List<MdmCommunicationsTraceContentType>() { MdmCommunicationsTraceContentType.CustomerManagementOrder }, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "ContentType Equal Ko", new CommunicationsTraceLoggedV1Filters() { ContentType = new TrnEnumArrayFilter<MdmCommunicationsTraceContentType>() { Value = new List<MdmCommunicationsTraceContentType>() { MdmCommunicationsTraceContentType.LoadProfile }, Mode = TrnFilterMode.Equal } }, false };

            yield return new object[] { "CommunicationStatusDetails Equal Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationStatusDetails = new TrnStringFilter() { Value = CommunicationStatusDetails, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "CommunicationStatusDetails Equal Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationStatusDetails = new TrnStringFilter() { Value = CommunicationStatusDetails + "X", Mode = TrnFilterMode.Equal } }, false };
            yield return new object[] { "CommunicationStatusDetails Like Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationStatusDetails = new TrnStringFilter() { Value = CommunicationStatusDetails, Mode = TrnFilterMode.Like } }, true };
            yield return new object[] { "CommunicationStatusDetails Like Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationStatusDetails = new TrnStringFilter() { Value = CommunicationStatusDetails + "X", Mode = TrnFilterMode.Like } }, false };

            yield return new object[] { "Url Equal Ok", new CommunicationsTraceLoggedV1Filters() { Url = new TrnStringFilter() { Value = Url, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "Url Equal Ko", new CommunicationsTraceLoggedV1Filters() { Url = new TrnStringFilter() { Value = Url + "X", Mode = TrnFilterMode.Equal } }, false };
            yield return new object[] { "Url Like Ok", new CommunicationsTraceLoggedV1Filters() { Url = new TrnStringFilter() { Value = Url, Mode = TrnFilterMode.Like } }, true };
            yield return new object[] { "Url Like Ko", new CommunicationsTraceLoggedV1Filters() { Url = new TrnStringFilter() { Value = Url + "X", Mode = TrnFilterMode.Like } }, false };

            yield return new object[] { "Address Equal Ok", new CommunicationsTraceLoggedV1Filters() { Address = new TrnStringFilter() { Value = Address, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "Address Equal Ko", new CommunicationsTraceLoggedV1Filters() { Address = new TrnStringFilter() { Value = Address + "X", Mode = TrnFilterMode.Equal } }, false };
            yield return new object[] { "Address Like Ok", new CommunicationsTraceLoggedV1Filters() { Address = new TrnStringFilter() { Value = Address, Mode = TrnFilterMode.Like } }, true };
            yield return new object[] { "Address Like Ko", new CommunicationsTraceLoggedV1Filters() { Address = new TrnStringFilter() { Value = Address + "X", Mode = TrnFilterMode.Like } }, false };

            yield return new object[] { "CommunicationRawValue Equal Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationRawValue = new TrnStringFilter() { Value = CommunicationRawValue, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "CommunicationRawValue Equal Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationRawValue = new TrnStringFilter() { Value = CommunicationRawValue + "X", Mode = TrnFilterMode.Equal } }, false };
            yield return new object[] { "CommunicationRawValue Like Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationRawValue = new TrnStringFilter() { Value = CommunicationRawValue, Mode = TrnFilterMode.Like } }, true };
            yield return new object[] { "CommunicationRawValue Like Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationRawValue = new TrnStringFilter() { Value = CommunicationRawValue + "X", Mode = TrnFilterMode.Like } }, false };

            yield return new object[] { "AdditionalInfo Equal Ok", new CommunicationsTraceLoggedV1Filters() { AdditionalInfo = new TrnStringFilter() { Value = AdditionalInfo, Mode = TrnFilterMode.Equal } }, true };
            yield return new object[] { "AdditionalInfo Equal Ko", new CommunicationsTraceLoggedV1Filters() { AdditionalInfo = new TrnStringFilter() { Value = AdditionalInfo + "X", Mode = TrnFilterMode.Equal } }, false };
            yield return new object[] { "AdditionalInfo Like Ok", new CommunicationsTraceLoggedV1Filters() { AdditionalInfo = new TrnStringFilter() { Value = AdditionalInfo, Mode = TrnFilterMode.Like } }, true };
            yield return new object[] { "AdditionalInfo Like Ko", new CommunicationsTraceLoggedV1Filters() { AdditionalInfo = new TrnStringFilter() { Value = AdditionalInfo + "X", Mode = TrnFilterMode.Like } }, false };

            yield return new object[] { "CommunicationTimestamp GreaterOrEqual Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { Value = CommunicationTimestamp, Mode = TrnFilterMode.GreaterOrEqual } }, true };
            yield return new object[] { "CommunicationTimestamp GreaterOrEqual Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { Value = CommunicationTimestamp.AddSeconds(1), Mode = TrnFilterMode.GreaterOrEqual } }, false };

            yield return new object[] { "CommunicationTimestamp LesserOrEqual Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { Value = CommunicationTimestamp, Mode = TrnFilterMode.LesserOrEqual } }, true };
            yield return new object[] { "CommunicationTimestamp LesserOrEqual Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { Value = CommunicationTimestamp.AddSeconds(-1), Mode = TrnFilterMode.LesserOrEqual } }, false };

            yield return new object[] { "CommunicationTimestamp Between Ok", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { FromValue = CommunicationTimestamp, ToValue = CommunicationTimestamp, Mode = TrnFilterMode.Between } }, true };
            yield return new object[] { "CommunicationTimestamp Between Ko", new CommunicationsTraceLoggedV1Filters() { CommunicationTimestamp = new TrnDateTimeFilter() { FromValue = CommunicationTimestamp.AddSeconds(-1), ToValue = CommunicationTimestamp.AddSeconds(-1), Mode = TrnFilterMode.Between } }, false };
        }

        [Theory, MemberData(nameof(QueueAtlanticaHesRequestTestData))]
        public void CommunicationsTraceLoggedTest_SearchForExtendedForApi(string testDescription, CommunicationsTraceLoggedV1Filters filters, bool foundItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCOMTRACE");

                        CreateDataForTestIntoDB(uow);

                        var service = BuildCommunicationsTraceLoggedV1Service(uow);

                        var settings = new TrnSearchSettingsV1();

                        // ovrerride Id and CompanyId filters value
                        var overrideCommunicationIdFilter = filters.CommunicationId.IsApplicable() && foundItem && filters.CommunicationId.Value.Contains(Override);
                        var overrideCompanyIdFilter = filters.CompanyId.IsApplicable() && foundItem && filters.CompanyId.Value.Contains(Override);
                        if (overrideCommunicationIdFilter || overrideCompanyIdFilter)
                        {
                            var internalCTLoggingItem = service.Search(new CommunicationsTraceLoggedV1Filters())[0];

                            if (overrideCommunicationIdFilter)
                                filters.CommunicationId.Value = new List<string>() { internalCTLoggingItem.CommunicationId };

                            if (overrideCompanyIdFilter)
                                filters.CompanyId.Value = new List<string>() { internalCTLoggingItem.CompanyId };
                        }

                        var outcome = service.SearchForExtendedForApi(filters, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        if (foundItem)
                        {
                            Assert.True(outcome.Data.Count == 1);
                        }
                        else
                        {
                            Assert.True(outcome.Data.Count == 0);
                        }

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, $"{testDescription} - {ex.Message}");
                }
            }
        }

        [Fact]
        public void CommunicationsTraceLoggedTest_LoadForExtendedForApi()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCOMTRACE");

                        CreateDataForTestIntoDB(uow);

                        var service = BuildCommunicationsTraceLoggedV1Service(uow);

                        var settings = new TrnSearchSettingsV1();

                        var internalCTLoggingItem = service.Search(new CommunicationsTraceLoggedV1Filters())[0];

                        var outcome = service.LoadForExtendedForApi(internalCTLoggingItem.CommunicationId, settings);

                        Assert.True(outcome.Info.Status == TrnDataOutcomeStatus.Success);

                        Assert.True(outcome.Info.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        public static IEnumerable<object[]> QueueEnelTwoBeatTestData()
        {
            yield return new object[] { "jms/foreign/PublishDCStandardOutputQueue", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishDailyClosureList xmlns:ns2=\"http://twobeat.enel.com/publishdailyclosure/types/1.0\" ns2:responseListIdentifier=\"c0b85f28561bdac4\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2020-02-10T04:08:38.000+01:00\" >\t<ns2:publishDailyClosure ns2:meterSerialNumber=\"08T9M5C2416606112\" ns2:supplyPointId=\"IT005E00131959\" ns2:itemId=\"1\" ns2:replyId=\"8316\" ns2:result=\"OK\" ns2:readDate=\"2020-02-10T00:33:31.000+01:00\" ns2:energyType=\"D1\" ns2:dataValidation=\"A\" ns2:timestamp=\"2020-02-10T04:08:38.000+01:00\"><ns2:samples ns2:sampleDate=\"2020-02-09T00:00:00.000+01:00\" ns2:sampleValues=\"987260$1223567$0$0$0$0$2210827\" ns2:idpmd=\"113\" ns2:idpmdDate=\"2020-02-09T21:17:13.000+01:00\" ns2:adpmd=\"428$844$0$0$0$0\"/></ns2:publishDailyClosure></ns2:publishDailyClosureList>" };
        }

        [Theory, MemberData(nameof(QueueEnelTwoBeatTestData))]
        public void CommunicationsTraceLoggedTest_EnqueueExceedMaxBufferSize(string queueName, string xmlMessage)
        {
            using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(uowQueues))
            {
                try
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_MDMCFG", "M_MDMCOMTRACE");

                        var repo = new CommunicationsTraceLoggedV1DbRepository();
                        var service = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };

                        // parameter
                        var url = SampleEnelTwoBeat.SERVER_URL_2BUR;

                        SampleDto.CreateSampleTracesSettings(uow, MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes, MdmCommunicationsTraceTechnology.Queue, MdmCommunicationsTraceDirection.Incoming, MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred, MdmCommunicationsTraceContentType.Reading, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish);
                        uow.Traces.ForceReloadFromDatabase(uow);

                        var svcEnelTwoBeat = BuildEnelTwoBeatV1Service(uowQueues);

                        for (int i = 0; i < MdmTracesInternalCommunicationsSettings.DefaultMaxBufferSize + 5; i++)
                        {
                            var message = new QueueTextMessageV1()
                            {
                                QueueName = queueName,
                                Value = xmlMessage,
                                Timestamp = DateTime.Now.AddMinutes(TrnRandom.Next(5, 150) * -1),
                                Address = $"{url}{TrnSeparators.ValuesSeparator}{queueName}",
                            };

                            svcEnelTwoBeat.OnPublishEventMessage(message);
                        }

                        Assert.Equal((int)MdmTracesInternalCommunicationsSettings.DefaultMaxBufferSize, uow.Traces.InternalCommunications.Count);

                        inTransaction.Cancel = true;
                    });
                }
                catch (Exception ex)
                {
                    Assert.True(false, ex.Message);
                }
            }
        }

        private static void CreateDataForTestIntoDB(MDM.BL.UnitsOfWork.V1.MdmV1UnitOfWork uow)
        {
            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            var communicationTimestampStr = CommunicationTimestamp.ToString(StringDateMode.yyyyMMddHHmmss.ToString());

            qb.Append($"insert into M_MDMCOMTRACE (IDN, DTC, EXTS, TECH, DIR, FST, FSTD, CTYP, QTYP, URL, ADDR, UCD, DAT, CVAL) values ('0010', '{communicationTimestampStr}', 'A', 'Q', 'O', 'O', '{CommunicationStatusDetails}', 'CMO', 'R', '{Url}', '{Address}', '{communicationTimestampStr}', '{AdditionalInfo}', '{CommunicationRawValue}'); ");

            qb.Execute();
        }

        private ICommunicationsTraceLoggedV1Service BuildCommunicationsTraceLoggedV1Service(IMdmUnitOfWork uow)
        {
            var repo = new CommunicationsTraceLoggedV1DbRepository();
            var service = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = uow };
            return service;
        }
    }
}
