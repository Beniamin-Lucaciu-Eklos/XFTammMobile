using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Unity;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Tests.App;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Unity.Lifetime;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public partial class DeviceSecurityKeysV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SearchForWfmApiTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MOBLOG");

                    var service = MdmServiceKind.Electric;
                    var url = "http://0.0.0.0/SACService/";

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    SampleDto.CreateSampleSupplyPointMeter(service, uow, SampleORM.SampleIDN, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE);
                    SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.Terranova, SampleORM.SampleIDN, url, url, true, null, null, null, uow);

                    var wfmFilters = new DeviceSecurityKeysV1WfmFilters()
                    {
                        DeviceSerialNumber = new TrnStringFilter(SampleORM.SampleCODMSE)
                    };

                    var deviceSecurityKeysRequest = new TammMobileDeviceSecurityKeysRequestV1()
                    {
                        Source = TammMobileHandHeldRequestSource.StandAlone,
                        HandHeldId = new M_MOBHHTKEY { IDN = SampleORM.SampleIDN, KHHT = SampleORM.SampleKey3Digit }.GetId(),
                        HandHeldInfo = BuildSampleHandHeldInfoV1(),
                        DeviceId = "f3f3f34f34f34",
                    };

                    Assert.Throws<TrnResourceNotFoundException>(() => uow.TammMobile.DeviceSecurityKeys.SearchForWfmApi(service, wfmFilters, deviceSecurityKeysRequest));

                    var repo = new TammMobileLogV1DbRepository() { UnitOfWork = uow };
                    var logsForSearchDeviceKeysEvent = repo.Search(new TammMobileLogV1Filters(), new TrnSearchSettingsV1());
                    Assert.True(logsForSearchDeviceKeysEvent != null &&
                        logsForSearchDeviceKeysEvent.Count == 1 &&
                        logsForSearchDeviceKeysEvent.Exists(x => x.Source.Value == TammMobileHandHeldRequestSource.StandAlone)
                        , "tamm mobile log not found or unexpected");

                    inTransaction.Cancel = true;
                });
            }
        }

        private static InternalSwMassiveOperationInfoV1 ElaborateDeviceSecurityKeysRow(
                                                        MemoryStream item, SwMassiveOperationVirtualServiceUnitOfWork uow,
                                                        SwMassiveOperationV1UnitOfWork uowFile, TrnWebApiFileKind fileKind,
                                                        TrnOperationTarget target, string dataType)
        {
            Dictionary<string, byte[]> stream = new();

            using (item)
            {
                stream.Add("DeviceSecurityKeysImport.xlsx", item.ToArray());
            }

            var outcome = uowFile.UserFileV1Service.UploadForApi(stream);

            var fileInfo = outcome.Data.FirstOrDefault().ConvertTo<UploadedUserFileInfoV1>();

            fileInfo.UserId = uow.Context.User.Id;
            fileInfo.UploadTimestamp = DateTime.Now;
            fileInfo.File = new TrnWebApiFileInfo()
            {
                Kind = fileKind,
                Name = "DeviceSecurityKeysImport"
            };

            string requestOperatorId = uow.Context.User.OperatorId;

            var massiveOperation = uow.Framework.EnqueueSoftwareMassiveOperation(
                                        PluginSettings.TAMMPluginCode, TrnOperationKind.Import, target,
                                        fileInfo, dataType, MdmServiceKind.Electric,
                                        fileInfo.UserId, requestOperatorId);

            var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, 1).FirstOrDefault();
            Assert.True(operationFile != null);

            uowFile.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(operationFile);

            if (operationFile == null)
            {
                throw new TrnResourceNotFoundException(uowFile.Resources, nameof(TrnOperationStatus).ToKvp(TrnOperationStatus.Waiting));
                throw new Exception("Operation file not exist");
            }

            CancellationTokenSource cancellationTokenSource = new();

            uow.ProcessInProgressOperation(operationFile, uowFile,
            (a, b, c) =>
            {
                b.ForEach(item => item.File = DeviceSecurityKeysV1HesTerranovaHelper.DecryptDeviceSecurityFields(item.File, uow.Encryptor));
            },
            (a, b, c) =>
            {
                InternalSwMassiveOperationInfoImportItemV1 rowResult = new();

                if (dataType == MdmOperationDataType.ImportSecuritykeys)
                    rowResult = uow.Telemanagement.ImportDeviceSecurityKeys(a, b, c);

                else if (dataType == MdmOperationDataType.CheckSecuritykeys)
                    rowResult = uow.Telemanagement.CheckDeviceSecurityKeys(a, b, c);

                return rowResult;
            }, 1, 1, cancellationTokenSource.Token);

            return massiveOperation;
        }

        private void ValidateDeviceSecurityKeysTest(SwMassiveOperationVirtualServiceUnitOfWork uow, SwMassiveOperationV1UnitOfWork uowFile,
                                                    InternalSwMassiveOperationInfoV1 massiveOperation, List<KeyValuePair<string, string>> importedFile,
                                                    MdmMassiveOperationImportDataFileStatusKind expectedresult)
        {
            var operationFile = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Processing, 1).FirstOrDefault();
            LGMOHKEY lgmohKey = TrnModelKey.FromId<LGMOHKEY>(operationFile.Id, uow.Context.Encryptor);
            LGMOHPKEY lgmohpKey = new() { DTC = lgmohKey.DTC, IDH = lgmohKey.IDH, KLGN = lgmohKey.KLGN, IDR = 0 };

            try
            {
                var result = LGMOHPDB.Load(lgmohpKey, uow);

                var deserializedRow = result.ROW.DeserializeJson<List<KeyValuePair<string, string>>>(uowFile.Context);
                var decryptedRow = DeviceSecurityKeysV1HesTerranovaHelper.DecryptDeviceSecurityFields(deserializedRow, uowFile.Encryptor);
                AssertObjectsEqual(decryptedRow, importedFile);

                var decryptedRowToObject = decryptedRow.Select(el => new KeyValuePair<string, object>(el.Key, el.Value)).ToList();
                var deserializedRowToObject = deserializedRow.Select(el => new KeyValuePair<string, object>(el.Key, el.Value)).ToList();
                var encryptedRow = DeviceSecurityKeysV1HesTerranovaHelper.EncryptDeviceSecurityFields(decryptedRowToObject, uowFile.Encryptor);
                AssertObjectsEqual(encryptedRow, deserializedRowToObject);

                Assert.True(result.FSL == expectedresult);

                LGMOHPDB.Delete(lgmohKey, uow);
            }
            finally
            {
                FileStorageV1FileSystemRepository cleanDirectory = new() { UnitOfWork = uow };
                cleanDirectory.Delete(massiveOperation.GetUploadedFileInfo(uow.Context).Id);
            }
        }

        public static IEnumerable<object[]> DeviceSecurityKeysDataSet()
        {
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys(), TrnOperationTarget.NewData, TrnWebApiFileKind.Csv, MdmOperationDataType.ImportSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Completed };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_InvalidCredential(), TrnOperationTarget.NewData, TrnWebApiFileKind.Excel, MdmOperationDataType.ImportSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_InvalidIdtlt(), TrnOperationTarget.NewData, TrnWebApiFileKind.Excel, MdmOperationDataType.ImportSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_IvalidFile(), TrnOperationTarget.NewData, TrnWebApiFileKind.Excel, MdmOperationDataType.ImportSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_NoIdtlt(), TrnOperationTarget.NewData, TrnWebApiFileKind.Excel, MdmOperationDataType.ImportSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };

            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys(), TrnOperationTarget.CheckData, TrnWebApiFileKind.Csv, MdmOperationDataType.CheckSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Completed };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_InvalidCredential(), TrnOperationTarget.CheckData, TrnWebApiFileKind.Excel, MdmOperationDataType.CheckSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_InvalidIdtlt(), TrnOperationTarget.CheckData, TrnWebApiFileKind.Excel, MdmOperationDataType.CheckSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_IvalidFile(), TrnOperationTarget.CheckData, TrnWebApiFileKind.Excel, MdmOperationDataType.CheckSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
            yield return new object[] { MassiveImport.BuildMassiveImportDeviceSecurityKeys_NoIdtlt(), TrnOperationTarget.CheckData, TrnWebApiFileKind.Excel, MdmOperationDataType.CheckSecuritykeys, MdmMassiveOperationImportDataFileStatusKind.Error };
        }

        [Theory, MemberData(nameof(DeviceSecurityKeysDataSet))]
        public void DeviceSecurityKeysMassive_ImportAndCheck(List<KeyValuePair<string, string>> importedFile, TrnOperationTarget target, TrnWebApiFileKind fileKind, string dataType, MdmMassiveOperationImportDataFileStatusKind expectedResult)
        {
            using (var uow = new SwMassiveOperationVirtualServiceUnitOfWork(TestContext))
            {
                Type type = null;
                if (target == TrnOperationTarget.NewData)
                {
                    bool repoResult = expectedResult == MdmMassiveOperationImportDataFileStatusKind.Completed;

                    if (repoResult)
                    {
                        type = typeof(TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryMockSuccessSetterFactory, DeviceSecurityKeysRepositoryFactory>);
                    }
                    else
                    {
                        type = typeof(TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryMockFailureSetterFactory, DeviceSecurityKeysRepositoryFactory>);
                    }
                }

                if (target == TrnOperationTarget.CheckData)
                {
                    type = typeof(TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryMockGetterFactory, DeviceSecurityKeysRepositoryFactory>);
                }

                Assert.NotNull(type);

                using (var uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(uow))
                using (var tempRegKey = (IDisposable)Activator.CreateInstance(type, uow.Context.Application.Container))
                {
                    uow.Transactional(inTransaction =>
                    {
                        try
                        {
                            CleanUpDbTables(uow, "LGMOH", "LGMOHP");

                            var stream = new MemoryStream();

                            if (fileKind == TrnWebApiFileKind.Excel)
                            {
                                stream = ToMemoryStream(importedFile);
                            }

                            else if (fileKind == TrnWebApiFileKind.Csv)
                            {
                                var csvFile = MassiveImport.DeviceSecurityKeysRowToCsv(importedFile);

                                stream = ToMemoryStream(csvFile);
                            }

                            var massiveOperation = ElaborateDeviceSecurityKeysRow(stream, uow, uowFile, fileKind, target, dataType);

                            ValidateDeviceSecurityKeysTest(uow, uowFile, massiveOperation, importedFile, expectedResult);
                        }
                        finally
                        {
                            inTransaction.Cancel = true;
                        }
                    });
                }
            }
        }

        [Fact]
        public void DeviceSecurityKeysMassive_DownloadTemplateAndGuide()
        {
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var templateList = FileStorageV1MappingHelper.FileTemplateAndGuideMap();

                    uow.Context.User.LanguageTag = TrnLanguage.IT.ToLanguageTag();

                    var template = uow.UserFileV1Service.DownloadTemplate(MdmConstants.SecurityKeysTemplateCode, TrnWebApiFileKind.Excel);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Template_Excel_IT.xlsx");

                    template = uow.UserFileV1Service.DownloadTemplate(MdmConstants.SecurityKeysTemplateCode, TrnWebApiFileKind.Csv);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Template_Csv_IT.csv");

                    uow.Context.User.LanguageTag = TrnLanguage.EN.ToLanguageTag();

                    template = uow.UserFileV1Service.DownloadTemplate(MdmConstants.SecurityKeysTemplateCode, TrnWebApiFileKind.Excel);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Template_Excel_EN.xlsx");

                    template = uow.UserFileV1Service.DownloadTemplate(MdmConstants.SecurityKeysTemplateCode, TrnWebApiFileKind.Csv);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Template_Csv_EN.csv");

                    uow.Context.User.LanguageTag = TrnLanguage.IT.ToLanguageTag();

                    template = uow.UserFileV1Service.DownloadGuide(MdmConstants.SecurityKeysTemplateCode);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Guide_IT.pdf");

                    uow.Context.User.LanguageTag = TrnLanguage.EN.ToLanguageTag();

                    template = uow.UserFileV1Service.DownloadGuide(MdmConstants.SecurityKeysTemplateCode);
                    Assert.True(templateList.ContainsKey(template.Name));
                    Assert.Contains(templateList[template.Name], "SecurityKeys_Guide_EN.pdf");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "Using real WS for security token and keys")]
        public void DeviceSecurityKeys_RealE2BSearch()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();
                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "DEVAL";
                        string url = "http://hes.url.com";
                        string urlkws = "https://twobeat-qual.devalspa.com/AMMServicesWeb/services/QueryMeterKeyService1.1";
                        string urlSBB = "https://beatsuite-qual.devalspa.com/SBBServicesWeb/services/GetSecurityTokenService";
                        string pin = "VUGcT3ksUIn3+IpjfoGFp3w8Ib8Jb6JOb+aS6iKy6rjtis9PqXog41zuFDING9pD";
                        string deviceSerialNumber = "22E4E5XM100001080";
                        // client certificate used to get the security token
                        string clientCertificatePath = @"..\..\..\SecurityKeysResources\DEVAL\SBBWScert.p12";
                        string clientCertificatePwd = uow.Encryptor.Encrypt("r0b3rT0m1ch3L5");
                        // service certificate used to get the security keys
                        string serviceCertificatePath = @"..\..\..\SecurityKeysResources\DEVAL\TwoBeatWScert.p12";
                        string serviceCertificatePwd = uow.Encryptor.Encrypt("r0b3rT0m1ch3L5");

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        CFGNEG cfgneg = new CFGNEG(SampleORM.SampleIDN, "WO21", "DEVAL");
                        CFGNEGDB.Create(cfgneg, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, null, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = pin;
                        internalHesPlugin.ClientCertificateRawContent = File.ReadAllBytes(clientCertificatePath);
                        internalHesPlugin.ClientCertificatePassword = clientCertificatePwd;
                        internalHesPlugin.ServiceCertificateRawContent = File.ReadAllBytes(serviceCertificatePath);
                        internalHesPlugin.ServiceCertificatePassword = serviceCertificatePwd;
                        repoPlugin.Update(internalHesPlugin);

                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.K2, MdmSecurityKeyKind.K1)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.True(outcome.Result);
                        Assert.Single(outcome.Keys);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }


        [Fact]
        public void DeviceSecurityKeys_E2BSecureWithTokenSearchSuccess()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            using (var tempRegKey = new TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryE2BSuccessMockFactory, DeviceSecurityKeysRepositoryFactory>(context.Application.Container))
            using (var tempRegToken = new TrnTemporaryDIRegistration<IDeviceSecurityTokenRepositoryFactory, DeviceSecurityTokenRepositoryE2BSuccessMockFactory, DeviceSecurityTokenRepositoryFactory>(context.Application.Container))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();

                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "TestCompany";
                        string url = "http://hes.url.com";
                        string urlkws = "https://test.keys.com/QueryMeterKeyService1.1";
                        string urlSBB = "https://test.keys.com/GetSecurityTokenService";
                        string pin = DeviceSecurityTokenE2BRepositoryMock.Pin;
                        string deviceSerialNumber = "0000";

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, null, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = pin;
                        internalHesPlugin.ClientCertificateRawContent = new byte[10];
                        internalHesPlugin.ClientCertificatePassword = "pwd1";
                        internalHesPlugin.ServiceCertificateRawContent = new byte[10];
                        internalHesPlugin.ServiceCertificatePassword = "pwd2";
                        repoPlugin.Update(internalHesPlugin);

                        // Test Installer query
                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.True(outcome.Result);
                        Assert.Single(outcome.Keys);
                        Assert.Equal(DeviceSecurityKeysE2BRepositorySuccessMock.TestKey2, outcome.Keys[0].Value);

                        // Test Installer/Management query
                        keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer, MdmSecurityKeyKind.K1, MdmSecurityKeyKind.K2)
                        };
                        outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.True(outcome.Result);
                        Assert.Equal(3, outcome.Keys.Count);
                        Assert.Equal(DeviceSecurityKeysE2BRepositorySuccessMock.TestKey2, outcome.Keys.First(x=>x.Kind == MdmSecurityKeyKind.Installer).Value);
                        Assert.Equal(DeviceSecurityKeysE2BRepositorySuccessMock.TestKey2, outcome.Keys.First(x => x.Kind == MdmSecurityKeyKind.K2).Value);
                        Assert.Equal(DeviceSecurityKeysE2BRepositorySuccessMock.TestKey1, outcome.Keys.First(x => x.Kind == MdmSecurityKeyKind.K1).Value);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }


        [Fact]
        public void DeviceSecurityKeys_E2BSecureWithTokenSearchWrongPin()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            using (var tempRegKey = new TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryE2BSuccessMockFactory, DeviceSecurityKeysRepositoryFactory>(context.Application.Container))
            using (var tempRegToken = new TrnTemporaryDIRegistration<IDeviceSecurityTokenRepositoryFactory, DeviceSecurityTokenRepositoryE2BSuccessMockFactory, DeviceSecurityTokenRepositoryFactory>(context.Application.Container))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();

                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "TestCompany";
                        string url = "http://hes.url.com";
                        string urlkws = "https://test.keys.com/QueryMeterKeyService1.1";
                        string urlSBB = "https://test.keys.com/GetSecurityTokenService";
                        string pin = DeviceSecurityTokenE2BRepositoryMock.Pin;
                        string deviceSerialNumber = "0000";

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, null, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = "wrong-" + pin;
                        internalHesPlugin.ClientCertificateRawContent = new byte[10];
                        internalHesPlugin.ClientCertificatePassword = "pwd1";
                        internalHesPlugin.ServiceCertificateRawContent = new byte[10];
                        internalHesPlugin.ServiceCertificatePassword = "pwd2";
                        repoPlugin.Update(internalHesPlugin);

                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.False(outcome.Result);
                        Assert.NotNull(outcome.FailureInfo);
                        Assert.Equal(MdmErrorCode.NoDataRetrieved, outcome.FailureInfo.Code);
                        Assert.Equal(DeviceSecurityTokenE2BRepositoryMock.WrongPinMessage, outcome.FailureInfo.Message);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact]
        public void DeviceSecurityKeys_E2BSecureWithTokenSearchTokenError()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            using (var tempRegKey = new TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryE2BSuccessMockFactory, DeviceSecurityKeysRepositoryFactory>(context.Application.Container))
            using (var tempRegToken = new TrnTemporaryDIRegistration<IDeviceSecurityTokenRepositoryFactory, DeviceSecurityTokenRepositoryE2BFailureMockFactory, DeviceSecurityTokenRepositoryFactory>(context.Application.Container))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();

                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "TestCompany";
                        string url = "http://hes.url.com";
                        string urlkws = "https://test.keys.com/QueryMeterKeyService1.1";
                        string urlSBB = "https://test.keys.com/GetSecurityTokenService";
                        string pin = DeviceSecurityTokenE2BRepositoryMock.Pin;
                        string deviceSerialNumber = "0000";

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, null, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = pin;
                        internalHesPlugin.ClientCertificateRawContent = new byte[10];
                        internalHesPlugin.ClientCertificatePassword = "pwd1";
                        internalHesPlugin.ServiceCertificateRawContent = new byte[10];
                        internalHesPlugin.ServiceCertificatePassword = "pwd2";
                        repoPlugin.Update(internalHesPlugin);

                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.False(outcome.Result);
                        Assert.NotNull(outcome.FailureInfo);
                        Assert.NotNull(outcome.RawTokenRequest);
                        Assert.NotNull(outcome.RawTokenResponse);
                        Assert.Null(outcome.RawRequest);
                        Assert.Null(outcome.RawResponse);
                        Assert.Equal(MdmErrorCode.NoDataRetrieved, outcome.FailureInfo.Code);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact]
        public void DeviceSecurityKeys_E2BSecureWithTokenSearchKeysError()
        {
            var context = TestContext;
            var container = context.Application.Container;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            using (var tempRegKey = new TrnTemporaryDIRegistration<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryE2BFailureMockFactory, DeviceSecurityKeysRepositoryFactory>(container))
            using (var tempRegToken = new TrnTemporaryDIRegistration<IDeviceSecurityTokenRepositoryFactory, DeviceSecurityTokenRepositoryE2BSuccessMockFactory, DeviceSecurityTokenRepositoryFactory>(container))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();

                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "TestCompany";
                        string url = "http://hes.url.com";
                        string urlkws = "https://test.keys.com/QueryMeterKeyService1.1";
                        string urlSBB = "https://test.keys.com/GetSecurityTokenService";
                        string pin = DeviceSecurityTokenE2BRepositoryMock.Pin;
                        string deviceSerialNumber = "0000";

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, null, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = pin;
                        internalHesPlugin.ClientCertificateRawContent = new byte[10];
                        internalHesPlugin.ClientCertificatePassword = "pwd1";
                        internalHesPlugin.ServiceCertificateRawContent = new byte[10];
                        internalHesPlugin.ServiceCertificatePassword = "pwd2";
                        repoPlugin.Update(internalHesPlugin);

                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        Assert.False(outcome.Result);
                        Assert.NotNull(outcome.FailureInfo);
                        Assert.NotNull(outcome.RawTokenRequest);
                        Assert.NotNull(outcome.RawTokenResponse);
                        Assert.NotNull(outcome.RawRequest);
                        Assert.NotNull(outcome.RawResponse);
                        Assert.Equal(MdmErrorCode.NoDataRetrieved, outcome.FailureInfo.Code);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact(Skip = "Using key service simulator on localhost")]
        public void DeviceSecurityKeys_E2BNonSecureSearchKeys()
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(context))
            {
                uow.Transactional(inTransaction =>
                {
                    try
                    {
                        var registeredMeterRepository = new RegisteredMeterV1DbRepository();
                        var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository();
                        var repoCompanySettings = new CompanySettingV1DbRepository();
                        var repoPlugin = new HesPluginV1DbRepository();

                        var deviceSecurityKeyFactory = context.Application.Container.Resolve<IDeviceSecurityKeysRepositoryFactory>();
                        var deviceSecurityTokenFactory = context.Application.Container.Resolve<IDeviceSecurityTokenRepositoryFactory>();

                        var keysService = new DeviceSecurityKeysV1Service(registeredMeterRepository, repoEnelTwoBeatSecurity, repoCompanySettings, repoPlugin, deviceSecurityKeyFactory, deviceSecurityTokenFactory)
                        { UnitOfWork = uow };

                        string companyName = "TestCompany";
                        string url = "http://hes.url.com";
                        string urlkws = "http://localhost:9949/QueryMeterKeyPortTypeService.svc"; // SampleORM.SampleUrlWsSecurityKeysInternalFake;
                        string urlSBB = null;
                        string pin = null;
                        string deviceSerialNumber = "21321321";

                        SampleDto.CreateSampleCompany(SampleORM.SampleIDN, companyName, uow);

                        MSE mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, deviceSerialNumber);
                        mse = MSEDB.Create(mse, uow);

                        InternalHesPluginV1 internalHesPlugin = SampleDto.CreateSampleInternalHesPlugin(MdmHesPluginKind.EnelTwoBeat, SampleORM.SampleIDN, url, urlkws, true, DeviceHesProtocolCode.ACTARIS, null, null, uow);

                        internalHesPlugin.SecurityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None;
                        internalHesPlugin.AccessTokenUrl = urlSBB;
                        internalHesPlugin.AccessTokenUserId = pin;
                        internalHesPlugin.ClientCertificateRawContent = null;
                        internalHesPlugin.ClientCertificatePassword = null;
                        internalHesPlugin.ServiceCertificateRawContent = null;
                        internalHesPlugin.ServiceCertificatePassword = null;
                        repoPlugin.Update(internalHesPlugin);

                        var keysFilter = new DeviceSecurityKeysV1Filters
                        {
                            DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber),
                            Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer)
                        };
                        DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = keysService.Search(internalHesPlugin, MdmServiceKind.Electric, keysFilter, new TrnSearchSettingsV1());

                        AssertTrue(outcome.Result);
                        Assert.Null(outcome.FailureInfo);
                        Assert.Null(outcome.RawTokenRequest);
                        Assert.Null(outcome.RawTokenResponse);
                        Assert.NotNull(outcome.RawRequest);
                        Assert.NotNull(outcome.RawResponse);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }
    }
}