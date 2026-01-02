using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_MDMCOMTRACEDBTest : MdmNonParallelTester
    {
        [Fact]
        public void M_MDMCOMTRACECreateLoadSearchCleanupTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCOMTRACE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var mdmComTracetoCreate = new M_MDMCOMTRACE()
                    {
                        IDN = SampleORM.SampleIDN,
                        DTC = DateTime.Now.AddDays(-1),
                        EXTS = MdmCommunicationsTraceExternalSystem.AtlanticaHes,
                        TECH = MdmCommunicationsTraceTechnology.Queue,
                        CVAL = "<?xml version =\"1.0\" encoding=\"UTF-8\"?><tm:CustomerManagementOrderResponse tm:MessageId=\"f63118e0-b3e0-4ace-84e1-45b726ea3973\" tm:MessageTimestamp=\"2023-01-01T12:00:00\"	tm:CompanyCode=\"0001\"	xmlns:tm=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xsi:schemaLocation=\"http://tamm.terranovasoftware.eu/workorders/customermanagementorders/responses/1.0 CustomerManagementOrderResponse-1.0.xsd\"><tm:RequestId>9b1caeec-0a17-4568-ad2a-21fbb5001c50</tm:RequestId><tm:Outcome>Success</tm:Outcome></tm:CustomerManagementOrderResponse>",
                        DIR = MdmCommunicationsTraceDirection.Incoming,
                        FST = MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred,
                        FSTD = string.Empty,
                        CTYP = MdmCommunicationsTraceContentType.CustomerManagementOrder,
                        QTYP = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response,
                        URL = "workorders/customermanagementorders/responses/1.0",
                        ADDR = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        DAT = "Request Header: {mde: MDM Accept: application / json Expect: 100 -continue Host: 172.31.60.54:8081}",
                        UCD = DateTime.Now.AddDays(-1),
                    };

                    // Create
                    M_MDMCOMTRACEDB.Create(mdmComTracetoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_MDMCOMTRACE");
                    var mdmComTraceCreated = qb.Load<M_MDMCOMTRACE>();
                    
                    if (!NotNullAndEquals(mdmComTracetoCreate, mdmComTraceCreated, true))
                        throw new InvalidOperationException("Create M_MDMCOMTRACE failed!");

                    // Load
                    if (!NotNullAndEquals(mdmComTraceCreated, M_MDMCOMTRACEDB.Load(mdmComTraceCreated, uow)))
                        throw new InvalidOperationException("Load M_MDMCOMTRACE failed!");

                    // Load Extended
                    if (!NotNullAndEquals(mdmComTraceCreated, M_MDMCOMTRACEDB.LoadForExtended(mdmComTraceCreated, uow)))
                        throw new InvalidOperationException("Load Extended M_MDMCOMTRACE failed!");

                    // Search
                    var keyMdmComTraceFilter = new TrnModelKeyArrayFilter<M_MDMCOMTRACEKEY>(new M_MDMCOMTRACEKEY() { ID = mdmComTraceCreated.ID }, uow.Encryptor);
                    var keySinfoFilter = new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = mdmComTraceCreated.IDN }, uow.Encryptor);
                    var communicationTimestampFilter = new TrnDateTimeFilter() { Value = mdmComTraceCreated.DTC, Mode = TrnFilterMode.LesserOrEqual };
                    var externalSystemFilter = new TrnEnumArrayFilter<MdmCommunicationsTraceExternalSystem>() { Value = new List<MdmCommunicationsTraceExternalSystem>() { mdmComTraceCreated.EXTS } };
                    var technologyFilter = new TrnEnumArrayFilter<MdmCommunicationsTraceTechnology>() { Value = new List<MdmCommunicationsTraceTechnology>() { mdmComTraceCreated.TECH } };
                    var communicationRawValueFilter = new TrnStringFilter() { Value = mdmComTraceCreated.CVAL, Mode = TrnFilterMode.Like };
                    var directionFilter = new TrnEnumArrayFilter<MdmCommunicationsTraceDirection>() { Value = new List<MdmCommunicationsTraceDirection>() { mdmComTraceCreated.DIR } };
                    var communicationStatusFilter = new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationStatus>() { Value = new List<MdmCommunicationsTraceCommunicationStatus>() { mdmComTraceCreated.FST } };
                    var communicationStatusDetailsFilter = new TrnStringFilter() { Value = mdmComTraceCreated.FSTD };
                    var contentTypeFilter = new TrnEnumArrayFilter<MdmCommunicationsTraceContentType>() { Value = new List<MdmCommunicationsTraceContentType>() { mdmComTraceCreated.CTYP } };
                    var communicationTypeForQueueFilter = mdmComTraceCreated.QTYP.HasValue ? new TrnEnumArrayFilter<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { Value = new List<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>() { mdmComTraceCreated.QTYP.Value } } : null;
                    var urlFilter = new TrnStringFilter() { Value = mdmComTraceCreated.URL, Mode = TrnFilterMode.Like };
                    var addressFilter = new TrnStringFilter() { Value = mdmComTraceCreated.ADDR, Mode = TrnFilterMode.Like };
                    var additionalContentFilter = new TrnStringFilter() { Value = mdmComTraceCreated.DAT, Mode = TrnFilterMode.Like };

                    if (!NotNullAndEquals(mdmComTraceCreated, M_MDMCOMTRACEDB.Search(keyMdmComTraceFilter, keySinfoFilter, communicationTimestampFilter, externalSystemFilter, technologyFilter, communicationTypeForQueueFilter, communicationRawValueFilter, directionFilter, communicationStatusFilter, communicationStatusDetailsFilter, contentTypeFilter, urlFilter, addressFilter, additionalContentFilter, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search M_MDMCOMTRACE failed!");

                    // Search Extended
                    if (!NotNullAndEquals(mdmComTraceCreated, M_MDMCOMTRACEDB.SearchForExtended(keyMdmComTraceFilter, keySinfoFilter, communicationTimestampFilter, externalSystemFilter, technologyFilter, communicationTypeForQueueFilter, communicationRawValueFilter, false, directionFilter, communicationStatusFilter, communicationStatusDetailsFilter, contentTypeFilter, urlFilter, addressFilter, additionalContentFilter, 100, uow).FirstOrDefault()))
                        throw new InvalidOperationException("Search Extended M_MDMCOMTRACEEx failed!");

                    // CleanUp
                    Assert.True(M_MDMCOMTRACEDB.CleanUp(0, 100, uow) == 1);

                    // Bulk Create
                    Assert.True(M_MDMCOMTRACEDB.BulkCreate(new List<M_MDMCOMTRACE>() { mdmComTraceCreated }, uow) == 1);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void M_MDMCOMTRACECommunicationTimestampFilterWithSearchForExtendedTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCOMTRACE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var date = new DateTime(2023, 10, 24, 17, 05, 23, 550);

                    var mdmComTracetoCreate = new M_MDMCOMTRACE()
                    {
                        IDN = SampleORM.SampleIDN,
                        DTC = date,
                        EXTS = MdmCommunicationsTraceExternalSystem.AtlanticaHes,
                        TECH = MdmCommunicationsTraceTechnology.Queue,
                        CVAL = "",
                        DIR = MdmCommunicationsTraceDirection.Incoming,
                        FST = MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred,
                        FSTD = string.Empty,
                        CTYP = MdmCommunicationsTraceContentType.CustomerManagementOrder,
                        QTYP = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response,
                        URL = "",
                        ADDR = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        DAT = "",
                        UCD = DateTime.Now,
                    };

                    // Create
                    M_MDMCOMTRACEDB.Create(mdmComTracetoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_MDMCOMTRACE");
                    var mdmComTraceCreated = qb.Load<M_MDMCOMTRACE>();

                    Assert.True(mdmComTraceCreated != null);

                    var communicationTimestampFilter = new TrnDateTimeFilter() { Value = date, Mode = TrnFilterMode.GreaterOrEqual };
                    var mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, communicationTimestampFilter, null, null, null, null, false, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound != null);

                    communicationTimestampFilter = new TrnDateTimeFilter() { FromValue = date, ToValue = date , Mode = TrnFilterMode.Between };
                    mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, communicationTimestampFilter, null, null, null, null, false, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound != null);

                    communicationTimestampFilter = new TrnDateTimeFilter() { Value = date.AddSeconds(1), Mode = TrnFilterMode.GreaterOrEqual };
                    mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, communicationTimestampFilter, null, null, null, null, false, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound == null);

                    communicationTimestampFilter = new TrnDateTimeFilter() { FromValue = date.AddSeconds(1), ToValue = date.AddSeconds(1), Mode = TrnFilterMode.Between };
                    mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, communicationTimestampFilter, null, null, null, null, false, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound == null);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void M_MDMCOMTRACECommunicationTimestampFilterWithSearchForExtendedTest2()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCOMTRACE");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var date = new DateTime(2023, 10, 24, 17, 05, 23, 550);

                    var mdmComTracetoCreate = new M_MDMCOMTRACE()
                    {
                        IDN = SampleORM.SampleIDN,
                        DTC = date,
                        EXTS = MdmCommunicationsTraceExternalSystem.AtlanticaHes,
                        TECH = MdmCommunicationsTraceTechnology.Queue,
                        CVAL = "1234567890123456789012345678901234567890",
                        DIR = MdmCommunicationsTraceDirection.Incoming,
                        FST = MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred,
                        FSTD = string.Empty,
                        CTYP = MdmCommunicationsTraceContentType.CustomerManagementOrder,
                        QTYP = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response,
                        URL = "",
                        ADDR = StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        DAT = "",
                        UCD = DateTime.Now,
                    };

                    // Create
                    M_MDMCOMTRACEDB.Create(mdmComTracetoCreate, uow);
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_MDMCOMTRACE");
                    var mdmComTraceCreated = qb.Load<M_MDMCOMTRACE>();

                    Assert.True(mdmComTraceCreated != null);

                    bool substringCvalValue = false;
                    var mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, null, null, null, null, null, substringCvalValue, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound != null && mdmComTraceFound.CVAL == mdmComTracetoCreate.CVAL);

                    substringCvalValue = true;
                    mdmComTraceFound = M_MDMCOMTRACEDB.SearchForExtended(null, null, null, null, null, null, null, substringCvalValue, null, null, null, null, null, null, null, 100, uow).FirstOrDefault();
                    Assert.True(mdmComTraceFound != null && mdmComTraceFound.CVAL == mdmComTracetoCreate.CVAL.Substring(0, 30));

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private bool NotNullAndEquals(M_MDMCOMTRACE a, M_MDMCOMTRACE b, bool escludeIdCheck = false)
        {
            var equalsId = true; // default value

            if (!escludeIdCheck)
            {
                equalsId = a.ID == b.ID;
            }

            var equalsData = a != null && b != null 
                && a.IDN == b.IDN
                && a.DTC.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.DTC.GetDbValue(StringDateMode.yyyyMMddHHmmss)
                && a.EXTS == b.EXTS
                && a.TECH == b.TECH
                && a.CVAL == b.CVAL
                && a.DIR == b.DIR
                && a.FST == b.FST
                && a.FSTD == b.FSTD
                && a.CTYP == b.CTYP
                && a.QTYP == b.QTYP
                && a.URL == b.URL
                && a.ADDR == b.ADDR
                && a.DAT == b.DAT
                && a.UCD.GetDbValue(StringDateMode.yyyyMMddHHmmss) == b.UCD.GetDbValue(StringDateMode.yyyyMMddHHmmss);

            return equalsId && equalsData;
        }

        private bool NotNullAndEquals(M_MDMCOMTRACE a, M_MDMCOMTRACEEx b, bool escludeIdCheck = false)
        {
            var valid = NotNullAndEquals(a, b as M_MDMCOMTRACE, escludeIdCheck);

            var validDNE1 = !b.DNE1.IsNullOrEmpty();

            return valid && validDNE1;
        }
    }
}