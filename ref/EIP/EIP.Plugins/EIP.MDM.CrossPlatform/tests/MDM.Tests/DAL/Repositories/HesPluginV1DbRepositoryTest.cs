using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class HesPluginV1DbRepositoryTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void HesPluginV1DbRepository_LoadPlugin()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    HesPluginV1DbRepository repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };

                    string codmse = "24493160";
                    string codute = "00000600015762";

                    var pluginFilters = new InternalHesPluginV1Filters();

                    if (!codmse.IsNullOrWhiteSpace())
                        pluginFilters.DeviceSerialNumber = new TrnStringArrayFilter(codmse);

                    if (!codute.IsNullOrWhiteSpace())
                        pluginFilters.SupplyPointCode = new TrnStringArrayFilter(codute);

                    var plugin = repoPlugins.Search(pluginFilters).FirstOrDefault();
                });

            }

        }

        [Fact]
        public void HesPluginV1DbRepository_CreateUpdateLoadSearchDelete()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repo = new HesPluginV1DbRepository() { UnitOfWork = uow };

                    string idn1 = "IDN1";
                    string idn2 = "IDN2";
                    string idn3 = "IDN3";
                    var company1 = SampleDto.CreateSampleCompany(idn1, uow);
                    var company2 = SampleDto.CreateSampleCompany(idn2, uow);
                    var company3 = SampleDto.CreateSampleCompany(idn3, uow);

                    CleanUpDbTables(uow, "M_PLG", "M_PLGMSE");

                    Action<InternalHesPluginV1, InternalHesPluginV1> validatePlugin = (expected, value) =>
                    {
                        Validate(expected.Id, value.Id);
                        AssertTrue(expected.IsPrimary == value.IsPrimary);
                        Validate(expected.Description, value.Description);
                        AssertTrue(expected.Kind == value.Kind);
                        Validate(expected.PrimaryAddress, value.PrimaryAddress);
                        Validate(expected.SecondaryAddress, value.SecondaryAddress);
                        Validate(expected.DeviceSecurityKeysAddress, value.DeviceSecurityKeysAddress);
                        Validate(expected.ConnectionFactory, value.ConnectionFactory);
                        AssertTrue((expected.SecurityImplementationKind ?? MdmHesMeterKeyClientSecurityImplementationKind.None) == (value.SecurityImplementationKind ?? MdmHesMeterKeyClientSecurityImplementationKind.None));
                        Validate(expected.PrimaryAddressFeatures, value.PrimaryAddressFeatures);
                        Validate(expected.SecondaryAddressFeatures, value.SecondaryAddressFeatures);
                        Validate(expected.ClientCertificatePassword, value.ClientCertificatePassword);
                        Validate(expected.ServiceCertificatePassword, value.ServiceCertificatePassword);
                        Validate(expected.ClientCertificateRawContent, value.ClientCertificateRawContent);
                        Validate(expected.ServiceCertificateRawContent, value.ServiceCertificateRawContent);
                        Validate(expected.WSUrl, value.WSUrl);
                        Validate(expected.WSServerFeatures, value.WSServerFeatures);
                    };

                    var plugins = repo.Search(null);

                    AssertTrue(plugins.Count() == 0);

                    var plg1Idn1 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn1, MdmHesPluginKind.EnelTwoBeat, false);
                    plg1Idn1.ClientCertificatePassword = "CLIPWD1IDN1";
                    plg1Idn1.ClientCertificateRawContent = new byte[] { 1, 2, 3 };
                    plg1Idn1.ConnectionFactory = "ConnectionFactory1IDN1";
                    plg1Idn1.Description = "Description1IDN1";
                    plg1Idn1.DeviceSecurityKeysAddress = "DeviceSecurityKeysAddress1IDN1";
                    plg1Idn1.PrimaryAddress = "PrimaryAddress1IDN1";
                    plg1Idn1.PrimaryAddressFeatures = "PrimaryAddressFeatures1IDN1";
                    plg1Idn1.SecondaryAddress = "SecondaryAddress1IDN1";
                    plg1Idn1.SecondaryAddressFeatures = "SecondaryAddressFeatures1IDN1";
                    plg1Idn1.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure;
                    plg1Idn1.ServiceCertificatePassword = "ServiceCertificatePassword1IDN1";
                    plg1Idn1.ServiceCertificateRawContent = new byte[] { 4, 5, 6 };
                    plg1Idn1.WSUrl = "EndUserDeviceConfigurationUrl1IDN1";
                    plg1Idn1.WSServerFeatures = "WSServerFeaturesUrl1IDN1";
                    var plg2Idn1Primary = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn1, MdmHesPluginKind.Terranova, true);
                    var plg3Idn1 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn1, MdmHesPluginKind.EnelTwoBeat, false);
                    plg3Idn1.ClientCertificatePassword = "CLIPWD3IDN1";
                    plg3Idn1.ClientCertificateRawContent = new byte[] { 7, 8, 9 };
                    plg3Idn1.ConnectionFactory = "ConnectionFactory3IDN1";
                    plg3Idn1.Description = "Description3IDN1";
                    plg3Idn1.DeviceSecurityKeysAddress = "DeviceSecurityKeysAddress3IDN1";
                    plg3Idn1.PrimaryAddress = "PrimaryAddress3IDN1";
                    plg3Idn1.PrimaryAddressFeatures = "PrimaryAddressFeatures3IDN1";
                    plg3Idn1.SecondaryAddress = "SecondaryAddress3IDN1";
                    plg3Idn1.SecondaryAddressFeatures = "SecondaryAddressFeatures3IDN1";
                    plg3Idn1.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure;
                    plg3Idn1.ServiceCertificatePassword = "ServiceCertificatePassword3IDN1";
                    plg3Idn1.ServiceCertificateRawContent = new byte[] { 10, 11, 12 };
                    plg3Idn1.WSUrl = "EndUserDeviceConfigurationUrl3IDN1";
                    plg3Idn1.WSServerFeatures = "WSServerFeaturesUrl3IDN1";
                    var plg1Idn2 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn2, MdmHesPluginKind.Terranova, false);
                    var plg2Idn2 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn2, MdmHesPluginKind.EnelTwoBeat, false);
                    plg2Idn2.ClientCertificatePassword = "CLIPWD2IDN2";
                    plg2Idn2.ClientCertificateRawContent = new byte[] { 7, 8, 9 };
                    plg2Idn2.ConnectionFactory = "ConnectionFactory2IDN2";
                    plg2Idn2.Description = "Description2IDN2";
                    plg2Idn2.DeviceSecurityKeysAddress = "DeviceSecurityKeysAddress2IDN2";
                    plg2Idn2.PrimaryAddress = "PrimaryAddress2IDN2";
                    plg2Idn2.PrimaryAddressFeatures = "PrimaryAddressFeatures2IDN2";
                    plg2Idn2.SecondaryAddress = "SecondaryAddress2IDN2";
                    plg2Idn2.SecondaryAddressFeatures = "SecondaryAddressFeatures2IDN2";
                    plg2Idn2.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure;
                    plg2Idn2.ServiceCertificatePassword = "ServiceCertificatePassword2IDN2";
                    plg2Idn2.WSUrl = "EndUserDeviceConfigurationUrl2IDN2";
                    plg2Idn2.WSServerFeatures = "WSServerFeaturesUrl2IDN2";
                    plg2Idn2.ServiceCertificateRawContent = new byte[] { 10, 11, 12 };
                    var plg3Idn2Primary = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn2, MdmHesPluginKind.Terranova, true);

                    var plg1Idn3Primary = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn3, MdmHesPluginKind.Terranova, true);
                    var plg2Idn3 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn3, MdmHesPluginKind.Terranova, false);
                    var plg3Idn3 = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, idn3, MdmHesPluginKind.EnelTwoBeat, false);

                    var expctedPlg1Idn1 = repo.Create(plg1Idn1);
                    var expctedPlg2Idn1Primary = repo.Create(plg2Idn1Primary);
                    var expctedPlg3Idn1 = repo.Create(plg3Idn1);

                    var expctedPlg1Idn2 = repo.Create(plg1Idn2);
                    var expctedPlg2Idn2 = repo.Create(plg2Idn2);
                    var expctedPlg3Idn2Primary = repo.Create(plg3Idn2Primary);

                    var expctedPlg1Idn3Primary = repo.Create(plg1Idn3Primary);
                    var expctedPlg2Idn3 = repo.Create(plg2Idn3);
                    var expctedPlg3Idn3 = repo.Create(plg3Idn3);

                    plg1Idn1.Id = expctedPlg1Idn1.Id;
                    plg2Idn1Primary.Id = expctedPlg2Idn1Primary.Id;
                    plg3Idn1.Id = expctedPlg3Idn1.Id;

                    plg1Idn2.Id = expctedPlg1Idn2.Id;
                    plg2Idn2.Id = expctedPlg2Idn2.Id;
                    plg3Idn2Primary.Id = expctedPlg3Idn2Primary.Id;

                    plg1Idn3Primary.Id = expctedPlg1Idn3Primary.Id;
                    plg2Idn3.Id = expctedPlg2Idn3.Id;
                    plg3Idn3.Id = expctedPlg3Idn3.Id;


                    validatePlugin(expctedPlg1Idn1, plg1Idn1);
                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn1, plg3Idn1);

                    validatePlugin(expctedPlg1Idn2, plg1Idn2);
                    validatePlugin(expctedPlg2Idn2, plg2Idn2);
                    validatePlugin(expctedPlg3Idn2Primary, plg3Idn2Primary);

                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);
                    validatePlugin(expctedPlg2Idn3, plg2Idn3);
                    validatePlugin(expctedPlg3Idn3, plg3Idn3);

                    plugins = repo.Search(null);
                    AssertTrue(plugins.Count() == 9);

                    plugins = repo.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(plg1Idn1.Id, plg2Idn1Primary.Id, plg3Idn1.Id) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg1Idn1 = plugins.Where(x => x.Id == plg1Idn1.Id).FirstOrDefault();
                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg3Idn1 = plugins.Where(x => x.Id == plg3Idn1.Id).FirstOrDefault();

                    validatePlugin(expctedPlg1Idn1, plg1Idn1);
                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn1, plg3Idn1);


                    plugins = repo.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(plg1Idn1.Id, plg2Idn1Primary.Id, plg3Idn1.Id), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat) });
                    AssertTrue(plugins.Count() == 2);

                    expctedPlg1Idn1 = plugins.Where(x => x.Id == plg1Idn1.Id).FirstOrDefault();
                    expctedPlg3Idn1 = plugins.Where(x => x.Id == plg3Idn1.Id).FirstOrDefault();

                    validatePlugin(expctedPlg1Idn1, plg1Idn1);
                    validatePlugin(expctedPlg3Idn1, plg3Idn1);

                    plugins = repo.SearchPrimaryCompanyPlugin(new TrnStringArrayFilter(plg1Idn1.CompanyId, plg2Idn1Primary.CompanyId, plg3Idn1.CompanyId, plg1Idn2.CompanyId, plg2Idn2.CompanyId, plg3Idn2Primary.CompanyId, plg1Idn3Primary.CompanyId, plg2Idn3.CompanyId, plg3Idn3.CompanyId));
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg3Idn2Primary = plugins.Where(x => x.Id == plg3Idn2Primary.Id).FirstOrDefault();
                    expctedPlg1Idn3Primary = plugins.Where(x => x.Id == plg1Idn3Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn2Primary, plg3Idn2Primary);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);


                    expctedPlg2Idn1Primary = repo.SearchPrimaryCompanyPlugin(company1.Id);
                    validatePlugin(plg2Idn1Primary, expctedPlg2Idn1Primary);

                    expctedPlg3Idn2Primary = repo.SearchPrimaryCompanyPlugin(company2.Id);
                    validatePlugin(plg3Idn2Primary, expctedPlg3Idn2Primary);

                    plg1Idn1.ClientCertificatePassword = "CLIPWD1IDN1UPD";
                    plg1Idn1.ClientCertificateRawContent = new byte[] { 1, 2, 3, 4, 5, 6 };
                    plg1Idn1.ConnectionFactory = "ConnectionFactory1IDN1UPD";
                    plg1Idn1.Description = "Description1IDN1UPD";
                    plg1Idn1.DeviceSecurityKeysAddress = "DeviceSecurityKeysAddress1IDN1UPD";
                    plg1Idn1.PrimaryAddress = "PrimaryAddress1IDN1UPD";
                    plg1Idn1.PrimaryAddressFeatures = "PrimaryAddressFeatures1IDN1UPD";
                    plg1Idn1.SecondaryAddress = "SecondaryAddress1IDN1UPD";
                    plg1Idn1.SecondaryAddressFeatures = "SecondaryAddressFeatures1IDN1UPD";
                    plg1Idn1.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.Https;
                    plg1Idn1.ServiceCertificatePassword = "ServiceCertificatePassword1IDN1UPD";
                    plg1Idn1.ServiceCertificateRawContent = new byte[] { 7, 8, 9 };
                    plg1Idn1.WSUrl = "EndUserDeviceConfigurationUrl1IDN1UPD";
                    plg1Idn1.WSServerFeatures = "WSServerFeaturesUrl1IDN1UPD";

                    var plg1Idn1Updated = repo.Update(plg1Idn1);
                    validatePlugin(plg1Idn1, plg1Idn1Updated);

                    string codmsePlg1Idn1 = "21321321";
                    string codmsePlg1Idn2 = "23235";
                    string codmseIdn3 = "843gfd348";

                    string idtltPlg1Idn1 = "idtltlPlg1Idn1";
                    string idtltPlg1Idn2 = "idtltlPlg1Idn2";
                    string idtltIdn3 = "idtltlIdn3";

                    MSE msePlg1Idn1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn1, codmsePlg1Idn1, idtltPlg1Idn1);
                    msePlg1Idn1 = MSEDB.Create(msePlg1Idn1, uow);

                    MSE msePlg1Idn2 = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, idn2, codmsePlg1Idn2, idtltPlg1Idn2);
                    msePlg1Idn2 = MSEDB.Create(msePlg1Idn2, uow);

                    MSE mseIdn3 = SampleORM.BuildSampleMSE(MdmServiceKind.Gas, uow.Context, idn3, codmseIdn3, idtltIdn3);
                    mseIdn3 = MSEDB.Create(mseIdn3, uow);

                    UTE utePlg1Idn1 = SampleORM.BuildSampleUTE(msePlg1Idn1.KS, uow.Context, msePlg1Idn1.IDN, "23533d23d2d2");
                    utePlg1Idn1 = UTEDB.Create(utePlg1Idn1, uow);

                    UTE utePlg1Idn2 = SampleORM.BuildSampleUTE(msePlg1Idn2.KS, uow.Context, msePlg1Idn2.IDN, "dfvfvrevre");
                    utePlg1Idn2 = UTEDB.Create(utePlg1Idn2, uow);

                    MMU mmu1 = SampleORM.BuildSampleMMU(utePlg1Idn1, msePlg1Idn1, uow.Context);
                    mmu1.DMOF = DateTime.MaxValue;
                    mmu1 = MMUDB.Create(mmu1, uow);

                    MMU mmu2 = SampleORM.BuildSampleMMU(utePlg1Idn2, msePlg1Idn2, uow.Context);
                    mmu2.DMOF = DateTime.MaxValue;
                    mmu2 = MMUDB.Create(mmu2, uow);


                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg3Idn2Primary = plugins.Where(x => x.Id == plg3Idn2Primary.Id).FirstOrDefault();
                    expctedPlg1Idn3Primary = plugins.Where(x => x.Id == plg1Idn3Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn2Primary, plg3Idn2Primary);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);

                    plugins = repo.Search(new InternalHesPluginV1Filters { RemoteReadingId = new TrnStringArrayFilter(idtltPlg1Idn1, idtltPlg1Idn2, idtltIdn3) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg3Idn2Primary = plugins.Where(x => x.Id == plg3Idn2Primary.Id).FirstOrDefault();
                    expctedPlg1Idn3Primary = plugins.Where(x => x.Id == plg1Idn3Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn2Primary, plg3Idn2Primary);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);

                    bool isLinked = repo.IsLinkedToDevices(plg1Idn1.Id);
                    AssertTrue(!isLinked);

                    var mplg1KeyIdn1 = TrnModelKey.FromId<M_PLGKEY>(plg1Idn1.Id, uow.Encryptor);
                    M_PLGMSE m_plgmseCodmsePlg1Idn1 = new M_PLGMSE() { IDN = mplg1KeyIdn1.IDN, KPL = mplg1KeyIdn1.KPL, KSE = msePlg1Idn1.KSE };
                    m_plgmseCodmsePlg1Idn1 = M_PLGMSEDB.Create(m_plgmseCodmsePlg1Idn1, uow);

                    isLinked = repo.IsLinkedToDevices(plg1Idn1.Id);
                    AssertTrue(isLinked);

                    isLinked = repo.IsLinkedToDevices(plg1Idn2.Id);
                    AssertTrue(!isLinked);

                    var mplg1KeyIdn2 = TrnModelKey.FromId<M_PLGKEY>(plg1Idn2.Id, uow.Encryptor);
                    M_PLGMSE m_plgmseCodmsePlg1Idn2 = new M_PLGMSE() { IDN = mplg1KeyIdn2.IDN, KPL = mplg1KeyIdn2.KPL, KSE = msePlg1Idn2.KSE };
                    m_plgmseCodmsePlg1Idn2 = M_PLGMSEDB.Create(m_plgmseCodmsePlg1Idn2, uow);

                    isLinked = repo.IsLinkedToDevices(plg1Idn2.Id);
                    AssertTrue(isLinked);

                    plugins = repo.Search(null);
                    AssertTrue(plugins.Count() == 9);

                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg1Idn1 = plugins.Where(x => x.Id == plg1Idn1.Id).FirstOrDefault();
                    expctedPlg1Idn2 = plugins.Where(x => x.Id == plg1Idn2.Id).FirstOrDefault();
                    expctedPlg1Idn3Primary = plugins.Where(x => x.Id == plg1Idn3Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg1Idn1, plg1Idn1);
                    validatePlugin(expctedPlg1Idn2, plg1Idn2);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);

                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3), SupplyPointCode = new TrnStringArrayFilter(utePlg1Idn1.CODUTE), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(plg1Idn1.Kind) });
                    AssertTrue(plugins.Count() == 1);

                    expctedPlg1Idn1 = plugins.Where(x => x.Id == plg1Idn1.Id).FirstOrDefault();
                    validatePlugin(expctedPlg1Idn1, plg1Idn1);

                    int count = repo.Delete(plg1Idn1.Id);
                    AssertTrue(count == 1);

                    isLinked = repo.IsLinkedToDevices(plg1Idn1.Id);
                    AssertTrue(!isLinked);

                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg1Idn2 = plugins.Where(x => x.Id == plg1Idn2.Id).FirstOrDefault();
                    expctedPlg1Idn3Primary = plugins.Where(x => x.Id == plg1Idn3Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg1Idn2, plg1Idn2);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);

                    plugins = repo.Search(null);
                    AssertTrue(plugins.Count() == 8);

                    count = repo.Delete(plg1Idn3Primary.Id);
                    AssertTrue(count == 1);

                    plugins = repo.Search(null);
                    AssertTrue(plugins.Count() == 7);

                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3) });
                    AssertTrue(plugins.Count() == 2);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg1Idn2 = plugins.Where(x => x.Id == plg1Idn2.Id).FirstOrDefault();

                    plugins = repo.SearchPrimaryCompanyPlugin(new TrnStringArrayFilter(plg1Idn1.CompanyId, plg2Idn1Primary.CompanyId, plg3Idn1.CompanyId, plg1Idn2.CompanyId, plg2Idn2.CompanyId, plg3Idn2Primary.CompanyId, plg1Idn3Primary.CompanyId, plg2Idn3.CompanyId, plg3Idn3.CompanyId));
                    AssertTrue(plugins.Count() == 2);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg3Idn2Primary = plugins.Where(x => x.Id == plg3Idn2Primary.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg3Idn2Primary, plg3Idn2Primary);
                    validatePlugin(expctedPlg1Idn3Primary, plg1Idn3Primary);

                    plugins = repo.Search(new InternalHesPluginV1Filters { DeviceSerialNumber = new TrnStringArrayFilter(codmsePlg1Idn1, codmsePlg1Idn2, codmseIdn3), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Terranova) });
                    AssertTrue(plugins.Count() == 2);

                    expctedPlg2Idn1Primary = plugins.Where(x => x.Id == plg2Idn1Primary.Id).FirstOrDefault();
                    expctedPlg1Idn2 = plugins.Where(x => x.Id == plg1Idn2.Id).FirstOrDefault();

                    validatePlugin(expctedPlg2Idn1Primary, plg2Idn1Primary);
                    validatePlugin(expctedPlg1Idn2, plg1Idn2);

                    plugins = repo.Search(new InternalHesPluginV1Filters { Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat), CompanyId = new TrnStringArrayFilter(company1.Id, company2.Id, company3.Id) });
                    AssertTrue(plugins.Count() == 3);

                    expctedPlg3Idn1 = plugins.Where(x => x.Id == plg3Idn1.Id).FirstOrDefault();
                    expctedPlg2Idn2 = plugins.Where(x => x.Id == plg2Idn2.Id).FirstOrDefault();
                    expctedPlg3Idn3 = plugins.Where(x => x.Id == plg3Idn3.Id).FirstOrDefault();

                    validatePlugin(expctedPlg3Idn1, plg3Idn1);
                    validatePlugin(expctedPlg2Idn2, plg2Idn2);
                    validatePlugin(expctedPlg3Idn3, plg3Idn3);

                    plugins = repo.Search(new InternalHesPluginV1Filters { RemoteReadingId = new TrnStringArrayFilter(idtltPlg1Idn1) });
                    AssertTrue(plugins.Count() == 1);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}
