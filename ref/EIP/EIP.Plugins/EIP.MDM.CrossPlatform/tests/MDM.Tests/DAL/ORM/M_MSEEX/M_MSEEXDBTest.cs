using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_MSEEXDBTest : MdmNonParallelTester
    {
        [Fact]
        public void CreateMissingRowsFromMSE_SingleRow_Ok()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.PRT = "01";
                    mse = MSEDB.Create(mse, uow);

                    var enabledMasterfileMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>();
                    enabledMasterfileMgmtByCompanyId.Add((new SINFOKEY() { IDN = SampleORM.SampleIDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric });

                    var affectedRows = M_MSEEXDB.CreateMissingRowsFromMSE(100, enabledMasterfileMgmtByCompanyId, uow);
                    Assert.Equal(1, affectedRows);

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
        public void CreateMissingRowsFromMSE_SingleRow_NotEnabled()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.PRT = "01";
                    mse = MSEDB.Create(mse, uow);

                    var enabledMasterfileMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>();
                    enabledMasterfileMgmtByCompanyId.Add((new SINFOKEY() { IDN = "ZA01" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric });
                    enabledMasterfileMgmtByCompanyId.Add((new SINFOKEY() { IDN = "ZA02" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water});

                    var affectedRows = M_MSEEXDB.CreateMissingRowsFromMSE(100, enabledMasterfileMgmtByCompanyId, uow);
                    Assert.Equal(0, affectedRows);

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
        public void CreateMissingRowsFromMSE_SingleRow_NothingEnabled()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service = MdmServiceKind.Electric;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.PRT = "01";
                    mse = MSEDB.Create(mse, uow);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>();
                    enabledMasterfilesMgmtByCompanyId.Add(SampleORM.SampleIDN, new List<MdmServiceKind>() { });
                    enabledMasterfilesMgmtByCompanyId.Add((new SINFOKEY() { IDN = "ZA01" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { });
                    enabledMasterfilesMgmtByCompanyId.Add((new SINFOKEY() { IDN = "ZA02" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { });

                    var affectedRows = M_MSEEXDB.CreateMissingRowsFromMSE(100, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(0, affectedRows);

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
        public void MarkItemsOnEnabledServices()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var service1 = MdmServiceKind.Electric;
                    MSE mse1 = SampleORM.BuildSampleMSE(service1, uow.Context);
                    mse1.PRT = "01";
                    mse1 = MSEDB.Create(mse1, uow);

                    var service2 = MdmServiceKind.Gas;
                    MSE mse2 = SampleORM.BuildSampleMSE(service2, uow.Context);
                    mse2.PRT = "02";
                    mse2 = MSEDB.Create(mse2, uow);

                    var enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>() {
                        { (new SINFOKEY() { IDN = SampleORM.SampleIDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas } },
                        { (new SINFOKEY() { IDN = "ZA01" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                        { (new SINFOKEY() { IDN = "ZA02" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                    };

                    var affectedRows = M_MSEEXDB.CreateMissingRowsFromMSE(100, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(2, affectedRows);

                    // update the enabled services
                    enabledMasterfilesMgmtByCompanyId = new Dictionary<string, List<MdmServiceKind>>() {
                        { (new SINFOKEY() { IDN = SampleORM.SampleIDN }).GetId(uow.Encryptor), new List<MdmServiceKind>() { MdmServiceKind.Electric } },
                        { (new SINFOKEY() { IDN = "ZA01" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                        { (new SINFOKEY() { IDN = "ZA02" }).GetId(uow.Encryptor), new List<MdmServiceKind>() { } },
                    };

                    long marker = long.Parse(SampleORM.SampleMarker);
                    affectedRows = M_MSEEXDB.MarkNewItems(marker, 100, 1, enabledMasterfilesMgmtByCompanyId, uow);
                    Assert.Equal(1, affectedRows);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}
