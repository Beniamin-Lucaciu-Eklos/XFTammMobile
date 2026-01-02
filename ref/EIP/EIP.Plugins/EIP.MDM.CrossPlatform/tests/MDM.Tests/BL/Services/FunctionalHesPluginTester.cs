using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalHesPluginTester : MdmNonParallelTester
    {
        private IHesPluginV1Service BuildHesPluginService(HesPluginV1UnitOfWork uow)
        {
            var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoEventTrigger = new EventTriggerV1DBRepository() { UnitOfWork = uow };

            IHesPluginV1Service svc = new HesPluginV1Service(repoPlugin, repoEventTrigger)
            { UnitOfWork = uow };

            return svc;
        }

        private HesPluginCompanySettingsV1 LoadSettings(IHesPluginV1Service svc, string companyId)
        {
            var result = svc.LoadCompanySettingsForApi(new HesPluginV1Constraints { CompanyId = companyId }, new TrnSearchSettingsV1());
            return result.Data.ConvertTo<HesPluginCompanySettingsV1>();
        }

        private HesPluginCompanySettingsV1 UpdateSettings(IHesPluginV1Service svc, HesPluginCompanySettingsV1 request)
        {
            var result = svc.UpdateForApi(request);
            return result.Data;
        }

        [Fact(DisplayName = "0030 - #1 - Create Primary Terranova HES plugin")]
        public void FunctionalHesPluginTester_CreatePrimaryTerranovaHesPlugin_Ok()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Terranova",
                            Kind = MdmHesPluginKind.Terranova.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            DeviceSecurityKeysAddress = "urlwschiavi",
                            MasterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Process.Wrap(),
                        },
                        IsSecondaryHesPluginEnabled = false,
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.DeviceSecurityKeysAddress == hesCfg.PrimaryHesPlugin.DeviceSecurityKeysAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.MasterfilesTriggerAlignmentMode.Value == hesCfg.PrimaryHesPlugin.MasterfilesTriggerAlignmentMode.Value);
                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0030 - #2 - Create Primary Enel TB HES plugin")]
        public void FunctionalHesPluginTester_CreatePrimaryEnelTwoBeatTbHesPlugin_Ok()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC ENEL",
                            Kind = MdmHesPluginKind.EnelTwoBeat.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            DeviceSecurityKeysAddress = "urlwschiavi",
                            ConnectionFactory = "connfactory",
                            SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap(),
                            PrimaryAddressFeatures = "funzprinc",
                            SecondaryAddressFeatures = "funzsec",
                            ClientCertificateRawContent = new byte[] { 33 },
                            ServiceCertificateRawContent = new byte[] { 44 },
                            ClientCertificatePassword = "pwdclie",
                            ServiceCertificatePassword = "pwdserv",
                            ClientCertificateDnsIdentity = "dnsclie",
                            ServiceCertificateDnsIdentity = "dnsserv",
                            AccessTokenUrl = "tknurl",
                            AccessTokenUserId = "tknuserid",
                        },
                        IsSecondaryHesPluginEnabled = false,
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddress == hesCfg.PrimaryHesPlugin.SecondaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.DeviceSecurityKeysAddress == hesCfg.PrimaryHesPlugin.DeviceSecurityKeysAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ConnectionFactory == hesCfg.PrimaryHesPlugin.ConnectionFactory);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecurityImplementationKind.Value == hesCfg.PrimaryHesPlugin.SecurityImplementationKind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddressFeatures == hesCfg.PrimaryHesPlugin.PrimaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddressFeatures == hesCfg.PrimaryHesPlugin.SecondaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ClientCertificateRawContent.Length == hesCfg.PrimaryHesPlugin.ClientCertificateRawContent.Length);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ServiceCertificateRawContent.Length == hesCfg.PrimaryHesPlugin.ServiceCertificateRawContent.Length);
                    AssertTrue(!hesCfg.PrimaryHesPlugin.ClientCertificatePassword.IsNullOrEmpty());
                    AssertTrue(!hesCfg.PrimaryHesPlugin.ServiceCertificatePassword.IsNullOrEmpty());
                    AssertTrue(dbSettings.PrimaryHesPlugin.ClientCertificateDnsIdentity == hesCfg.PrimaryHesPlugin.ClientCertificateDnsIdentity);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ServiceCertificateDnsIdentity == hesCfg.PrimaryHesPlugin.ServiceCertificateDnsIdentity);
                    AssertTrue(dbSettings.PrimaryHesPlugin.AccessTokenUrl == hesCfg.PrimaryHesPlugin.AccessTokenUrl);
                    AssertTrue(dbSettings.PrimaryHesPlugin.AccessTokenUserId == hesCfg.PrimaryHesPlugin.AccessTokenUserId);
                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0030 - #3 - Create Primary Atlantica HES plugin")]
        public void FunctionalHesPluginTester_CreatePrimaryAtlanticaHesPlugin_Ok()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Atlantica",
                            Kind = MdmHesPluginKind.Atlantica.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            ConnectionFactory = "connfactory",
                            PrimaryAddressFeatures = "funzprinc",
                            SecondaryAddressFeatures = "funzsec",
                        },
                        IsSecondaryHesPluginEnabled = false,
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddress == hesCfg.PrimaryHesPlugin.SecondaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ConnectionFactory == hesCfg.PrimaryHesPlugin.ConnectionFactory);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddressFeatures == hesCfg.PrimaryHesPlugin.PrimaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddressFeatures == hesCfg.PrimaryHesPlugin.SecondaryAddressFeatures);
                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0030 - #4 - Create Primary Enel TB HES plugin and Secondary Terranova HES plugin")]
        public void FunctionalHesPluginTester_CreatePrimaryEnelTwoBeatTbHesPluginAndSecondaryTerranovaHesPlugin_Ok()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC ENEL",
                            Kind = MdmHesPluginKind.EnelTwoBeat.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            DeviceSecurityKeysAddress = "urlwschiavi",
                            ConnectionFactory = "connfactory",
                            SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap(),
                            PrimaryAddressFeatures = "funzprinc",
                            SecondaryAddressFeatures = "funzsec",
                            ClientCertificateRawContent = new byte[] { 33 },
                            ServiceCertificateRawContent = new byte[] { 44 },
                            ClientCertificatePassword = "pwdclie",
                            ServiceCertificatePassword = "pwdserv",
                            ClientCertificateDnsIdentity = "dnsclie",
                            ServiceCertificateDnsIdentity = "dnsserv",
                            AccessTokenUrl = "tknurl",
                            AccessTokenUserId = "tknuserid",
                        },
                        IsSecondaryHesPluginEnabled = true,
                        SecondaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Terranova",
                            Kind = MdmHesPluginKind.Terranova.Wrap(),
                            PrimaryAddress = "urlprincipale2",
                            DeviceSecurityKeysAddress = "urlwschiavi2",
                            MasterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Delete.Wrap(),
                        },
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddress == hesCfg.PrimaryHesPlugin.SecondaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.DeviceSecurityKeysAddress == hesCfg.PrimaryHesPlugin.DeviceSecurityKeysAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ConnectionFactory == hesCfg.PrimaryHesPlugin.ConnectionFactory);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecurityImplementationKind.Value == hesCfg.PrimaryHesPlugin.SecurityImplementationKind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddressFeatures == hesCfg.PrimaryHesPlugin.PrimaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddressFeatures == hesCfg.PrimaryHesPlugin.SecondaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ClientCertificateRawContent.Length == hesCfg.PrimaryHesPlugin.ClientCertificateRawContent.Length);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ServiceCertificateRawContent.Length == hesCfg.PrimaryHesPlugin.ServiceCertificateRawContent.Length);
                    AssertTrue(!hesCfg.PrimaryHesPlugin.ClientCertificatePassword.IsNullOrEmpty());
                    AssertTrue(!hesCfg.PrimaryHesPlugin.ServiceCertificatePassword.IsNullOrEmpty());
                    AssertTrue(dbSettings.PrimaryHesPlugin.ClientCertificateDnsIdentity == hesCfg.PrimaryHesPlugin.ClientCertificateDnsIdentity);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ServiceCertificateDnsIdentity == hesCfg.PrimaryHesPlugin.ServiceCertificateDnsIdentity);
                    AssertTrue(dbSettings.PrimaryHesPlugin.AccessTokenUrl == hesCfg.PrimaryHesPlugin.AccessTokenUrl);
                    AssertTrue(dbSettings.PrimaryHesPlugin.AccessTokenUserId == hesCfg.PrimaryHesPlugin.AccessTokenUserId);


                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);
                    AssertTrue(dbSettings.SecondaryHesPlugin.Description == hesCfg.SecondaryHesPlugin.Description);
                    AssertTrue(dbSettings.SecondaryHesPlugin.Kind.Value == hesCfg.SecondaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.SecondaryHesPlugin.PrimaryAddress == hesCfg.SecondaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.SecondaryHesPlugin.DeviceSecurityKeysAddress == hesCfg.SecondaryHesPlugin.DeviceSecurityKeysAddress);
                    AssertTrue(dbSettings.SecondaryHesPlugin.MasterfilesTriggerAlignmentMode.Value == hesCfg.SecondaryHesPlugin.MasterfilesTriggerAlignmentMode.Value);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0030 - #5 - Create Primary Atlantica HES plugin and Secondary Terranova HES plugin")]
        public void FunctionalHesPluginTester_CreatePrimaryAtlanticaHesPluginAndSecondaryTerranovaHesPlugin_Ok()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Atlantica",
                            Kind = MdmHesPluginKind.Atlantica.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            ConnectionFactory = "connfactory",
                            PrimaryAddressFeatures = "funzprinc",
                            SecondaryAddressFeatures = "funzsec",
                        },
                        IsSecondaryHesPluginEnabled = true,
                        SecondaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Terranova",
                            Kind = MdmHesPluginKind.Terranova.Wrap(),
                            PrimaryAddress = "urlprincipale2",
                            DeviceSecurityKeysAddress = "urlwschiavi2",
                            MasterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Delete.Wrap(),
                        },
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddress == hesCfg.PrimaryHesPlugin.SecondaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ConnectionFactory == hesCfg.PrimaryHesPlugin.ConnectionFactory);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddressFeatures == hesCfg.PrimaryHesPlugin.PrimaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddressFeatures == hesCfg.PrimaryHesPlugin.SecondaryAddressFeatures);


                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);
                    AssertTrue(dbSettings.SecondaryHesPlugin.Description == hesCfg.SecondaryHesPlugin.Description);
                    AssertTrue(dbSettings.SecondaryHesPlugin.Kind.Value == hesCfg.SecondaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.SecondaryHesPlugin.PrimaryAddress == hesCfg.SecondaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.SecondaryHesPlugin.DeviceSecurityKeysAddress == hesCfg.SecondaryHesPlugin.DeviceSecurityKeysAddress);
                    AssertTrue(dbSettings.SecondaryHesPlugin.MasterfilesTriggerAlignmentMode.Value == hesCfg.SecondaryHesPlugin.MasterfilesTriggerAlignmentMode.Value);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(DisplayName = "0030 - #2 - Create Primary Enel TB HES plugin and Secondary Atlantica HES plugin (Not Allowed)")]
        public void FunctionalHesPluginTester_CreatePrimaryEnelTwoBeatTbHesPluginAndSecondaryAtlanticaHesPlugin_Ko()
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC ENEL",
                            Kind = MdmHesPluginKind.EnelTwoBeat.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            DeviceSecurityKeysAddress = "urlwschiavi",
                            ConnectionFactory = "connfactory",
                            SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken.Wrap(),
                            PrimaryAddressFeatures = "funzprinc",
                            SecondaryAddressFeatures = "funzsec",
                            ClientCertificateRawContent = new byte[] { 33 },
                            ServiceCertificateRawContent = new byte[] { 44 },
                            ClientCertificatePassword = "pwdclie",
                            ServiceCertificatePassword = "pwdserv",
                            ClientCertificateDnsIdentity = "dnsclie",
                            ServiceCertificateDnsIdentity = "dnsserv",
                            AccessTokenUrl = "tknurl",
                            AccessTokenUserId = "tknuserid",
                        },
                        IsSecondaryHesPluginEnabled = true,
                        SecondaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Atlantica",
                            Kind = MdmHesPluginKind.Atlantica.Wrap(),
                            PrimaryAddress = "urlprincipale2",
                            SecondaryAddress = "urlsecondario2",
                            ConnectionFactory = "connfactory2",
                            PrimaryAddressFeatures = "funzprinc2",
                            SecondaryAddressFeatures = "funzsec2",
                        },
                    };

                    Assert.Throws<TrnWrongParameterException>(() => UpdateSettings(svc, hesCfg));                  

                    inTransaction.Cancel = true;
                });
            }
        }



        [Theory(DisplayName = "0030 - #7 - Protocol trigger generation based on configuration")]
        [InlineData(true)]
        [InlineData(false)]
        public void FunctionalHesPluginTester_GenerateProtocolTriggersByConfiguration(bool enableTriggerGeneration)
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG", "M_TRIG");

                    var triggerSettings = new TriggerManagementSettingsV1();
                    if (enableTriggerGeneration)
                        triggerSettings.EnabledTriggers = new List<string>() { MdmEventTriggerAction.TrnHesProtocolCodesUpdate };

                    uow.Framework.CreateOrUpdateCompanySwSetting(company.Id, MdmSwSettingConstants.ParamCodeForTriggerManagementSettings, triggerSettings.SerializeAsJson(uow.Context));

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = "SAC Terranova",
                            Kind = MdmHesPluginKind.Terranova.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            DeviceSecurityKeysAddress = "urlwschiavi",
                            MasterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Process.Wrap(),
                            HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.DPEE.ToLower(), DeviceHesProtocolCode.ELSTER_A1700 }
                        },
                        IsSecondaryHesPluginEnabled = false,
                    };

                    UpdateSettings(svc, hesCfg);

                    CheckProtocolConfigurationTriggers(uow, enableTriggerGeneration ? 1 : 0);

                    hesCfg.PrimaryHesPlugin.HesProtocolCodesEnabled = new List<string>() { DeviceHesProtocolCode.DPEE.ToLower() };

                    CleanUpDbTables(uow, "M_TRIG");

                    UpdateSettings(svc, hesCfg);

                    CheckProtocolConfigurationTriggers(uow, enableTriggerGeneration ? 1 : 0);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0030 - #8 - Create Primary RabbitMQ-based HES plugin")]
        [InlineData(MdmHesPluginKind.Zecca)]
        [InlineData(MdmHesPluginKind.IBM)]
        public void FunctionalHesPluginTester_CreatePrimaryRabbitMQHesPlugin_Ok(MdmHesPluginKind hesPluginKind)
        {
            using (var uow = DependencyResolverV1.GetHesPluginV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var svc = BuildHesPluginService(uow);

                    string idn = SampleORM.SampleIDN;
                    var company = SampleDto.CreateSampleCompany(idn, uow);

                    uow.Context.User.CompanyIdItems.Add(company.Id);
                    uow.Context.User.CompanyIdAvailableItems.Add(company.Id);

                    CleanUpDbTables(uow, "M_PLG");

                    string description = null;
                    if (MdmHesPluginKind.Zecca == hesPluginKind)
                        description = "SAC Zecca";
                    else if (MdmHesPluginKind.IBM == hesPluginKind)
                        description = "SAC IBM";

                    var hesCfg = new HesPluginCompanySettingsV1()
                    {
                        Company = company,
                        IsPrimaryHesPluginEnabled = true,
                        PrimaryHesPlugin = new HesPluginV1()
                        {
                            Description = description,
                            Kind = hesPluginKind.Wrap(),
                            PrimaryAddress = "urlprincipale",
                            SecondaryAddress = "urlsecondario",
                            PrimaryAddressFeatures = "ZZZZ/measures/readings/publishes,|masterfiles/meters/responses,|ABZ9/measures/loadprofiles/publishes,|ZZZZ/measures/loadprofiles/publishes",
                            SecondaryAddressFeatures = "ZZZZ/measures/readings/publishes,|masterfiles/meters/responses,|ABZ9/measures/loadprofiles/publishes,|ZZZZ/measures/loadprofiles/publishes",
                            QueueSystemUsername = "testUser",
                            QueueSystemPassword = "testPassword",
                        },
                        IsSecondaryHesPluginEnabled = false,
                    };

                    UpdateSettings(svc, hesCfg);

                    var dbSettings = LoadSettings(svc, company.Id);

                    AssertTrue(dbSettings.IsPrimaryHesPluginEnabled == hesCfg.IsPrimaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Description == hesCfg.PrimaryHesPlugin.Description);
                    AssertTrue(dbSettings.PrimaryHesPlugin.Kind.Value == hesCfg.PrimaryHesPlugin.Kind.Value);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddress == hesCfg.PrimaryHesPlugin.PrimaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddress == hesCfg.PrimaryHesPlugin.SecondaryAddress);
                    AssertTrue(dbSettings.PrimaryHesPlugin.ConnectionFactory == hesCfg.PrimaryHesPlugin.ConnectionFactory);
                    AssertTrue(dbSettings.PrimaryHesPlugin.PrimaryAddressFeatures == hesCfg.PrimaryHesPlugin.PrimaryAddressFeatures);
                    AssertTrue(dbSettings.PrimaryHesPlugin.SecondaryAddressFeatures == hesCfg.PrimaryHesPlugin.SecondaryAddressFeatures);
                    AssertTrue(dbSettings.IsSecondaryHesPluginEnabled == hesCfg.IsSecondaryHesPluginEnabled);
                    AssertTrue(dbSettings.PrimaryHesPlugin.QueueSystemUsername == hesCfg.PrimaryHesPlugin.QueueSystemUsername);
                    AssertTrue(uow.Encryptor.Decrypt(dbSettings.PrimaryHesPlugin.QueueSystemPassword) == hesCfg.PrimaryHesPlugin.QueueSystemPassword);

                    inTransaction.Cancel = true;
                });
            }
        }

        private void CheckProtocolConfigurationTriggers(HesPluginV1UnitOfWork uow, int expectedTriggers)
        {
            var qb = uow.CreateQueryBuilder();
            qb.AppendSelectQuery<M_TRIG>();
            var triggers = qb.Search<M_TRIG>();
            Assert.Equal(expectedTriggers, triggers.Where(item => item.TSRC == nameof(M_PLG) && item.TACT == MdmEventTriggerAction.TrnHesProtocolCodesUpdate && item.TYPT == MdmEventTriggerType.HesConfiguration).Count());
        }
    }
}
