using Moq;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using TammTerranova;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged.TammTerranova;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SecurityKeys;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.WebApi.Data;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WfmDevicesSecurityKeysV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void WfmDevicesSecurityKeysV1Controller_Load()
        {
            WfmDevicesSecurityKeysV1Controller_LoadCore();
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetOnConsoleLogMessage))]
        public void WfmDevicesSecurityKeysV1Controller_LoadCore(string serialNumber = null, OnLogMessage logMessage = null)
        {
            var context = CreateDbContext(new TrnLoggerStub() { OnLogMessage = logMessage });

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                var service = MdmServiceKind.Electric;
                var filters = new DeviceSecurityKeysV1WfmFilters()
                {
                    DeviceSerialNumber = new TrnStringFilter(serialNumber.IfNullOrWhiteSpace(() => SampleEnelTwoBeat.SampleMeterSerialNumber)) { Mode = TrnFilterMode.Like },
                    //SupplyPointCode = new WebApi.Query.ITrnStringFilter(SampleEnelTwoBeat.SampleSupplyPointCode),
                    Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(new MdmSecurityKeyKind[] { MdmSecurityKeyKind.Installer }),
                };

                var deviceSecurityKeysRequest = BuildSampleTammMobileDeviceSecurityKeysRequestV1(uow.Context);

                WfmTammMobileSecurityKeysV1Controller controller = new WfmTammMobileSecurityKeysV1Controller(uow).SetupForTest();

                var result = controller.Search(service, filters, deviceSecurityKeysRequest) as TrnWebApiResult<TrnDtoCollection>;
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                uow.Logger.WriteInfo(result.Content.SerializeAsJson(uow.Context));

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact(Skip = "For debug use only")]
        public void WfmDevicesSecurityKeysV1Controller_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var service = MdmServiceKind.Electric;

                    string companyId = uow.Framework.LoadCompanyIdFromOperatorId(uow.Context.User.OperatorId);
                    string idn = TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;
                    string codmse = "TESTUTCODMSE";
                    string idtlt = "TESTUTIDTLT";
                    var mse = SampleORM.BuildSampleMSE(service, uow.Context, idn, codmse, idtlt);
                    mse = SampleORM.CreateSampleMSE(uow, mse);
                    var mplg = SampleORM.BuildSampleM_PLG(Abstractions.V1.HesPlugins.MdmHesPluginKind.Terranova, "http://172.31.50.109/SACService/", "http://172.31.50.109/SACService/", uow.Context, idn, true);
                    mplg = SampleORM.CreateSampleM_PLG(uow, mplg);
                    SampleORM.CreateSampleM_PLGMSE(mplg, uow, idn, mse.KSE);

                    var filters = new DeviceSecurityKeysV1WfmFilters()
                    {
                        RemoteReadingId = new TrnStringFilter(idtlt),
                        //DeviceSerialNumber = new TrnStringFilter(codmse),
                        Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(new MdmSecurityKeyKind[] { MdmSecurityKeyKind.Installer }),
                    };

                    var deviceSecurityKeysRequest = BuildSampleTammMobileDeviceSecurityKeysRequestV1(uow.Context);

                    WfmTammMobileSecurityKeysV1Controller controller = new WfmTammMobileSecurityKeysV1Controller(uow).SetupForTest();

                    var result = controller.Search(service, filters, deviceSecurityKeysRequest) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void WWfmDevicesSecurityKeysV1Controller_SearchWithProxySettingsMocked()
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                inTransaction.Cancel = true;

                CleanUpDbTables(uow, "SINFO", "M_SCFG");

                string companyId = uow.Framework.LoadCompanyIdFromOperatorId(uow.Context.User.OperatorId);
                string idn = TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;

                var sinfo = SINFODB.Create(SampleORM.BuildSampleSINFO(idn), uow);

                var proxySettings = new RetiAmmProxySettingsV1()
                {
                    IsTammMobileGasKeyRequestProxyEnabled = true,
                    IsTammMobileWaterKeyRequestProxyEnabled = true,
                    IsTammMobileGasDataProxyEnabled = true,
                    IsTammMobileWaterDataProxyEnabled = true,
                    Url = "http://localhost:9949/MDMServiceEvents.svc"
                };

                TammDeviceSecurityKey[] securityKeys = new[]
                {
                    new TammDeviceSecurityKey()
                    {
                        AuthorityKey = TUFramework.DataAccessLayer.DataProvider.Encrypt("Authority / Guarantor"),
                        BroadcastKey = TUFramework.DataAccessLayer.DataProvider.Encrypt("Broadcast"),
                        InstallerKey = TUFramework.DataAccessLayer.DataProvider.Encrypt("Installer"),
                        ManagementKey = TUFramework.DataAccessLayer.DataProvider.Encrypt("Management"),    
                        NetworkKey = TUFramework.DataAccessLayer.DataProvider.Encrypt("Network"),
                        UserZeroPassword = TUFramework.DataAccessLayer.DataProvider.Encrypt("UserZeroPassword")
                    }
                };

                TerranovaRetiAMMV1HesResolver.SetRepository(MdmHesPluginKind.Terranova, (RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow) =>
                {
                    var repo = new Mock<TerranovaRetiAMMV1Repository>(proxySettings, uow) { CallBase = true };

                    repo.Setup(t => t.InvokeGetDeviceSecurityKeysAndLogTrace(It.IsAny<TammTerranovaGetDeviceSecurityKeysRequestV1>())).Returns(() => securityKeys);

                    return repo.Object;
                });

                var scfg = new M_SCFG(sinfo.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                _ = M_SCFGDB.Create(scfg, uow);

                // Il RemoteReadingId è obbligatorio
                DeviceSecurityKeysV1WfmFilters filters = new()
                {
                    RemoteReadingId = new TrnStringFilter("SampleRemoteReadingID")
                };
                TammMobileDeviceSecurityKeysRequestV1 request = BuildSampleTammMobileDeviceSecurityKeysRequestV1(uow.Context);

                WfmTammMobileSecurityKeysV1Controller controller = new WfmTammMobileSecurityKeysV1Controller(uow).SetupForTest();
                var result = controller.Search(MdmServiceKind.Gas, filters, request) as TrnWebApiResult<TrnDtoCollection>;
                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                Assert.Equal(TrnDataOutcomeStatus.Success, result.Content.Info.Status);
                Assert.Equal(6, result.Content.Data.Count);
            });
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetDeviceSecurityKeysWfmTestData))]
        public void WWfmDevicesSecurityKeysV1Controller_SearchWithProxySettings(DeviceSecurityKeysV1WfmFilters filters, HttpStatusCode expectedStatusCode)
        {
            using var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext);

            uow.Transactional(inTransaction =>
            {
                inTransaction.Cancel = true;

                CleanUpDbTables(uow, "SINFO", "M_SCFG");

                uow.Context.User.OperatorId = uow.Encryptor.Encrypt("0020,###|OPEKEY");
                string companyId = uow.Framework.LoadCompanyIdFromOperatorId(uow.Context.User.OperatorId);
                string idn = TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN;

                var sinfo = SINFODB.Create(SampleORM.BuildSampleSINFO(idn), uow);

                var proxySettings = new RetiAmmProxySettingsV1()
                {
                    IsTammMobileGasKeyRequestProxyEnabled = true,
                    IsTammMobileWaterKeyRequestProxyEnabled = true,
                    IsTammMobileGasDataProxyEnabled = true,
                    IsTammMobileWaterDataProxyEnabled = true,
                    Url = "https://retiammcoll.terranovasoftware.eu/RetiMDM/MDMServiceEvents.svc"
                    //Url = "http://localhost:9949/MDMServiceEvents.svc"
                };

                var scfg = new M_SCFG(sinfo.IDN, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                _ = M_SCFGDB.Create(scfg, uow);

                TammMobileDeviceSecurityKeysRequestV1 request = BuildSampleTammMobileDeviceSecurityKeysRequestV1(uow.Context, idn: sinfo.IDN);

                WfmTammMobileSecurityKeysV1Controller controller = new WfmTammMobileSecurityKeysV1Controller(uow).SetupForTest();
                var result = controller.Search(MdmServiceKind.Gas, filters, request) as TrnWebApiResult<TrnDtoCollection>;
                _ = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(expectedStatusCode, result.StatusCode);
                if (expectedStatusCode == HttpStatusCode.OK)
                {
                    Assert.Equal(TrnDataOutcomeStatus.Success, result.Content.Info.Status);
                    Assert.Equal(6, result.Content.Data.Count);
                }
                else if (expectedStatusCode == HttpStatusCode.NotFound)
                {
                    AssertTrue(result.Content == null);
                }
            });
        }

        public static IEnumerable<object[]> GetDeviceSecurityKeysWfmTestData()
        {
            yield return new object[]
            {
                new DeviceSecurityKeysV1WfmFilters()
                {
                    RemoteReadingId = new TrnStringFilter("FIO*034421188830")
                },
                HttpStatusCode.OK,
            };

            // Quando manca il remoteId la chiamata al MDM2 non avviene
            yield return new object[]
            {
                new DeviceSecurityKeysV1WfmFilters()
                {
                    DeviceSerialNumber = new TrnStringFilter("12496870")
                },
                HttpStatusCode.NotFound
            };
        }
    }
}
