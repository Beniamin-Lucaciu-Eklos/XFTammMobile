using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SupplyPointMeterV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SupplyPointMeterV1ServiceTest_SearchForCurrentOrDefault()
        {
            using (var uow = DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "UTE", "MSE", "MMU");

                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;

                    string codmse1 = "08T4E5A7414012801";
                    string codute1 = "00007E06004131";
                    DateTime mmu1Dmon1 = DateTime.Today.AddYears(-10);
                    DateTime? mmu1Dmoff1 = DateTime.Today.AddYears(-9);
                    DateTime mmu1Dmon2 = mmu1Dmoff1.Value.AddDays(1);
                    DateTime? mmu1Dmoff2 = null;

                    string codmse2 = "08T4E5A7414012802";
                    string codute2 = "00007E06004132";
                    DateTime mmu2Dmon1 = DateTime.Today.AddYears(-9);
                    DateTime? mmu2Dmoff1 = DateTime.Today.AddYears(-8);
                    DateTime mmu2Dmon2 = mmu2Dmoff1.Value.AddDays(1);
                    DateTime? mmu2Dmoff2 = null;

                    var setup1 = new SupplyPointMeterEnvironmentSetup();
                    setup1.Create(uow, Abstractions.MdmServiceKind.Electric, setupIdn, setupIdnex, codmse1, codute1, mmu1Dmon1, mmu1Dmoff1, null);

                    SINFO setupSinfo = setup1.Sinfo;

                    var setup2 = new SupplyPointMeterEnvironmentSetup();
                    setup2.Create(uow, Abstractions.MdmServiceKind.Electric, setupIdn, setupIdnex, codmse2, codute1, mmu1Dmon2, mmu1Dmoff2, setupSinfo, null, setup1.Ute);

                    var setup3 = new SupplyPointMeterEnvironmentSetup();
                    setup3.Create(uow, Abstractions.MdmServiceKind.Electric, setupIdn, setupIdnex, codmse1, codute2, mmu2Dmon1, mmu2Dmoff1, setupSinfo, setup1.Mse, null);

                    var setup4 = new SupplyPointMeterEnvironmentSetup();
                    setup4.Create(uow, Abstractions.MdmServiceKind.Electric, setupIdn, setupIdnex, codmse1, codute2, mmu2Dmon2, mmu2Dmoff2, setupSinfo, setup1.Mse, setup3.Ute);

                    var service = BuildSupplyPointMeterService(uow);

                    string deviceid1 = setup1.Device.Id;
                    string deviceid2 = setup2.Device.Id;
                    string supplypointid1 = setup1.SupplyPoint.Id;
                    string supplypointid2 = setup3.SupplyPoint.Id;

                    var result = service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid1), null, new TrnStringFilter(codute1), new TrnSearchSettingsV1());
                    AssertTrue(result.MeterId == deviceid1);
                    AssertTrue(result.SupplyPointId == supplypointid1);
                    AssertTrue(result.Id == setup1.SupplyPointMeterId);
                    Validate(result.InstallationDate, mmu1Dmon1, false);
                    Validate(result.RemovalDate, mmu1Dmoff1, false);

                    result = service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid1), new TrnStringFilter(supplypointid1), null, new TrnSearchSettingsV1());
                    AssertTrue(result.MeterId == deviceid1);
                    AssertTrue(result.SupplyPointId == supplypointid1);
                    AssertTrue(result.Id == setup1.SupplyPointMeterId);
                    Validate(result.InstallationDate, mmu1Dmon1, false);
                    Validate(result.RemovalDate, mmu1Dmoff1, false);

                    Assert.Throws<TrnMissingParameterException>(() => service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid1), null, null, new TrnSearchSettingsV1()));
                    Assert.Throws<TrnMissingParameterException>(() => service.SearchForCurrentOrDefault(null, new TrnStringFilter(supplypointid1), null, new TrnSearchSettingsV1()));
                    Assert.Throws<TrnMissingParameterException>(() => service.SearchForCurrentOrDefault(null, new TrnStringFilter(supplypointid1), new TrnStringFilter(codute1), new TrnSearchSettingsV1()));
                    Assert.Throws<TrnMissingParameterException>(() => service.SearchForCurrentOrDefault(null, null, new TrnStringFilter(codute1), new TrnSearchSettingsV1()));

                    result = service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid1), null, new TrnStringFilter("codutefake"), new TrnSearchSettingsV1());
                    AssertTrue(result == null);

                    result = service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid2), null, new TrnStringFilter(codute1), new TrnSearchSettingsV1());
                    AssertTrue(result.MeterId == deviceid2);
                    AssertTrue(result.SupplyPointId == supplypointid1);
                    AssertTrue(result.Id == setup2.SupplyPointMeterId);
                    Validate(result.InstallationDate, mmu1Dmon2, false);
                    Validate(result.RemovalDate, mmu1Dmoff2, false);


                    result = service.SearchForCurrentOrDefault(new TrnStringFilter(deviceid1), null, new TrnStringFilter(codute2), new TrnSearchSettingsV1());
                    AssertTrue(result.MeterId == deviceid1);
                    AssertTrue(result.SupplyPointId == supplypointid2);
                    AssertTrue(result.Id == setup4.SupplyPointMeterId);
                    Validate(result.InstallationDate, mmu2Dmon2, false);
                    Validate(result.RemovalDate, mmu2Dmoff2, false);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
