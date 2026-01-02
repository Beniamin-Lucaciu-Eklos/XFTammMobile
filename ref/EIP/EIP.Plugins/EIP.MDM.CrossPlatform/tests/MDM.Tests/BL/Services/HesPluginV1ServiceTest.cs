using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class HesPluginV1ServiceTest : MdmNonParallelTester
    {
        private IHesPluginV1Service BuildHesPluginService(HesPluginV1UnitOfWork uow)
        {
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

            IHesPluginV1Service svc = new HesPluginV1Service(repoPlugin, repoEventTrigger)
            { UnitOfWork = uow };

            return svc;
        }

        [Fact]
        public void HesPluginV1ServiceTest_LoadDevicePlugin()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    string otheridn = "ABCD";
                    var company = SampleDto.CreateSampleCompany(idn, uow);
                    var othercompany = SampleDto.CreateSampleCompany(otheridn, uow);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id, othercompany.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id, othercompany.Id });

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id });

                    CleanUpDbTables(uow, "M_PLG", "M_PLGMSE");

                    Func<string, HesPluginV1> load = (deviceSerialNumber) =>
                    {
                        var result = svc.LoadByDeviceSerialNumberForApi(deviceSerialNumber, new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        return result.Data.ConvertTo<HesPluginV1>();
                    };

                    Action<HesPluginV1, bool, M_PLG> validatePlugin = (hp, isPrimary, plg) =>
                    {
                        AssertTrue(hp.Id == plg.GetId(uow.Encryptor));
                        AssertTrue(isPrimary == plg.FPY);
                        Validate(plg.DPL, hp.Description);
                        AssertTrue(hp.Kind.Value == plg.TYP);
                        Validate(plg.URL, hp.PrimaryAddress);
                        Validate(plg.URL2, hp.SecondaryAddress);
                        Validate(plg.URLKWS, hp.DeviceSecurityKeysAddress);
                        if (!plg.CUSPARS.IsNullOrEmpty())
                        {
                            AssertTrue(!hp.ConnectionFactory.IsNullOrEmpty() || hp.SecurityImplementationKind.Value.HasValue);
                        }
                        Validate(plg.EFEAT, hp.PrimaryAddressFeatures);
                        Validate(plg.EFEAT2, hp.SecondaryAddressFeatures);
                        Validate(plg.PWDCLI, hp.ClientCertificatePassword);
                        Validate(plg.PWDSER, hp.ServiceCertificatePassword);
                        if (plg.CERCLI == null)
                            AssertTrue(hp.ClientCertificateRawContent == null);
                        else
                            AssertTrue(hp.ClientCertificateRawContent != null && plg.CERCLI.Length == hp.ClientCertificateRawContent.Length);
                        if (plg.CERSER == null)
                            AssertTrue(hp.ServiceCertificateRawContent == null);
                        else
                            AssertTrue(hp.ServiceCertificateRawContent != null && plg.CERSER.Length == hp.ServiceCertificateRawContent.Length);
                    };

                    var mplg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url1", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, true);
                    mplg1 = M_PLGDB.Create(mplg1, uow);

                    var mplg2 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url2", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, false);
                    mplg2 = M_PLGDB.Create(mplg2, uow);

                    var mplgOtherCompany = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, otheridn, true);
                    mplgOtherCompany = M_PLGDB.Create(mplgOtherCompany, uow);

                    MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn, "21321321");
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(mse.KS, uow.Context, mse.IDN, "23533d23d2d2");
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu1 = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                    mmu1.DMOF = DateTime.MaxValue;
                    mmu1 = MMUDB.Create(mmu1, uow);

                    var iplg = load(mse.CODMSE);
                    validatePlugin(iplg, true, mplg1);

                    M_PLGMSE m_plgmsePlg2 = new M_PLGMSE() { IDN = mplg2.IDN, KPL = mplg2.KPL, KSE = mse.KSE };
                    m_plgmsePlg2 = M_PLGMSEDB.Create(m_plgmsePlg2, uow);

                    iplg = load(mse.CODMSE);
                    validatePlugin(iplg, false, mplg2);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void HesPluginV1ServiceTest_SearchPlugins()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var hesPluginService = BuildHesPluginService(uow);

                    CleanUpDbTables(uow, "M_PLG", "M_PLGMSE");

                    Func<HesPluginV1Constraints, HesPluginV1Filters, TrnSearchSettingsV1, List<HesPluginV1>> loadPlugins = (constraints, filters, settings) =>
                    {
                        var result = hesPluginService.SearchForApi(constraints, filters, settings);
                        return result.Data.ConvertTo<List<HesPluginV1>>();
                    };

                    Action<HesPluginV1, List<HesPluginV1>> validatePlugin = (expectedPlugin, serchedPlugins) =>
                    {
                        var item = serchedPlugins.Find(el => el.PrimaryAddress == expectedPlugin.PrimaryAddress);
                        AssertObjectsEqual(item, expectedPlugin);
                    };

                    SINFO sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    string companyId = new SINFO { IDN = sinfo.IDN }.GetId(uow.Context.Encryptor);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { companyId });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { companyId });

                    M_PLG mplgdb = new();

                    mplgdb = M_PLGDB.Create(
                        SampleORM.BuildSampleM_PLG(
                        MdmHesPluginKind.Terranova, "url1",
                        SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context,
                        sinfo.IDN, true),
                        uow);

                    var terranovaPlg = HesPluginV1MappingHelper.MapInternalHesPluginV1(mplgdb, uow.Context).ToHesPluginV1(uow.Context);

                    mplgdb = M_PLGDB.Create(
                        SampleORM.BuildSampleM_PLG(
                        MdmHesPluginKind.EnelTwoBeat, "url2",
                        SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context,
                        sinfo.IDN, false),
                        uow);

                    var enelPlg = HesPluginV1MappingHelper.MapInternalHesPluginV1(mplgdb, uow.Context).ToHesPluginV1(uow.Context);

                    HesPluginV1Constraints constraints = new()
                    {
                        CompanyId = companyId
                    };

                    //Test serach plugins
                    TrnSearchSettingsV1 settings = new();
                    HesPluginV1Filters filters = new();

                    List<HesPluginV1> searchedPlugins = loadPlugins(constraints, filters, settings);
                    Assert.True(searchedPlugins.Count() == 2);       
                    validatePlugin(terranovaPlg, searchedPlugins);
                    validatePlugin(enelPlg, searchedPlugins);

                    //Test for Terranova plugin
                    filters.Description = new TrnStringFilter(terranovaPlg.Description);
                    filters.Id = new TrnStringFilter(terranovaPlg.Id);
                    filters.Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(terranovaPlg.Kind.Value.Value);

                    searchedPlugins = loadPlugins(constraints, filters, settings);
                    Assert.True(searchedPlugins.Count() == 1);
                    validatePlugin(terranovaPlg, searchedPlugins);

                    //Test for Enel Two Beat plugin
                    filters.Description = new TrnStringFilter(enelPlg.Description);
                    filters.Id = new TrnStringFilter(enelPlg.Id);
                    filters.Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(enelPlg.Kind.Value.Value);

                    searchedPlugins = loadPlugins(constraints, filters, settings);
                    Assert.True(searchedPlugins.Count() == 1);
                    validatePlugin(enelPlg, searchedPlugins);

                    //Test for settings
                    settings.AddProperties(MdmProperty.Kind);
                    filters = new HesPluginV1Filters();
                    filters.Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(terranovaPlg.Kind.Value.Value);

                    var expectedPlugin = new HesPluginV1()
                    {
                        Kind = MdmHesPluginKind.Terranova.Wrap(TestContext)
                    };

                    searchedPlugins = loadPlugins(constraints, filters, settings);   
                    Assert.True(searchedPlugins.Count() == 1);

                    AssertObjectsEqual(expectedPlugin, searchedPlugins.FirstOrDefault());

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void HesPluginV1ServiceTest_LoadUpdateCompanySettings()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    string otheridn = "ABCD";
                    var company = SampleDto.CreateSampleCompany(idn, uow);
                    var othercompany = SampleDto.CreateSampleCompany(otheridn, uow);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id, othercompany.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id, othercompany.Id });

                    CleanUpDbTables(uow, "M_PLG");

                    Func<HesPluginCompanySettingsV1> loadSettings = () =>
                    {
                        var result = svc.LoadCompanySettingsForApi(new HesPluginV1Constraints { CompanyId = company.Id }, new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        return result.Data.ConvertTo<HesPluginCompanySettingsV1>();
                    };

                    Func<HesPluginCompanySettingsV1, HesPluginCompanySettingsV1> updateSettings = (request) =>
                    {
                        var result = svc.UpdateForApi(request) as TrnDataOutcome<HesPluginCompanySettingsV1>;
                        return result.Data;
                    };

                    Func<HesPluginCompanySettingsV1, string, bool> caseOfMissingParameterException = (settings, mdmProperty) =>
                    {
                        try
                        {
                            var updatedSettings = updateSettings(settings);
                            AssertTrue(false, "Expected an exception");
                        }
                        catch (TrnMissingParameterException ex)
                        {
                            Assert.Equal(TrnErrorCode.MissingParameter, ex.ErrorCode);
                            Assert.Equal(mdmProperty, ex.DetailsMessage);
                        }
                        return true;
                    };

                    Func<HesPluginCompanySettingsV1, string, bool> caseOfWrongParameterException = (settings, mdmProperty) =>
                    {
                        try
                        {
                            var updatedSettings = updateSettings(settings);
                            AssertTrue(false, "Expected an exception");
                        }
                        catch (TrnWrongParameterException ex)
                        {
                            Assert.Equal(TrnErrorCode.WrongParameter, ex.ErrorCode);
                            Assert.Equal(mdmProperty, ex.Properties[0].Key);
                        }
                        return true;
                    };

                    Action<HesPluginCompanySettingsV1> validateCompany = (cSett) =>
                    {
                        AssertTrue(!cSett.Company.Id.IsNullOrEmpty());
                        AssertTrue(cSett.Company.Id == company.Id);
                    };

                    Action<HesPluginV1, bool, M_PLG> validatePlugin = (hp, isPrimary, plg) =>
                    {
                         AssertTrue(hp.Id == plg.GetId(uow.Encryptor));
                         AssertTrue(isPrimary == plg.FPY);
                         Validate(plg.DPL, hp.Description);
                         AssertTrue(hp.Kind.Value == plg.TYP);
                         Validate(plg.URL, hp.PrimaryAddress);
                         Validate(plg.URL2, hp.SecondaryAddress);
                         Validate(plg.URLKWS, hp.DeviceSecurityKeysAddress);
                         if (!plg.CUSPARS.IsNullOrEmpty())
                         {
                             AssertTrue(!hp.ConnectionFactory.IsNullOrEmpty() || hp.SecurityImplementationKind.Value.HasValue);
                         }
                         Validate(plg.EFEAT, hp.PrimaryAddressFeatures);
                         Validate(plg.EFEAT2, hp.SecondaryAddressFeatures);
                         Validate(plg.PWDCLI, hp.ClientCertificatePassword);
                         Validate(plg.PWDSER, hp.ServiceCertificatePassword);
                         if (plg.CERCLI == null)
                             AssertTrue(hp.ClientCertificateRawContent == null);
                         else
                             AssertTrue(hp.ClientCertificateRawContent != null && plg.CERCLI.Length == hp.ClientCertificateRawContent.Length);
                         if (plg.CERSER == null)
                             AssertTrue(hp.ServiceCertificateRawContent == null);
                         else
                             AssertTrue(hp.ServiceCertificateRawContent != null && plg.CERSER.Length == hp.ServiceCertificateRawContent.Length);
                    };

                    Action<HesPluginV1, HesPluginV1, bool, bool> validate = (expected, value, changeClientPassword, changeServicePassword) =>
                    {
                        if (expected == null)
                            AssertTrue(value == null);
                        else
                        {
                            AssertTrue(value != null);
                            if (!expected.Id.IsNullOrEmpty())
                                AssertTrue(expected.Id == value.Id);
                            Validate(expected.Description, value.Description);
                            AssertTrue(expected.Kind.Value == value.Kind.Value);
                            Validate(expected.PrimaryAddress, value.PrimaryAddress);
                            Validate(expected.SecondaryAddress, value.SecondaryAddress);
                            Validate(expected.DeviceSecurityKeysAddress, value.DeviceSecurityKeysAddress);
                            Validate(expected.ConnectionFactory, value.ConnectionFactory);
                            AssertTrue(expected.SecurityImplementationKind.IfNull(() => MdmHesMeterKeyClientSecurityImplementationKind.None) == value.SecurityImplementationKind.IfNull(() => MdmHesMeterKeyClientSecurityImplementationKind.None));
                            Validate(expected.PrimaryAddressFeatures, value.PrimaryAddressFeatures);
                            Validate(expected.SecondaryAddressFeatures, value.SecondaryAddressFeatures);
                            Validate(changeClientPassword && !expected.ClientCertificatePassword.IsNullOrEmpty() ? uow.Encryptor.Encrypt(expected.ClientCertificatePassword) : expected.ClientCertificatePassword, value.ClientCertificatePassword);
                            Validate(changeServicePassword && !expected.ServiceCertificatePassword.IsNullOrEmpty() ? uow.Encryptor.Encrypt(expected.ServiceCertificatePassword) : expected.ServiceCertificatePassword, value.ServiceCertificatePassword);
                            Validate(expected.ClientCertificateRawContent, value.ClientCertificateRawContent);
                            Validate(expected.ServiceCertificateRawContent, value.ServiceCertificateRawContent);
                        }
                    };

                    Action<HesPluginCompanySettingsV1, HesPluginCompanySettingsV1, bool, bool, bool, bool> validateSettings = (expected, value, changeClientPasswordPrimary, changeServicePasswordPrimary, changeClientPasswordSecondary, changeServicePasswordSecondary) =>
                    {
                        Validate(expected.IsPrimaryHesPluginEnabled, value.IsPrimaryHesPluginEnabled);
                        Validate(expected.IsSecondaryHesPluginEnabled, value.IsSecondaryHesPluginEnabled);
                        validate(expected.PrimaryHesPlugin, value.PrimaryHesPlugin, changeClientPasswordPrimary, changeServicePasswordPrimary);
                        validate(expected.SecondaryHesPlugin, value.SecondaryHesPlugin, changeClientPasswordSecondary, changeServicePasswordSecondary);
                    };

                    var settings = loadSettings();

                    validateCompany(settings);
                    AssertTrue(!settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(!settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);

                    var mplgOtherCompany = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, otheridn, true, clientCertificateDnsIdentity: null, serviceCertificateDnsIdentity: null);
                    mplgOtherCompany = M_PLGDB.Create(mplgOtherCompany, uow);

                    settings = loadSettings();

                    validateCompany(settings);
                    AssertTrue(!settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(!settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    Assert.Null(settings.SecondaryHesPlugin.ClientCertificateDnsIdentity);
                    Assert.Null(settings.SecondaryHesPlugin.ServiceCertificateDnsIdentity);

                    var mplg2 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url", "noUrl", uow.Context, idn, false, clientCertificateDnsIdentity: "testDnsCli", serviceCertificateDnsIdentity: "testDnsSer");
                    mplg2 = M_PLGDB.Create(mplg2, uow);

                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(!settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(!settings.SecondaryHesPlugin.Id.IsNullOrEmpty());
                    validatePlugin(settings.SecondaryHesPlugin, false, mplg2);
                    Assert.Equal("testDnsCli", settings.SecondaryHesPlugin.ClientCertificateDnsIdentity);
                    Assert.Equal("testDnsSer", settings.SecondaryHesPlugin.ServiceCertificateDnsIdentity);

                    var mplg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "url", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, true);
                    mplg1 = M_PLGDB.Create(mplg1, uow);

                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin.Id.IsNullOrEmpty());
                    AssertTrue(!settings.SecondaryHesPlugin.Id.IsNullOrEmpty());
                    validatePlugin(settings.PrimaryHesPlugin, true, mplg1);
                    validatePlugin(settings.SecondaryHesPlugin, false, mplg2);

                    M_PLGDB.Delete(mplg2, uow);

                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(!settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin.Id.IsNullOrEmpty());
                    AssertTrue(settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    validatePlugin(settings.PrimaryHesPlugin, true, mplg1);

                    M_PLGDB.Delete(mplg1, uow);

                    settings = loadSettings();

                    validateCompany(settings);
                    AssertTrue(!settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(!settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);

                    // MdmHesPluginKind.EnelTwoBeat update tests
                    settings.IsPrimaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, true).ToHesPluginV1(uow.Context);
                    settings.PrimaryHesPlugin.Description = "Primary hes";
                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword";
                    settings.IsSecondaryHesPluginEnabled = false;
                    settings.SecondaryHesPlugin = null;
                    settings.PrimaryHesPlugin.ClientCertificateDnsIdentity = "Trnv1";
                    settings.PrimaryHesPlugin.ServiceCertificateDnsIdentity = "Trnv2";

                    var updatedSettings = updateSettings(settings);
                    validateSettings(settings, updatedSettings, true, false, false, false);
                    Assert.Equal("Trnv1", settings.PrimaryHesPlugin.ClientCertificateDnsIdentity);
                    Assert.Equal("Trnv2", settings.PrimaryHesPlugin.ServiceCertificateDnsIdentity);

                    settings.PrimaryHesPlugin = updatedSettings.PrimaryHesPlugin;
                    settings.IsSecondaryHesPluginEnabled = true;
                    settings.SecondaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, false).ToHesPluginV1(uow.Context);
                    settings.SecondaryHesPlugin.Description = "Secondary hes";

                    updatedSettings = updateSettings(settings);
                    validateSettings(settings, updatedSettings, false, false, false, false);

                    settings.SecondaryHesPlugin = updatedSettings.SecondaryHesPlugin;
                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePasswordNew";
                    settings.PrimaryHesPlugin.ServiceCertificatePassword = "ServiceCertificatePassword";
                    settings.PrimaryHesPlugin.ClientCertificateDnsIdentity = "updatedDns1";
                    settings.PrimaryHesPlugin.ServiceCertificateDnsIdentity = "updatedDns2";

                    updatedSettings = updateSettings(settings);
                    validateSettings(settings, updatedSettings, true, true, false, false);
                    Assert.Equal("updatedDns1", settings.PrimaryHesPlugin.ClientCertificateDnsIdentity);
                    Assert.Equal("updatedDns2", settings.PrimaryHesPlugin.ServiceCertificateDnsIdentity);

                    settings.PrimaryHesPlugin = updatedSettings.PrimaryHesPlugin;
                    settings.IsSecondaryHesPluginEnabled = false;

                    updatedSettings = updateSettings(settings);
                    settings.SecondaryHesPlugin = null;
                    validateSettings(settings, updatedSettings, false, false, false, false);

                    settings.SecondaryHesPlugin = updatedSettings.SecondaryHesPlugin;
                    settings.IsPrimaryHesPluginEnabled = false;

                    updatedSettings = updateSettings(settings);
                    settings.PrimaryHesPlugin = null;
                    validateSettings(settings, updatedSettings, false, false, false, false);

                    // test validation with EnelTwoBeatSecureWithToken
                    settings.IsPrimaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, true).ToHesPluginV1(uow.Context);
                    settings.PrimaryHesPlugin.Description = "Primary hes";
                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword"; settings.IsSecondaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap();
                    settings.IsSecondaryHesPluginEnabled = false;
                    caseOfMissingParameterException(settings, MdmProperty.AccessTokenUrl);

                    settings.IsPrimaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, true).ToHesPluginV1(uow.Context);
                    settings.PrimaryHesPlugin.Description = "Primary hes";
                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword"; 
                    settings.IsSecondaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure.Wrap();
                    settings.IsSecondaryHesPluginEnabled = true;
                    settings.SecondaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, true).ToHesPluginV1(uow.Context);
                    settings.SecondaryHesPlugin.Description = "Secondary hes";
                    settings.SecondaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword";
                    settings.SecondaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap();
                    caseOfMissingParameterException(settings, MdmProperty.AccessTokenUrl);

                    string testTokenUrl = "http://testat.com";
                    string testUserId = "testuserid";
                    settings.IsPrimaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.EnelTwoBeat, true).ToHesPluginV1(uow.Context);
                    settings.PrimaryHesPlugin.Description = "Primary hes";
                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword"; 
                    settings.IsSecondaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap();
                    settings.PrimaryHesPlugin.AccessTokenUrl = testTokenUrl;
                    settings.PrimaryHesPlugin.AccessTokenUserId = testUserId;
                    settings.IsSecondaryHesPluginEnabled = false;
                    settings.SecondaryHesPlugin = null;
                    updatedSettings = updateSettings(settings);
                    Assert.Equal(testTokenUrl, updatedSettings.PrimaryHesPlugin.AccessTokenUrl);
                    Assert.Equal(testUserId, updatedSettings.PrimaryHesPlugin.AccessTokenUserId);
                    Assert.Null(updatedSettings.SecondaryHesPlugin);

                    // MdmHesPluginKind.Terranova update tests
                    settings.IsPrimaryHesPluginEnabled = true;
                    settings.PrimaryHesPlugin = SampleDto.BuildSampleInternalHesPluginV1(uow.Context, company.Id, MdmHesPluginKind.Terranova, true).ToHesPluginV1(uow.Context);
                    settings.PrimaryHesPlugin.Id = updatedSettings.PrimaryHesPlugin.Id;
                    updatedSettings = updateSettings(settings);
                    validateSettings(settings, updatedSettings, true, true, false, false);
                                        
                    settings.PrimaryHesPlugin.PrimaryAddressFeatures = "PrimaryAddressFeatures";
                    caseOfWrongParameterException(settings, MdmProperty.PrimaryAddressFeatures);
                    settings.PrimaryHesPlugin.PrimaryAddressFeatures = null;

                    settings.PrimaryHesPlugin.SecondaryAddress = "SecondaryAddress";
                    caseOfWrongParameterException(settings, MdmProperty.SecondaryAddress);
                    settings.PrimaryHesPlugin.SecondaryAddress = null;

                    settings.PrimaryHesPlugin.SecondaryAddressFeatures = "SecondaryAddressFeatures";
                    caseOfWrongParameterException(settings, MdmProperty.SecondaryAddressFeatures);
                    settings.PrimaryHesPlugin.SecondaryAddressFeatures = null;

                    settings.PrimaryHesPlugin.AccessTokenUrl = "AccessTokenUrl";
                    caseOfWrongParameterException(settings, MdmProperty.AccessTokenUrl);
                    settings.PrimaryHesPlugin.AccessTokenUrl = null;

                    settings.PrimaryHesPlugin.AccessTokenUserId = "AccessTokenUserId";
                    caseOfWrongParameterException(settings, MdmProperty.AccessTokenUserId);
                    settings.PrimaryHesPlugin.AccessTokenUserId = null;

                    settings.PrimaryHesPlugin.ConnectionFactory = "ConnectionFactory";
                    caseOfWrongParameterException(settings, MdmProperty.ConnectionFactory);
                    settings.PrimaryHesPlugin.ConnectionFactory = null;

                    settings.PrimaryHesPlugin.ClientCertificateRawContent = new byte[1] { 0xFF };
                    caseOfWrongParameterException(settings, MdmProperty.ClientCertificateRawContent);
                    settings.PrimaryHesPlugin.ClientCertificateRawContent = null;

                    settings.PrimaryHesPlugin.ClientCertificatePassword = "ClientCertificatePassword";
                    caseOfWrongParameterException(settings, MdmProperty.ClientCertificatePassword);
                    settings.PrimaryHesPlugin.ClientCertificatePassword = null;

                    settings.PrimaryHesPlugin.ServiceCertificateRawContent = new byte[1] { 0xFF };
                    caseOfWrongParameterException(settings, MdmProperty.ServiceCertificateRawContent);
                    settings.PrimaryHesPlugin.ServiceCertificateRawContent = null;

                    settings.PrimaryHesPlugin.ServiceCertificatePassword = "ServiceCertificatePassword";
                    caseOfWrongParameterException(settings, MdmProperty.ServiceCertificatePassword);
                    settings.PrimaryHesPlugin.ServiceCertificatePassword = null; 
                    
                    settings.PrimaryHesPlugin.AccessTokenUrl = "AccessTokenUrl";
                    caseOfWrongParameterException(settings, MdmProperty.AccessTokenUrl);
                    settings.PrimaryHesPlugin.AccessTokenUrl = null;

                    settings.PrimaryHesPlugin.AccessTokenUrl = "AccessTokenUrl";
                    caseOfWrongParameterException(settings, MdmProperty.AccessTokenUrl);
                    settings.PrimaryHesPlugin.AccessTokenUrl = null;

                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.Https.Wrap(uow.Context);
                    caseOfWrongParameterException(settings, MdmProperty.SecurityImplementationKind);

                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecure.Wrap(uow.Context);
                    caseOfWrongParameterException(settings, MdmProperty.SecurityImplementationKind);

                    settings.PrimaryHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap(uow.Context);
                    caseOfWrongParameterException(settings, MdmProperty.SecurityImplementationKind);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void HesPluginV1ServiceTest_LoadUpdateEnabledProtocolCodes()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    string otheridn = "ABCD";
                    var company = SampleDto.CreateSampleCompany(idn, uow);
                    var othercompany = SampleDto.CreateSampleCompany(otheridn, uow);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id, othercompany.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id, othercompany.Id });

                    CleanUpDbTables(uow, "M_PLG", "M_TRIG");

                    var triggerSettings = new TriggerManagementSettingsV1() { EnabledTriggers = new List<string>() { MdmEventTriggerAction.TrnHesProtocolCodesUpdate } };
                    uow.Framework.CreateOrUpdateCompanySwSetting(company.Id, MdmSwSettingConstants.ParamCodeForTriggerManagementSettings, triggerSettings.SerializeAsJson(uow.Context));

                    Func<HesPluginCompanySettingsV1> loadSettings = () =>
                    {
                        var result = svc.LoadCompanySettingsForApi(new HesPluginV1Constraints { CompanyId = company.Id }, new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        return result.Data.ConvertTo<HesPluginCompanySettingsV1>();
                    };

                    Func<HesPluginCompanySettingsV1, HesPluginCompanySettingsV1> updateSettings = (request) =>
                    {
                        var result = svc.UpdateForApi(request) as TrnDataOutcome<HesPluginCompanySettingsV1>;
                        return result.Data;
                    };

                    Action<HesPluginCompanySettingsV1> validateCompany = (cSett) =>
                    {
                        AssertTrue(!cSett.Company.Id.IsNullOrEmpty());
                        AssertTrue(cSett.Company.Id == company.Id);
                    };

                    var mplg1 = SampleORM.BuildSampleM_PLG(MdmHesPluginKind.Terranova, "url1", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, idn, true);
                    mplg1 = M_PLGDB.Create(mplg1, uow);
                    
                    // No enabled protocol code configured
                    // load and check
                    var settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(!settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);

                    // Configure the secondary plugin codes, causing a new PLG to be created
                    //M_PLGKEY newPlgKey = new M_PLGKEY() { IDN = idn, KPL = "321" };
                    settings.IsSecondaryHesPluginEnabled = true;
                    settings.SecondaryHesPlugin.Id = null; // newPlgKey.GetId(uow.Context.Encryptor);
                    settings.SecondaryHesPlugin.Description = "Sample HES Description";
                    settings.SecondaryHesPlugin.Kind = MdmHesPluginKind.Terranova.Wrap();
                    settings.SecondaryHesPlugin.HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.DPEE.ToLower(), DeviceHesProtocolCode.ELSTER_A1700 };

                    // Configure the enabled protocol codes
                    var updatedSettings = updateSettings(settings);

                    // Reload and check
                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    AssertTrue(!settings.SecondaryHesPlugin?.Id.IsNullOrEmpty() ?? true);
                    // Check that the trigger was correctly created
                    var triggerId = settings.PrimaryHesPlugin.Id;
                    var triggerType = MdmEventTriggerType.HesConfiguration;
                    var triggerAction = MdmEventTriggerAction.TrnHesProtocolCodesUpdate;
                    // Primary
                    List<M_TRIG> triggers = Triggers.GetTriggers(uow, settings.PrimaryHesPlugin.Id, triggerType, triggerAction);
                    Assert.Empty(triggers);
                    // Secondary
                    triggers = Triggers.GetTriggers(uow, settings.SecondaryHesPlugin.Id, triggerType, triggerAction);
                    Assert.Single(triggers);
                    Assert.NotNull(triggers[0].DAT);
                    InternalHesConfigurationTriggerInfo protocolCodesConfiguration  = triggers[0].DAT.DeserializeJson<InternalHesConfigurationTriggerInfo>(uow.Context);
                    Assert.Empty(protocolCodesConfiguration.OldHesProtocolCodesEnabled);
                    Assert.Equal(2, protocolCodesConfiguration.HesProtocolCodesEnabled.Count());
                    Assert.Contains(DeviceHesProtocolCode.DPEE, protocolCodesConfiguration.HesProtocolCodesEnabled);
                    Assert.Contains(DeviceHesProtocolCode.ELSTER_A1700, protocolCodesConfiguration.HesProtocolCodesEnabled);

                    // Configure the enabled protocol codes
                    CleanUpDbTables(uow, "M_TRIG");
                    // new
                    settings.PrimaryHesPlugin.HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.EMH };
                    // unchanged
                    settings.SecondaryHesPlugin.HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.DPEE, DeviceHesProtocolCode.ELSTER_A1700 };

                    updatedSettings = updateSettings(settings);

                    // Reload and check
                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin.Id.IsNullOrEmpty());
                    AssertTrue(!settings.SecondaryHesPlugin.Id.IsNullOrEmpty());
                    List<string> codesList = settings.PrimaryHesPlugin.HesProtocolCodesEnabled.AsList<string>();
                    Assert.Single(codesList);
                    Assert.Contains(DeviceHesProtocolCode.EMH, codesList);
                    codesList = settings.SecondaryHesPlugin.HesProtocolCodesEnabled.AsList<string>();
                    Assert.Equal(2, codesList.Count());
                    Assert.Contains(DeviceHesProtocolCode.DPEE, codesList);
                    Assert.Contains(DeviceHesProtocolCode.ELSTER_A1700, codesList);
                    // Check that the trigger was correctly created
                    // Primary
                    triggers = Triggers.GetTriggers(uow, settings.PrimaryHesPlugin.Id, triggerType, triggerAction);
                    Assert.Single(triggers);
                    Assert.NotNull(triggers[0].DAT);
                    protocolCodesConfiguration = triggers[0].DAT.DeserializeJson<InternalHesConfigurationTriggerInfo>(uow.Context);
                    Assert.Empty(protocolCodesConfiguration.OldHesProtocolCodesEnabled);
                    Assert.Single(protocolCodesConfiguration.HesProtocolCodesEnabled);
                    Assert.Contains(DeviceHesProtocolCode.EMH, protocolCodesConfiguration.HesProtocolCodesEnabled);
                    // Secondary: no change in protocol codes, so no trigger should be created
                    triggers = Triggers.GetTriggers(uow, settings.SecondaryHesPlugin.Id, triggerType, triggerAction);
                    Assert.Empty(triggers);

                    // Update with same number of protocol codes
                    CleanUpDbTables(uow, "M_TRIG");
                    // change the protocol code
                    settings.PrimaryHesPlugin.HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.ISKRA_DLMS.ToLower() };
                    // no change in secondary plugin
                    updatedSettings = updateSettings(settings);

                    // Reload and check
                    settings = loadSettings();
                    validateCompany(settings);
                    AssertTrue(settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settings.IsSecondaryHesPluginEnabled);
                    AssertTrue(!settings.PrimaryHesPlugin.Id.IsNullOrEmpty());
                    AssertTrue(!settings.SecondaryHesPlugin.Id.IsNullOrEmpty());
                    codesList = settings.PrimaryHesPlugin.HesProtocolCodesEnabled.AsList<string>();
                    Assert.Single(codesList);
                    Assert.Contains(DeviceHesProtocolCode.ISKRA_DLMS, codesList);
                    codesList = settings.SecondaryHesPlugin.HesProtocolCodesEnabled.AsList<string>();
                    Assert.Equal(2, codesList.Count());
                    Assert.Contains(DeviceHesProtocolCode.DPEE, codesList);
                    Assert.Contains(DeviceHesProtocolCode.ELSTER_A1700, codesList);
                    // Check that the trigger was correctly created for primary plugin
                    // Primary
                    triggers = Triggers.GetTriggers(uow, settings.PrimaryHesPlugin.Id, triggerType, triggerAction);
                    Assert.Single(triggers);
                    Assert.NotNull(triggers[0].DAT);
                    protocolCodesConfiguration = triggers[0].DAT.DeserializeJson<InternalHesConfigurationTriggerInfo>(uow.Context);
                    Assert.Single(protocolCodesConfiguration.OldHesProtocolCodesEnabled);
                    Assert.Single(protocolCodesConfiguration.HesProtocolCodesEnabled);
                    Assert.Contains(DeviceHesProtocolCode.EMH, protocolCodesConfiguration.OldHesProtocolCodesEnabled);
                    Assert.Contains(DeviceHesProtocolCode.ISKRA_DLMS, protocolCodesConfiguration.HesProtocolCodesEnabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void HesPluginV1ServiceTest_CustomParametersTest()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.AddRange(new string[] { company.Id });
                    uow.Context.User.CompanyIdAvailableItems.AddRange(new string[] { company.Id });

                    CleanUpDbTables(uow, "M_PLG");

                    Func<HesPluginCompanySettingsV1> loadSettings = () =>
                    {
                        var result = svc.LoadCompanySettingsForApi(new HesPluginV1Constraints { CompanyId = company.Id }, new WebApi.Query.V1.TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
                        return result.Data.ConvertTo<HesPluginCompanySettingsV1>();
                    };

                    Func<HesPluginCompanySettingsV1, HesPluginCompanySettingsV1> updateSettings = (request) =>
                    {
                        var result = svc.UpdateForApi(request) as TrnDataOutcome<HesPluginCompanySettingsV1>;
                        return result.Data;
                    };

                    Action<HesPluginCompanySettingsV1> ValidatePluginIsNull = (settings) =>
                    {
                        AssertTrue(settings.IsPrimaryHesPluginEnabled == false);
                        AssertTrue(settings.PrimaryHesPlugin != null);
                        AssertTrue(settings.PrimaryHesPlugin.SecurityImplementationKind.HasDefinedValue() == false);
                        AssertTrue(settings.PrimaryHesPlugin.ConnectionFactory == null);
                        AssertTrue(settings.PrimaryHesPlugin.AccessTokenUrl == null);
                        AssertTrue(settings.PrimaryHesPlugin.AccessTokenUserId == null);
                        AssertTrue(settings.PrimaryHesPlugin.MasterfilesTriggerAlignmentMode.HasDefinedValue() == false);
                        AssertTrue(settings.PrimaryHesPlugin.ClientCertificateDnsIdentity == null);
                        AssertTrue(settings.PrimaryHesPlugin.ServiceCertificateDnsIdentity == null);
                        AssertTrue(settings.PrimaryHesPlugin.WSUrl == null);
                    };

                    Action<HesPluginCompanySettingsV1, HesPluginCompanySettingsV1> ValidatePluginsAreEqual = (settingsA, settingsB) =>
                    {
                        AssertTrue(settingsA.IsPrimaryHesPluginEnabled == settingsB.IsPrimaryHesPluginEnabled);
                        AssertTrue(settingsA.PrimaryHesPlugin != null);
                        AssertTrue(settingsA.PrimaryHesPlugin.SecurityImplementationKind.Value == settingsB.PrimaryHesPlugin.SecurityImplementationKind.Value);
                        AssertTrue(settingsA.PrimaryHesPlugin.ConnectionFactory == settingsB.PrimaryHesPlugin.ConnectionFactory);
                        AssertTrue(settingsA.PrimaryHesPlugin.AccessTokenUrl == settingsB.PrimaryHesPlugin.AccessTokenUrl);
                        AssertTrue(settingsA.PrimaryHesPlugin.AccessTokenUserId == settingsB.PrimaryHesPlugin.AccessTokenUserId);
                        AssertTrue(settingsA.PrimaryHesPlugin.MasterfilesTriggerAlignmentMode.Value == settingsB.PrimaryHesPlugin.MasterfilesTriggerAlignmentMode.Value);
                        AssertTrue(settingsA.PrimaryHesPlugin.ClientCertificateDnsIdentity == settingsB.PrimaryHesPlugin.ClientCertificateDnsIdentity);
                        AssertTrue(settingsA.PrimaryHesPlugin.ServiceCertificateDnsIdentity == settingsB.PrimaryHesPlugin.ServiceCertificateDnsIdentity);
                        AssertTrue(settingsA.PrimaryHesPlugin.WSUrl == settingsB.PrimaryHesPlugin.WSUrl);
                    };

                    // no data
                    var settingsLoaded = loadSettings();
                    ValidatePluginIsNull(settingsLoaded);

                    // create
                    var internalCustomParameters = SampleDto.BuildSampleInternalHesPluginV1CustomParametersFakeForEnelTest();
                    var primaryHesPlugin = SampleDto.BuildSampleHesPluginV1(uow.Context, MdmHesPluginKind.EnelTwoBeat, null, null, internalCustomParameters);
                    var settings = SampleDto.BuildSampleHesPluginCompanySettingsV1(company, true, primaryHesPlugin, false, null);

                    var settingsCreated = updateSettings(settings);
                    ValidatePluginsAreEqual(settingsCreated, settings);

                    settingsLoaded = loadSettings();
                    ValidatePluginsAreEqual(settingsCreated, settingsLoaded);

                    // update
                    internalCustomParameters = SampleDto.BuildSampleInternalHesPluginV1CustomParametersFakeForEnelTest(internalCustomParameters.SecurityImplementationKind, internalCustomParameters.ConnectionFactory + "_U", internalCustomParameters.TokenServiceInfo.Url + "_U", internalCustomParameters.TokenServiceInfo.UserId + "_U", internalCustomParameters.MasterfilesTriggerAlignmentMode.Value, internalCustomParameters.ClientCertificateDnsIdentity + "_U", internalCustomParameters.ServiceCertificateDnsIdentity + "_U", internalCustomParameters.WSUrl + "_U");
                    primaryHesPlugin = SampleDto.BuildSampleHesPluginV1(uow.Context, MdmHesPluginKind.EnelTwoBeat, settingsCreated.PrimaryHesPlugin.Id, null, internalCustomParameters);
                    settings = SampleDto.BuildSampleHesPluginCompanySettingsV1(company, true, primaryHesPlugin, false, null);
                    var settingsUpdated = updateSettings(settings);
                    ValidatePluginsAreEqual(settingsUpdated, settings);

                    settingsLoaded = loadSettings();
                    ValidatePluginsAreEqual(settingsUpdated, settingsLoaded);

                    // delete
                    settings.IsPrimaryHesPluginEnabled = false;
                    var settingsDeleted = updateSettings(settings);
                    AssertTrue(settingsDeleted.IsPrimaryHesPluginEnabled == settings.IsPrimaryHesPluginEnabled);
                    AssertTrue(settingsDeleted.PrimaryHesPlugin == null);

                    // no data
                    settingsLoaded = loadSettings();
                    ValidatePluginIsNull(settingsLoaded);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}