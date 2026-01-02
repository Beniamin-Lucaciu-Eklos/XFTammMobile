using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ICOMDRDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_ICOMDRSearchforExtended()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var micomdrKey = new M_ICOMDRKEY() { ID = 1 };
                    var sinfoKey = new SINFOKEY() { IDN = SampleORM.SampleIDN };
                    var mseKey = new MSEKEY() { IDN = SampleORM.SampleIDN, KSE = SampleORM.SampleKSE };
                    var uteKey = new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT };
                    var ufiKey = new UFIKEY() { IDN = SampleORM.SampleIDN, KUF = SampleORM.SampleKUF };
                    var utuKey = new UTUKEY() { IDN = SampleORM.SampleIDN, KUU = SampleORM.SampleKUU };

                    var micomdrKeyFilter = new TrnModelKeyArrayFilter<M_ICOMDRKEY>(micomdrKey, uow.Encryptor);

                    var srcFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleIDTLT }, Mode = TrnFilterMode.Equal };
                    var dtcFilter = new TrnDateTimeFilter() { Value = DateTime.Now, Mode = TrnFilterMode.Equal };
                    var fstFilter = new TrnEnumArrayFilter<MdmDeviceCommunicationResult>() { Value = new List<MdmDeviceCommunicationResult>() { MdmDeviceCommunicationResult.Success }, Mode = TrnFilterMode.Equal };
                    var graFilter = new TrnEnumArrayFilter<MdmDeviceCommunicationFailReason>() { Value = new List<MdmDeviceCommunicationFailReason>() { MdmDeviceCommunicationFailReason.NoAnswer }, Mode = TrnFilterMode.Equal };
                    var modFilter = new TrnEnumArrayFilter<MdmDeviceCommunicationMode>() { Value = new List<MdmDeviceCommunicationMode>() { MdmDeviceCommunicationMode.Async }, Mode = TrnFilterMode.Equal };
                    var bmkFilter = new TrnEnumArrayFilter<HesStrategyStepKind>() { Value = new List<HesStrategyStepKind>() { HesStrategyStepKind.Login }, Mode = TrnFilterMode.Equal };
                    var sinfoKeyFilter = new TrnModelKeyArrayFilter<SINFOKEY>(sinfoKey, uow.Encryptor);
                    var companyDescriptionFilter = new TrnStringFilter() { Value = SampleORM.SampleMOM, Mode = TrnFilterMode.Equal };
                    var mseKeyFilter = new TrnModelKeyArrayFilter<MSEKEY>(mseKey, uow.Encryptor);
                    var deviceServiceFilter = new TrnEnumArrayFilter<MdmServiceKind>() { Value = new List<MdmServiceKind>() { MdmServiceKind.Electric }, Mode = TrnFilterMode.Equal };
                    var serialNumberFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleCODMSE }, Mode = TrnFilterMode.Equal };
                    var brandFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleMAM }, Mode = TrnFilterMode.Equal };
                    var modelFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleMOM }, Mode = TrnFilterMode.Equal };
                    var sizeClassFilter = new TrnEnumArrayFilter<MdmSizeClassKind>() { Value = new List<MdmSizeClassKind>() { MdmSizeClassKind.G6 }, Mode = TrnFilterMode.Equal };
                    var statusFilter = new TrnEnumArrayFilter<MdmDeviceStatusKind>() { Value = new List<MdmDeviceStatusKind>() { MdmDeviceStatusKind.Installed }, Mode = TrnFilterMode.Equal };
                    var uteKeyFilter = new TrnModelKeyArrayFilter<UTEKEY>(uteKey, uow.Encryptor);
                    var coduteFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleCODUTE }, Mode = TrnFilterMode.Equal };
                    var ufiKeyFilter = new TrnModelKeyArrayFilter<UFIKEY>(ufiKey, uow.Encryptor);
                    var utuKeyFilter = new TrnModelKeyArrayFilter<UTUKEY>(utuKey, uow.Encryptor);
                    var customerCodeFilter = new TrnStringArrayFilter() { Value = new List<string>() { SampleORM.SampleCODUTE }, Mode = TrnFilterMode.Equal };
                    var customerDescriptionFilter = new TrnStringFilter() { Value = SampleORM.SampleCODUTE, Mode = TrnFilterMode.Equal };

                    M_ICOMDRDB.SearchforExtended(micomdrKeyFilter, srcFilter, dtcFilter, fstFilter, graFilter, modFilter, bmkFilter, sinfoKeyFilter, companyDescriptionFilter, mseKeyFilter, deviceServiceFilter, serialNumberFilter, brandFilter, modelFilter, sizeClassFilter, statusFilter, uteKeyFilter, coduteFilter, ufiKeyFilter, utuKeyFilter, customerCodeFilter, customerDescriptionFilter, 100, uow);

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