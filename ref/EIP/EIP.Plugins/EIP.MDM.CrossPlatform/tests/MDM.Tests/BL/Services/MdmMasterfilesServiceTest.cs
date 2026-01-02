using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class MdmmasterfilesServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void LoadHesPluginByDeviceIdOrCompanyDefault_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idn = "1234";
                    string otheridn = "5678";
                    var company = SampleDto.CreateSampleCompany(idn, uow);
                    var othercompany = SampleDto.CreateSampleCompany(otheridn, uow);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id, othercompany.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id, othercompany.Id });

                    CleanUpDbTables(uow, "MSE", "M_PLG", "M_PLGMSE");

                    var mplgPrimary = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url1", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, true);
                    mplgPrimary = M_PLGDB.Create(mplgPrimary, uow);

                    var mplgSecondary = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url2", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, false);
                    mplgSecondary = M_PLGDB.Create(mplgSecondary, uow);

                    var mplgOtherCompany = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Atlantica, "url", "noUrl", uow.Context, otheridn, true);
                    mplgOtherCompany = M_PLGDB.Create(mplgOtherCompany, uow);

                    MSE mse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn, "00000001");
                    mse1 = MSEDB.Create(mse1, uow);
                    string deviceId1 = mse1.GetId(uow.Encryptor);

                    MSE mse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn, "00000002");
                    mse2 = MSEDB.Create(mse2, uow);
                    string deviceId2 = mse2.GetId(uow.Encryptor);

                    MSE mseOtherCompany = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, otheridn, "00000003");
                    mseOtherCompany = MSEDB.Create(mseOtherCompany, uow);
                    string deviceIdOtherCompany = mseOtherCompany.GetId(uow.Encryptor);

                    M_PLGMSE m_plgMse2PlgSecondary = new M_PLGMSE() { IDN = mplgSecondary.IDN, KPL = mplgSecondary.KPL, KSE = mse2.KSE };
                    m_plgMse2PlgSecondary = M_PLGMSEDB.Create(m_plgMse2PlgSecondary, uow);

                    var plgDevice1 = uow.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(deviceId1, company.Id);

                    AssertTrue(plgDevice1.Id == mplgPrimary.GetId(uow.Encryptor));

                    var plgDevice2 = uow.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(deviceId2, company.Id);

                    AssertTrue(plgDevice2.Id == mplgSecondary.GetId(uow.Encryptor));

                    var plgDeviceOtherCompany = uow.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(deviceIdOtherCompany, othercompany.Id);

                    AssertTrue(plgDeviceOtherCompany.Id == mplgOtherCompany.GetId(uow.Encryptor));

                    CleanUpDbTables(uow, "M_PLGMSE");

                    plgDevice2 = uow.Masterfiles.LoadHesPluginByDeviceIdOrCompanyDefault(deviceId2, company.Id);

                    AssertTrue(plgDevice2.Id == mplgPrimary.GetId(uow.Encryptor));

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}