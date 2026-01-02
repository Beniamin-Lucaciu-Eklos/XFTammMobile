using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.ConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Sim;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CAL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.DOC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNOPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.Auth;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class SampleDto
        {
            public const string SampleUserName = "sistemi";
            public const string SamplePassword = "auth#EIP#99999";
            public const TrnAuthenticationKind SampleAuthenticationKind = TrnAuthenticationKind.Form;
            public const string SampleUserEmail = "auth@terranovasoftware.eu";
            public const TrnLanguage SampleUserLanguage = TrnLanguage.IT;

            public const string SampleFirstName = "Mario";
            public const string SampleLastName = "Rossi";
            public const string SampleBusinessName = "Terranova Software Srl";
            public const string SampleFileName = "sampleRedIcon.jpg";
            public const string SampleFileDescription = "A Sample Red Icon";
            public const MdmSupplyPointStatusKind SampleUserPointStatus = MdmSupplyPointStatusKind.Interruption;
            public const string SampleAddress = "Via Siria, 96;Via Siria;96;";
            public const string SampleFullAddress = "TOSCANA;GROSSETO;GROSSETO;58100;Via Siria;;96;;;";
            public const double SampleXCoordinate = 9.2013406;
            public const double SampleYCoordinate = 45.6555237;
            public const double SampleZCoordinate = 45.6555237;
            public const MdmMapDatumKind SampleMapDatum = MdmMapDatumKind.GaussBoaga;
            public const string SampleRoom = "12;23";
            public const string SampleSuite = "123";
            public const string SampleCity = "GROSSETO";
            public const string SampleState = "TOSCANA";
            public const string SampleProtocol = "Protocol";
            public const string SampleProvince = "GROSSETO";
            public const string SamplePostalCode = "58100";
            public const string SampleBlock = "";
            public const string SampleStreet = "Via Siria";
            public const string SampleStreetNumber = "96";
            public const int SampleRepetitions = 1;
            public const string SampleNTA = "Never Sample Entities";

            public const string CurrentTestingOperatorIDN = "0010";     //To remove

            public static string SampleToken { get; set; } = "SampleToken";

            public static LoggedUserV1 PerformSampleLogin(IMdmUnitOfWork uow)
            {
                UserV1DbRepository repoUser = new UserV1DbRepository() { UnitOfWork = uow };
                AuthV1EIPRepository repoAuth = new AuthV1EIPRepository() { UnitOfWork = uow };
                OperatorV1DbRepository repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                LoginInfoV1 sampleLoginInfo = SampleDto.BuildSampleLoginInfoV1();
                AuthV1Service svcAuth = new AuthV1Service(repoUser, repoAuth, repoOperator) { UnitOfWork = uow };

                var resultLogin = svcAuth.LoginForApi(sampleLoginInfo);

                LoggedUserV1 loginItem = resultLogin.Data.ConvertTo<LoggedUserV1>();

                SampleDto.SampleToken = loginItem.Token;

                return loginItem;
            }

            public static CompanyV1 CreateSampleCompany(string companyInternalId, IMdmUnitOfWork uow)
            {
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };
                CompanyV1 sampleCompany = BuildSampleCompanyV1(companyInternalId, uow.Context);
                TrnDataOutcome<CompanyV1> outcome = svcCompanies.Create(sampleCompany);
                return outcome.Data;
            }

            public static CompanyV1 CreateSampleCompany(string companyInternalId, string description, IMdmUnitOfWork uow)
            {
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                CompanyV1Service svcCompanies = new CompanyV1Service(repoCompanies) { UnitOfWork = uow };
                CompanyV1 sampleCompany = BuildSampleCompanyV1(companyInternalId, uow.Context);
                sampleCompany.Description = description;
                TrnDataOutcome<CompanyV1> outcome = svcCompanies.Create(sampleCompany);
                return outcome.Data;
            }

            public static string CreateSampleCompanyProfile(ICompanyProfileV1UnitOfWork uow)
            {
                CompanyProfileV1DbRepository repoCompanyProfiles = new CompanyProfileV1DbRepository() { UnitOfWork = uow };
                CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                CompanyProfileV1Service svcCompanyProfile = new CompanyProfileV1Service(repoCompanyProfiles, repoCompanies) { UnitOfWork = uow };
                CompanyProfileV1 sampleCompanyProfile = BuildSampleCompanyProfileV1(uow.Context);

                TrnDataOutcome<CompanyProfileV1> createItem = svcCompanyProfile.Create(sampleCompanyProfile);
                return createItem.Data.Id;
            }

            public static void CreateSampleOperatorAndLinkToCurrentAccount(string idn, IMdmUnitOfWork uow)
            {
                OPE ope = SampleORM.CreateSampleOperator(idn, uow);

                LGN currentLGN = LGNDB.Search(null, new TrnStringArrayFilter(uow.Context.User.OperatorCode), null, null, null, null, null, null, null, null, null, 1, uow).First();

                LGNOPE lgnOpeItem = new LGNOPE()
                {
                    IDN = ope.IDN,
                    KOP = ope.KOP,
                    IDH = currentLGN.IDH,
                    KLGN = currentLGN.KLGN
                };

                LGNOPEDB.Create(lgnOpeItem, uow);

                uow.CheckCurrentUserAndAcquireIt(uow.Context.User.OperatorCode, uow.Context.User.Token, ope.GetId(uow.Encryptor));
            }

            public static void CreateSampleAccount(string companyProfileId, IMdmUnitOfWork uow)
            {
                LGN lgn = SampleORM.BuildSampleLGN(uow.Context);
                lgn.IDH = SINFOCKEY.FromId<SINFOCKEY>(companyProfileId, uow.Encryptor).IDH;

                LGNDB.Create(lgn, uow);
            }

            public static void CreateSampleOperatorAndLinkToCompanyProfile(string idn, string companyProfileId, IMdmUnitOfWork uow)
            {
                OPE ope = SampleORM.CreateSampleOperator(idn, uow);

                var keySinfoc = new TrnModelKeyArrayFilter<SINFOCKEY>(new TrnStringFilter(companyProfileId), uow.Encryptor);

                LGN lgn = LGNDB.Search(null, null, null, null, null, null, null, keySinfoc, null, null, null, 1, uow).First();

                LGNOPE lgnOpeItem = new LGNOPE()
                {
                    IDN = ope.IDN,
                    KOP = ope.KOP,
                    IDH = lgn.IDH,
                    KLGN = lgn.KLGN
                };

                LGNOPEDB.Create(lgnOpeItem, uow);
            }

            public static List<CAL> BuildSampleCalendar(string idn, DateTime from, DateTime to)
            {
                List<CAL> items = new List<CAL>();

                for (DateTime day = from; day <= to; day = day.AddDays(1))
                {
                    items.Add(new CAL()
                    {
                        IDN = idn,
                        DTG = day,
                        // add (if needed) other fields
                    });
                }

                return items;
            }

            public static void CreateSampleCalendar(DateTime from, DateTime to, IMdmUnitOfWork uow)
            {
                List<CAL> days = BuildSampleCalendar(SampleORM.SampleIDN, from, to);
                days.ForEach(d =>
                {
                    CALDB.Create(d, uow);
                });
            }

            public static string CreateSampleUser(IMdmUnitOfWork uow)
            {
                UserExtendedV1 sampleUserExtended = BuildSampleUserExtendedV1(uow.Context);

                UserV1DbRepository repoUser = new UserV1DbRepository() { UnitOfWork = uow };

                Mock<IAuthV1Repository> mockEip = new Mock<IAuthV1Repository>();
                string eipToken = null; //SampleDto.SampleToken;
                string eipUsercode = SampleORM.SampleKAUTH;
                string eipUsername = string.Empty;
                mockEip.Setup(load => load.FindUserCode(eipToken, sampleUserExtended.Email)).Returns(eipUsercode);
                mockEip.Setup(load => load.IsFormAuthenticationActiveForUser(eipToken, eipUsercode, ref eipUsername)).Returns(false);

                var repoOperator = new OperatorV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };

                UserV1Service svcUsers = new UserV1Service(repoUser, mockEip.Object, repoCompanies, repoOperator) { UnitOfWork = uow };

                TrnDataOutcome<UserExtendedV1> createItem = svcUsers.Create(sampleUserExtended);

                return createItem.Data.Id;
            }

            public static void CreateSampleReading(string kse, MdmServiceKind ks, MdmReadingType readingType, IMdmUnitOfWork uow)
            {
                CreateSampleReading(kse, ks, readingType, DateTime.Now.AddDays(-1), uow);
            }

            public static void CreateSampleReadingForRetiEnergia2GEnabling(string kse, MdmReadingType readingType, IMdmUnitOfWork uow)
            {
                var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                ReadingV1Service svcReadings = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReading) { UnitOfWork = uow };

                DateTime timestamp = DateTime.Now.AddDays(-1);
                MdmReadingValidity validity = MdmReadingValidity.Ok;
                MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous;

                ReadingV1 sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.Tot_EnActive_Wit, readingType, timestamp, validity, origin, 3.6, 2.1, 1.8, 1.4, 1.0, 0.5, uow.Context);
                svcReadings.Create(sampleReading);
                sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.Tot_EnActive_Exc, readingType, timestamp, validity, origin, 13.6, 12.1, 11.8, 11.4, 11.0, 10.5, uow.Context);
                svcReadings.Create(sampleReading);
                sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.Tot_IndReactiveEn_Wit, readingType, timestamp, validity, origin, 23.6, 22.1, 21.8, 21.4, 21.0, 20.5, uow.Context);
                svcReadings.Create(sampleReading);
                sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.Tot_IndReactiveEn_Exc, readingType, timestamp, validity, origin, 33.6, 32.1, 31.8, 31.4, 31.0, 30.5, uow.Context);
                svcReadings.Create(sampleReading);
                sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.PeakPower_Active_Wit, readingType, timestamp, validity, origin, 43.6, 42.1, 41.8, 41.4, 41.0, 40.5, uow.Context);
                svcReadings.Create(sampleReading);
                sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.PeakPower_Active_Exc, readingType, timestamp, validity, origin, 53.6, 52.1, 51.8, 51.4, 51.0, 50.5, uow.Context);
                svcReadings.Create(sampleReading);
            }

            public static void CreateSampleReadingForRetiEnergiaCommissioning(string kse, MdmReadingType readingType, DateTime readingTimestamp, IMdmUnitOfWork uow)
            {
                var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                ReadingV1Service svcReadings = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };

                MdmReadingValidity validity = MdmReadingValidity.Ok;
                MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous;
                MdmExternalDataSource source = MdmExternalDataSource.Hes;

                ReadingV1 sampleReading = BuildSampleReadingV1(kse, MdmReadingMeasureType.Tot_EnActive_Wit, readingType, readingTimestamp, validity, origin, 3.6, 2.1, 1.8, 1.4, 1.0, 0.5, uow.Context);
                sampleReading.Source = source.Wrap();
                svcReadings.Create(sampleReading);
            }

            public static InternalReadingRawDataV1 CreateBufferedSampleReading(string codmse, string remoteReadingId, MdmServiceKind ks, MdmReadingType readingType, DateTime timestamp, IMdmUnitOfWork uow, MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous, MdmReadingValidity validity = MdmReadingValidity.Ok)
            {

                var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                ReadingV1Service svcReadings = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };


                var buffReading = BuildBufferedSampleReadingV1(codmse, remoteReadingId, ks, readingType, timestamp, validity, uow.Context, origin);

                var createdItem = repoBufReading.Create(buffReading);
                return createdItem;
            }

            public static ReadingV1 CreateSampleReading(string kse, MdmServiceKind ks, MdmReadingType readingType, DateTime timestamp, IMdmUnitOfWork uow, MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous, MdmReadingValidity validity = MdmReadingValidity.Ok)
            {
                var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                ReadingV1Service svcReadings = new ReadingV1Service(repoReading, repoBufReading, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };

                ReadingV1 sampleReading = BuildSampleReadingV1(kse, ks, readingType, timestamp, validity, uow.Context, origin);

                var createdItem = svcReadings.Create(sampleReading);
                return createdItem.Data;
            }

            public static SupplyPointMeterV1 CreateSampleSupplyPointMeter(MdmServiceKind serviceKind, IMdmUnitOfWork uow, string idn = SampleORM.SampleIDN, string codmse = SampleORM.SampleCODMSE, string codute = SampleORM.SampleCODUTE)
            {
                UTE sampleUTE = UTEDB.Create(SampleORM.BuildSampleUTE(serviceKind, uow.Context, idn, codute), uow);
                MSE sampleMSE = MSEDB.Create(SampleORM.BuildSampleMSE(serviceKind, uow.Context, idn, codmse), uow);

                MMU sampleMMU = SampleORM.CreateSampleMMU(sampleUTE, sampleMSE, uow);

                return new SupplyPointMeterV1()
                {
                    Id = sampleMMU.GetId(uow.Encryptor),
                    SupplyPoint = new SupplyPointMainInfoV1() { Id = sampleUTE.GetId(uow.Encryptor), Code = sampleUTE.CODUTE },
                    Meter = new MeterV1() { Id = sampleMSE.GetId(uow.Encryptor), SerialNumber = sampleMSE.CODMSE, Service = sampleMSE.KS.Wrap() }
                };
            }

            public static SupplyPointMeterV1 CreateSampleSupplyPointMeter(MdmServiceKind serviceKind, ISupplyPointMeterV1UnitOfWork uow)
            {
                UTE sampleUTE = UTEDB.Create(SampleORM.BuildSampleUTE(serviceKind, uow.Context), uow);
                MSE sampleMSE = MSEDB.Create(SampleORM.BuildSampleMSE(serviceKind, uow.Context), uow);

                MMU sampleMMU = SampleORM.CreateSampleMMU(sampleUTE, sampleMSE, uow);

                return new SupplyPointMeterV1()
                {
                    Id = sampleMMU.GetId(uow.Encryptor),
                    SupplyPoint = new SupplyPointMainInfoV1() { Id = sampleUTE.GetId(uow.Encryptor), Code = sampleUTE.CODUTE },
                    Meter = new MeterV1() { Id = sampleMSE.GetId(uow.Encryptor), SerialNumber = sampleMSE.CODMSE, Service = sampleMSE.KS.Wrap() }
                };
            }

            public static InternalHesPluginV1 CreateSampleInternalHesPlugin(MdmHesPluginKind kind, string idn, string url, string urlkws, bool isPrimary, string hesProtocolCodes, string connectionFactory, string primaryAddressFeatures, IMdmUnitOfWork uow)
            {
                M_PLG samplePLG = M_PLGDB.Create(SampleORM.BuildSampleM_PLG(kind, url, urlkws, uow.Context, idn, isPrimary, hesProtocolCodes, connectionFactory, MdmHesMasterfilesTriggerAlignmentMode.Process, null, null, primaryAddressFeatures), uow);

                var customParameters = samplePLG.CUSPARS.TryDeserializeJson<InternalHesPluginV1CustomParameters>(uow.Context);

                return new InternalHesPluginV1()
                {
                    Id = samplePLG.GetId(uow.Context.Encryptor),
                    CompanyId = new SINFOKEY { IDN = samplePLG.IDN }.GetId(uow.Context.Encryptor),
                    CompanyInternalId = samplePLG.IDN,
                    Description = samplePLG.DPL,
                    IsPrimary = samplePLG.FPY,
                    Kind = samplePLG.TYP,
                    PrimaryAddress = samplePLG.URL,
                    SecondaryAddress = samplePLG.URL2,
                    DeviceSecurityKeysAddress = samplePLG.URLKWS,
                    ConnectionFactory = customParameters?.ConnectionFactory,
                    SecurityImplementationKind = customParameters?.SecurityImplementationKind,
                    PrimaryAddressFeatures = samplePLG.EFEAT,
                    SecondaryAddressFeatures = samplePLG.EFEAT2,
                    ClientCertificateRawContent = samplePLG.CERCLI,
                    ClientCertificatePassword = samplePLG.PWDCLI,
                    ServiceCertificateRawContent = samplePLG.CERSER,
                    ServiceCertificatePassword = samplePLG.PWDSER,
                    HesProtocolCodesEnabled = samplePLG.EPRT.IsNullOrEmpty() ? null : samplePLG.EPRT.SafeSplit(TrnSeparators.ValuesSeparator),
                    ClientCertificateDnsIdentity = customParameters?.ClientCertificateDnsIdentity,
                    ServiceCertificateDnsIdentity = customParameters?.ServiceCertificateDnsIdentity,
                    WSUrl = customParameters?.WSUrl,
                    WSServerFeatures = customParameters?.WSServerFeatures,
                };
            }

            public static MdmSettingV1 CreateSampleMdmSettingV1(string hostId, string param, string configuration, IMdmUnitOfWork uow)
            {
                var item = new MdmSettingV1()
                {
                    HostId = hostId,
                    Param = param,
                    Configuration = configuration,
                };

                var repo = new MdmSettingV1DbRepository() { UnitOfWork = uow };
                MdmSettingV1Service svcSettings = new MdmSettingV1Service(repo) { UnitOfWork = uow };
                var createdItem = svcSettings.Create(item);
                return createdItem;
            }

            public static void CreateSampleTracesAllEnabledSettings(IMdmUnitOfWork uow, string hostId = MdmConstants.AllHostsId)
            {
                var settings = new MdmTracesSettings();
                var internalCommunicationsSettings = settings.InternalCommunications;

                internalCommunicationsSettings.ExternalSystemSettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceExternalSystem>());
                internalCommunicationsSettings.TechnologySettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceTechnology>());
                internalCommunicationsSettings.DirectionSettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceDirection>());
                internalCommunicationsSettings.CommunicationStatusSettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceCommunicationStatus>());
                internalCommunicationsSettings.ContentTypeSettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceContentType>());
                internalCommunicationsSettings.CommunicationTypeForQueueTechnologySettings.AddRange(EnumHelper.GetConstants<MdmCommunicationsTraceCommunicationTypeForQueueTechnology>());

                uow.Framework.SaveTracesSettings(settings, hostId);
            }

            public static void CreateSampleTracesSettings(IMdmUnitOfWork uow, MdmCommunicationsTraceExternalSystem? externalSystem = null, MdmCommunicationsTraceTechnology? technology = null, MdmCommunicationsTraceDirection? direction = null, MdmCommunicationsTraceCommunicationStatus? communicationStatus = null, MdmCommunicationsTraceContentType? contentType = null, MdmCommunicationsTraceCommunicationTypeForQueueTechnology? communicationType = null, string hostId = MdmConstants.AllHostsId)
            {
                var settings = new MdmTracesSettings();
                var internalCommunicationsSettings = settings.InternalCommunications;

                if (externalSystem.HasValue)
                {
                    internalCommunicationsSettings.ExternalSystemSettings.Add(externalSystem.Value);
                }

                if (technology.HasValue)
                {
                    internalCommunicationsSettings.TechnologySettings.Add(technology.Value);
                }

                if (direction.HasValue)
                {
                    internalCommunicationsSettings.DirectionSettings.Add(direction.Value);
                }

                if (communicationStatus.HasValue)
                {
                    internalCommunicationsSettings.CommunicationStatusSettings.Add(communicationStatus.Value);
                }

                if (contentType.HasValue)
                {
                    internalCommunicationsSettings.ContentTypeSettings.Add(contentType.Value);
                }

                if (communicationType.HasValue)
                {
                    internalCommunicationsSettings.CommunicationTypeForQueueTechnologySettings.Add(communicationType.Value);
                }

                uow.Framework.SaveTracesSettings(settings, hostId);
            }

            public static void CreateSampleMdmCoreOperationsVirtualServiceConfiguration(IMdmUnitOfWork uow, MdmCoreOperationsVirtualServiceConfiguration coreConfiguration, string hostId = MdmConstants.AllHostsId)
            {
                var configuration = coreConfiguration.SerializeAsJson(uow.Context);
                CreateSampleMdmSettingV1(hostId, MdmCoreOperationsVirtualServiceConfiguration.ServiceName, configuration, uow);
            }

            public static SupplyPointV1 BuildSampleSupplyPointV1(MdmServiceKind serviceKind, IMdmContext context)
            {
                SupplyPointMainInfoV1 supplyPoint = BuildSampleSupplyPointMainInfoV1(context);

                return new SupplyPointV1()
                {
                    Id = supplyPoint.Id,
                    Code = supplyPoint.Code,
                    IsMaster = false,
                    Service = serviceKind.Wrap(),
                    Accessibility = MdmAccessibilityKind.Accessible.Wrap(),
                    Company = BuildSampleCompanyMainInfoV1(context),
                    Position = BuildSamplePositionV1(context),
                    Plant = new PlantV1() { Id = SampleGuid1.ToString(), Description = "description", Company = BuildSampleCompanyMainInfoV1(context), ActivationDate = DateTime.Today, ClosureDate = DateTime.Today.AddYears(1) },
                };
            }

            public static CompanyV1 BuildSampleCompanyV1(string companyInternalId, IMdmContext context)
            {
                string idn = companyInternalId.IfNullOrWhiteSpace(() => SampleORM.SampleIDN);

                SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };

                return new CompanyV1()
                {
                    Id = keySinfo.GetId(context.Encryptor),
                    InternalId = idn,
                    ExternalId = idn,
                    Description = "Sample Company description",
                    Code = SampleORM.SampleKey6Numbers
                };
            }

            public static CommandInfoV1 BuildSampleCommandInfoV1(string Id, IMdmContext context)
            {
                string idn = Id.IfNullOrWhiteSpace(() => SampleORM.SampleIDN);

                SINFOKEY keySinfo = new SINFOKEY() { IDN = idn };

                return new CommandInfoV1()
                {
                    Id = keySinfo.GetId(context.Encryptor),
                    Status = MdmCommandStatus.New.Wrap(),
                    Description = "Sample Command description"
                };
            }

            public static InternalReadingRawDataV1 BuildBufferedSampleReadingV1(string codmse, string remoteReadingID, MdmServiceKind service, MdmReadingType readingType, DateTime timestamp, MdmReadingValidity validity, IMdmContext context, MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous)
            {
                MdmReadingMeasureType physicalQuantity;
                switch (service)
                {
                    case MdmServiceKind.Electric:
                        physicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit;
                        break;

                    case MdmServiceKind.Gas:
                    default:
                        physicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected;
                        break;
                }


                var buffReading = new InternalReadingRawDataV1()
                {
                    DeviceSerialNumber = codmse,
                    RemoteReadingId = remoteReadingID,
                    Origin = origin,
                    PhysicalQuantity = physicalQuantity,
                    ReadingType = readingType,
                    Source = MdmExternalDataSource.Hes,
                    Timestamp = timestamp,
                    ValidationStatus = validity.Wrap(context),
                    Value = 10,
                    ValueRate1 = 2,
                    ValueRate2 = 2,
                    ValueRate3 = 2,
                    ValueRate4 = 2,
                    ValueRate5 = 1,
                    ValueRate6 = 1,

                };
                return buffReading;

            }

            public static ReadingV1 BuildSampleReadingV1(string kse, MdmServiceKind service, MdmReadingType readingType, DateTime timestamp, MdmReadingValidity validity, IMdmContext context, MdmReadingOrigin origin = MdmReadingOrigin.Spontaneous)
            {
                MdmReadingMeasureType physicalQuantity;
                switch (service)
                {
                    case MdmServiceKind.Electric:
                        physicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit;
                        break;

                    case MdmServiceKind.Gas:
                    default:
                        physicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected;
                        break;
                }

                ReadingV1 reading = BuildSampleReadingV1(kse, physicalQuantity, readingType, timestamp, validity, origin, 1.0, 1.2, 3.5, 45.3, 12.3, 23.6, context);
                return reading;
            }

            public static ReadingV1 BuildSampleReadingV1(string kse, MdmReadingMeasureType physicalQuantity, MdmReadingType readingType, DateTime timestamp, MdmReadingValidity validity, MdmReadingOrigin origin, double? v1, double? v2, double? v3, double? v4, double? v5, double? v6, IMdmContext context)
            {
                M_IREAKEY keyRea = new M_IREAKEY() { IDN = SampleORM.SampleIDN, KSE = kse, DTCL = timestamp, TYPL = physicalQuantity, TLE = readingType };

                ReadingV1 reading = MapReading(keyRea, readingType, timestamp, validity, context, origin, physicalQuantity, v1, v2, v3, v4, v5, v6);
                return reading;
            }

            private static ReadingV1 MapReading(M_IREAKEY keyRea, MdmReadingType readingType, DateTime timestamp, MdmReadingValidity validity, IMdmContext context, MdmReadingOrigin origin, MdmReadingMeasureType physicalQuantity, double? v1, double? v2, double? v3, double? v4, double? v5, double? v6)
            {
                return new ReadingV1()
                {
                    Id = keyRea.GetId(context.Encryptor),
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    SupplyPointCustomer = SampleORM.SampleValue5Digit,
                    Source = MdmExternalDataSource.Hes.Wrap(context),
                    PhysicalQuantity = physicalQuantity.Wrap(context),
                    Timestamp = timestamp,
                    ReadingType = readingType.Wrap(context),
                    ValueRate1 = v1,
                    ValueRate2 = v2,
                    ValueRate3 = v3,
                    ValueRate4 = v4,
                    ValueRate5 = v5,
                    ValueRate6 = v6,
                    ValidationStatus = validity.Wrap(context),
                    Company = BuildSampleCompanyMainInfoV1(context),
                    Origin = origin.Wrap(context),
                };
            }

            public static PrepaymentThresholdV1 BuildSamplePrepaymentThresholdV1(string kut, IMdmContext context)
            {
                return new PrepaymentThresholdV1()
                {
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(kut, context),
                    PrepaymentAlarmThreshold = 10.5,
                    PrepaymentThreshold = 8.5,
                    PrepaymentAlarmThresholdExpirationDate = DateTime.Now,
                    PrepaymentThresholdExpirationDate = DateTime.Now.AddMinutes(10)
                };
            }

            public static PrepaidSupplyPointV1 BuildSamplePrepaidSupplyPointV1(string kut, IMdmContext context)
            {
                return new PrepaidSupplyPointV1()
                {
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(kut, context),
                    Reachability = MdmReachabilityKind.Reachable.Wrap(context),
                    ServiceKind = MdmServiceKind.Gas.Wrap(context),
                    TariffKind = MdmBillingSystemKind.PrePaid.Wrap(context),
                    Device = BuildSampleDeviceMainInfoV1(SampleORM.SampleKSE, context)
                };
            }

            public static PrepaidBalanceV1 CreateSampleBalanceWithDevice(IMdmContext context)
            {
                return new PrepaidBalanceV1()
                {
                    //SupplyPoint = BuildSampleSupplyPointMainInfoV1(SampleORM.SampleKUT, context),
                    //Reachability = MdmReachabilityKind.Reachable.Wrap(context),
                    //ServiceKind = MdmServiceKind.Gas.Wrap(context),
                    //TariffKind = MdmBillingSystemKind.PrePaid.Wrap(context),
                    //Device = BuildSampleDeviceMainInfoV1(context)
                };
            }

            public static CompanyProfileReducedV1 BuildSampleCompanyProfileReducedV1(IMdmContext context)
            {
                CompanyProfileReducedV1 sample = new CompanyProfileReducedV1();

                SINFOCKEY keySinfoc = new SINFOCKEY() { IDH = SampleORM.SampleIDH };

                sample.Id = keySinfoc.GetId(context.Encryptor);
                sample.Kind = MdmCompanyProfileKind.Holding.Wrap(context);
                sample.Description = "Sample Company Profile description";
                sample.LinkedCompaniesSize = 1;

                return sample;
            }

            public static CompanyProfileV1 BuildSampleCompanyProfileV1(IMdmContext context)
            {
                CompanyProfileV1 sample = new CompanyProfileV1();

                SINFOCKEY keySinfoc = new SINFOCKEY() { IDH = SampleORM.SampleIDH };
                sample.Id = keySinfoc.GetId(context.Encryptor);

                sample.Kind = MdmCompanyProfileKind.Holding.Wrap(context);
                sample.Description = "Sample Company Profile description";

                sample.LinkedCompanies = new List<CompanyV1>() { BuildSampleCompanyV1(null, context) };
                sample.LinkedCompaniesSize = sample.LinkedCompanies.Count();

                return sample;
            }

            public static string CreateSampleDOC(IMdmUnitOfWork uow)
            {
                DOC sampleDOC = DOCDB.Create(SampleORM.BuildSampleDOC(uow.Context), uow);
                return sampleDOC.KDO;
            }

            public static InternalSwMassiveOperationInfoV1 BuildSampleInternalSwMassiveOperation(IMdmContext context)
            {
                string userId = context.User.Id;
                string operatorId = context.User.OperatorId;
                DateTime dtCreation = DateTime.Now;
                string companyId = SampleDto.BuildSampleCompanyMainInfoV1(context).Id;

                var operation = new InternalSwMassiveOperationInfoV1
                {
                    Id = SwMassiveOperationV1MappingHelper.GetId(userId, dtCreation, context),
                    PluginCode = PluginSettings.TAMMPluginCode,
                    CompanyId = companyId,
                    UserId = userId,
                    OperatorId = operatorId,
                    Kind = TrnOperationKind.Export.Wrap(context),
                    DataType = MdmOperationDataType.Companies,
                    Target = TrnOperationTarget.ReportForDownload.Wrap(context),
                    Status = TrnOperationStatus.Waiting.Wrap(context),
                    ProgressPercentage = null,
                    File = new TrnWebApiFileInfo() { Name = null, Kind = TrnWebApiFileKind.Excel },
                    //Filters = contentInfo.GetFilters().SerializeAsJson(),
                    //Settings = contentInfo.Settings.SerializeAsJson(),
                    ErrorCode = null,
                    ErrorMessage = null,
                    CreationDate = dtCreation,
                    Elapsed = new TimeSpan(0, 0, 0)
                };

                return operation;
            }

            public static SwModuleActivationInfoV1 BuildSwModuleActivationInfoV1(IMdmContext context)
            {
                XMDLEXKEY xmdlexKey = new XMDLEXKEY() { APPN = TrnApplicationKind.Web, IDN = SampleORM.SampleIDN, LNG = TrnLanguage.IT, CMDL = "001", DMDL = SampleORM.SampleValue5Digit, NMDL = "R-MD1" };
                return new SwModuleActivationInfoV1()
                {
                    Id = xmdlexKey.GetId(context.Encryptor),
                    Company = new CompanyV1(),
                    SwModule = new SwModuleV1(),
                    IsActive = true
                };
            }

            public static LoginInfoV1 BuildSampleLoginInfoV1()
            {
                return new LoginInfoV1()
                {
                    Application = "@AMM",
                    UserName = SampleDto.SampleUserEmail,
                    Password = SampleDto.SamplePassword,
                    AuthenticationKind = SampleDto.SampleAuthenticationKind
                };
            }

            public static List<UserAccessLogV1> BuildSampleUserAccessLogsV1()
            {
                var res = new List<UserAccessLogV1>();
                res.Add(new UserAccessLogV1()
                {
                    Id = "SampleInternalId",
                    LoginDate = DateTime.MinValue,
                    LoginResult = TrnLoginResult.PasswordExpired
                });
                res.Add(new UserAccessLogV1()
                {
                    Id = "SampleInternalId",
                    LoginDate = DateTime.MaxValue,
                    LoginResult = TrnLoginResult.Failed
                });
                res.Add(new UserAccessLogV1()
                {
                    Id = "SampleInternalId2",
                    LoginDate = DateTime.Now,
                    LoginResult = TrnLoginResult.Success
                });
                return res;
            }

            public static LoginResultV1 BuildSampleLoginResultV1()
            {
                return new LoginResultV1()
                {
                    IsValid = true,
                    Code = 0,
                    Description = "Operazione conclusa correttamente",
                    Token = SampleDto.SampleToken
                };
            }

            public static TokenInfoResultV1 BuildSampleTokenInfoResultV1()
            {
                return new TokenInfoResultV1()
                {
                    IsValid = true,
                    Code = 0,
                    Description = "Operazione conclusa correttamente",
                    OperatorCode = SampleORM.SampleKAUTH
                };
            }

            public static LoggedUserV1 BuildSampleLoggedUserV1(IMdmContext context)
            {
                return new LoggedUserV1()
                {
                    UserName = SampleDto.SampleUserName,
                    Token = SampleDto.SampleToken,
                    CompanyProfile = BuildSampleCompanyProfileReducedV1(context)
                };
            }

            public static OperatorV1 BuildSampleOperatorV1(IMdmContext context)
            {
                var swProfile = BuildSampleSwProfileV1(context);
                return BuildSampleOperatorV1(swProfile, context);
            }

            public static OperatorV1 BuildSampleOperatorV1(SwProfileReducedV1 swProfile, IMdmContext context)
            {
                OPEKEY keyOpe = new OPEKEY() { IDN = SampleORM.SampleIDN, KOP = SampleORM.SampleKOP };

                return new OperatorV1()
                {
                    Id = keyOpe.GetId(context.Encryptor),
                    Description = "Mario Rossi",
                    PhoneNumber = "+390564001122",
                    Address = "Via Siria, 96",
                    ZipCode = "58100",
                    City = "Grosseto",
                    Province = "GR",
                    Nationality = "Italian",
                    SmartMeteringEnabledServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Gas.Wrap(context), MdmServiceKind.Electric.Wrap(context)
                },
                    SmartGridEnabledServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Cathodic.Wrap(context)
                },
                    Company = BuildSampleCompanyMainInfoV1(context),
                    SwProfile = swProfile
                };
            }

            public static CompanyMainInfoV1 BuildSampleCompanyMainInfoV1(IMdmContext context)
            {
                SINFOKEY sinfoKey = new SINFOKEY() { IDN = SampleORM.SampleIDN };
                return new CompanyMainInfoV1()
                {
                    Id = sinfoKey.GetId(context.Encryptor),
                    Description = "Sample Company"
                };
            }

            public static SupplyPointMainInfoV1 BuildSampleSupplyPointMainInfoV1(string SampleKUT, IMdmContext context)
            {
                UTEKEY utekey = new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = (SampleORM.SampleKUT.IfNullOrWhiteSpace(() => SampleORM.SampleKUT)) };
                return new SupplyPointMainInfoV1()
                {
                    Id = utekey.GetId(context.Encryptor)
                };
            }

            public static DeviceMainInfoV1 BuildSampleDeviceMainInfoV1(string kse, IMdmContext context)
            {
                MSEKEY msekey = new MSEKEY() { IDN = SampleORM.SampleIDN, KSE = kse };
                return new DeviceMainInfoV1()
                {
                    Id = msekey.GetId(context.Encryptor),
                    SerialNumber = SampleORM.SampleValue5Digit
                };
            }

            public static DeviceMainInfoV1 BuildSampleDeviceMainInfoV1(MSE mse, IMdmContext context)
            {
                return new DeviceMainInfoV1()
                {
                    Id = mse.GetId(context.Encryptor),
                    SerialNumber = mse.CODMSE
                };
            }

            public static SwProfileV1 BuildSampleSwProfileV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();

                return new SwProfileV1()
                {
                    Id = opc.GetId(context.Encryptor),
                    Description = "Sample Sw Profile",
                    Application = opc.APPN.Wrap(context),
                    Kind = opc.TYPP.Wrap(context),
                    Company = BuildSampleCompanyMainInfoV1(context),
                    SwFeatures = BuildSampleSwFeatures(context),
                    SwMenuItems = BuildSampleSwMenuItems(context),
                };
            }

            public static WarehouseConnectedEquipmentV1 BuildSampleWarehouseConnectedEquipmentV1(IMdmContext context)
            {
                ConnectedEquipmentV1 connectedEquipment = BuildSampleConnectedEquipmentV1(context);
                return new WarehouseConnectedEquipmentV1()
                {
                    Company = BuildSampleCompanyMainInfoV1(context),
                    Status = MdmDeviceStatusKind.Available.Wrap(),
                    Id = connectedEquipment.Id,
                    SerialNumber = connectedEquipment.SerialNumber,
                    Description = connectedEquipment.Description,
                    Brand = connectedEquipment.Brand,
                    Model = connectedEquipment.Model,
                    Kind = connectedEquipment.Kind,
                    ConnectedEquipmentKind = connectedEquipment.ConnectedEquipmentKind,
                    Detail1 = connectedEquipment.Detail1,
                    Detail2 = connectedEquipment.Detail2,
                    Detail3 = connectedEquipment.Detail3,
                    Service = connectedEquipment.Service,
                    SizeClass = connectedEquipment.SizeClass,
                    CommunicationParameters = connectedEquipment.CommunicationParameters
                };
            }

            public static WarehouseMeterV1 BuildSampleWarehouseMeterV1(MdmServiceKind serviceKind, IMdmUnitOfWork uow)
            {
                MSE sampleMSE = MSEDB.Create(SampleORM.BuildSampleMSE(serviceKind, uow.Context), uow);
                MeterV1 meter = new MeterV1() { Id = sampleMSE.GetId(uow.Encryptor), SerialNumber = sampleMSE.CODMSE, Service = sampleMSE.KS.Wrap() };
                return new WarehouseMeterV1()
                {
                    Id = meter.Id,
                    SerialNumber = meter.SerialNumber,
                    Service = meter.Service,
                    Description = "description",
                    SizeClass = MdmExternalSizeClassKind.G10.Wrap(),
                    Kind = MdmMeterKind.Meter.Wrap(),
                    Status = MdmDeviceStatusKind.Available.Wrap(),
                    Company = BuildSampleCompanyMainInfoV1(uow.Context),
                    Sim = new SimReducedV1() { VoiceNumber = "", DataNumber = "", Brand = "" },
                    Plugin = new HesPluginMainInfoV1() { Id = "", Description = "", }
                };
            }

            public static SupplyPointContractV1 BuildSampleSupplyPointContractV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();

                return new SupplyPointContractV1()
                {
                    Id = opc.GetId(context.Encryptor),
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(context),
                    Status = MdmSupplyContractStatusKind.Active.Wrap(),
                    ActivationDate = DateTime.Now,
                    ClosureDate = DateTime.Now.AddYears(1)
                };
            }

            public static DeviceCommunicationParametersV1 BuildDeviceCommunicationParametersV1(IMdmContext context)
            {
                return new DeviceCommunicationParametersV1()
                {
                    FirmwareVersion = MdmDeviceRawDataKind.FirmwareVersion.ToString(),
                };
            }

            public static ConnectedEquipmentV1 BuildSampleConnectedEquipmentV1(IMdmContext context)
            {
                var deviceReduced = BuildSampleDeviceReducedV1(context, SampleORM.SampleKSE);
                return new ConnectedEquipmentV1()
                {
                    Id = deviceReduced.Id,
                    SerialNumber = deviceReduced.SerialNumber,
                    Brand = deviceReduced.Brand,
                    Description = deviceReduced.Description,
                    Kind = deviceReduced.Kind,
                    Model = deviceReduced.Model,
                    ConnectedEquipmentKind = MdmConnectedEquipmentKind.ActiveMeasure2.Wrap(),
                    Detail1 = "Detail 1",
                    Detail2 = "Detail 2",
                    Detail3 = "Detail 3",
                    Service = MdmServiceKind.Gas.Wrap(),
                    SizeClass = MdmExternalSizeClassKind.G10.Wrap(),
                    HesProtocol = SampleDto.SampleProtocol.ToDeviceHesProtocolV1(),
                    RemoteReadingId = "#",
                    CommunicationParameters = BuildDeviceCommunicationParametersV1(context)
                };
            }

            public static SupplyPointConnectedEquipmentV1 BuildSampleSupplyPointConnectedEquipmentV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();

                return new SupplyPointConnectedEquipmentV1()
                {
                    Id = opc.GetId(context.Encryptor),
                    InstallationDate = DateTime.Now,
                    RemovalDate = DateTime.Now,
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(context),
                    ConnectedEquipment = BuildSampleConnectedEquipmentV1(context)
                };
            }

            public static SupplyPointCustomerV1 BuildSampleSupplyPointCustomerV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();

                return new SupplyPointCustomerV1()
                {
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(context),
                    Id = opc.GetId(context.Encryptor),
                    Customer = BuildSampleCustomerV1(context),
                    From = DateTime.Now,
                    To = DateTime.Now.AddYears(1),
                };
            }

            public static SupplyPointStatusV1 BuildSampleSupplyPointStatusV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();

                return new SupplyPointStatusV1()
                {
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(context),
                    Id = opc.GetId(context.Encryptor),
                    From = DateTime.Now,
                    To = DateTime.Now.AddYears(1),
                    Status = MdmSupplyPointStatusKind.Active.Wrap(),
                    Closure = MdmSupplyPointClosureKind.PdMConnected.Wrap(),
                    Note = "Note"
                };
            }

            public static SwProfileV1 BuildSampleSwProfileV1(OPC opc, IMdmContext context)
            {
                return new SwProfileV1()
                {
                    Id = opc.GetId(context.Encryptor),
                    Description = "Sample 2 Sw Profile",
                    Application = opc.APPN.Wrap(context),
                    Kind = opc.TYPP.Wrap(context),
                    Company = BuildSampleCompanyMainInfoV1(context),
                    SwFeatures = BuildSampleSwFeatures(context),
                    SwMenuItems = BuildSampleSwMenuItems(context),
                };
            }

            public static SupplyPointBillingSystemV1 BuildSampleSupplyPointBillingSystemV1(IMdmContext context)
            {
                OPC opc = SampleORM.BuildSampleOPCEx();
                return new SupplyPointBillingSystemV1()
                {
                    Id = opc.GetId(context.Encryptor),
                    BillingSystem = MdmBillingSystemKind.PrePaid.Wrap(),
                    SupplyPoint = BuildSampleSupplyPointMainInfoV1(context)
                };
            }

            public static SupplyPointMainInfoV1 BuildSampleSupplyPointMainInfoV1(IMdmContext context, MdmServiceKind service = MdmServiceKind.Electric)
            {
                var ute = SampleORM.BuildSampleUTE(service, context);
                return BuildSampleSupplyPointMainInfoV1(ute, context);
            }

            public static SupplyPointMainInfoV1 BuildSampleSupplyPointMainInfoV1(UTE ute, IMdmContext context)
            {
                return new SupplyPointMainInfoV1()
                {
                    Id = ute.GetId(context.Encryptor),
                    Code = ute.CODUTE,
                    MasterCode = ute.CODUTE,
                };
            }

            public static SwModuleV1 BuildSampleSwModuleV1(IMdmContext context)
            {
                XMDLKEY xmdlKey = new XMDLKEY() { APPN = TrnApplicationKind.Web, CMDL = "R-GDM1", LNG = TrnLanguage.EN };
                return new SwModuleV1()
                {
                    Id = xmdlKey.GetId(context.Encryptor),
                    Description = "Sample Sw Module",
                    Application = TrnApplicationKind.Web.Wrap(context),
                    Code = "R-GDM1"
                };
            }

            public static SwChangeLogV1 BuildSampleSwChangeLogV1(IMdmContext context)
            {
                return new SwChangeLogV1()
                {
                    Application = TrnApplicationKind.Web.Wrap(context),
                    Date = DateTime.Now,
                    DeploymentDate = DateTime.Now,
                    Note = "Test",
                    Version = "x.x.x.x",
                    RequiredSwModule = BuildSampleSwModuleV1(context)
                };
            }

            public static List<SwFeatureV1> BuildSampleSwFeatures(IMdmContext context)
            {
                List<SwFeatureV1> items = new List<SwFeatureV1>();
                XPERMISSIONSKEY xperKey1 = new XPERMISSIONSKEY() { TYP = TrnSwFeatureKind.Editing, IDPER = "CMP" };
                XPERMISSIONSKEY xperKey2 = new XPERMISSIONSKEY() { TYP = TrnSwFeatureKind.Special, IDPER = "CMP" };
                XPERMISSIONSKEY xperKey3 = new XPERMISSIONSKEY() { TYP = TrnSwFeatureKind.Editing, IDPER = "DMY" };

                items.Add(new SwFeatureV1()
                {
                    Id = xperKey1.GetId(context.Encryptor),
                    Description = "Description",
                    Kind = TrnSwFeatureKind.Editing.Wrap(context),
                    Application = TrnApplicationKind.Web.Wrap(context),
                });

                items.Add(new SwFeatureV1()
                {
                    Id = xperKey2.GetId(context.Encryptor),
                    Description = "Description",
                    Kind = TrnSwFeatureKind.Special.Wrap(context),
                    Application = TrnApplicationKind.Web.Wrap(context),
                });

                items.Add(new SwFeatureV1()
                {
                    Id = xperKey3.GetId(context.Encryptor),
                    Description = "Description",
                    Kind = TrnSwFeatureKind.Special.Wrap(context),
                    Application = TrnApplicationKind.Web.Wrap(context),
                });

                return items;
            }

            public static List<SwMenuItemV1> BuildSampleSwMenuItems(IMdmContext context)
            {
                //Note(!!!): it is better that KMN exists in the XMNU table for test
                List<SwMenuItemV1> items = new List<SwMenuItemV1>();
                XMNUKEY xmnuKey1 = new XMNUKEY() { APPN = TrnApplicationKind.Web, KMN = "001" };
                XMNUKEY xmnuKey2 = new XMNUKEY() { APPN = TrnApplicationKind.Web, KMN = "070" };

                items.Add(new SwMenuItemV1()
                {
                    Id = xmnuKey1.GetId(context.Encryptor),
                    Description = "SamplePage1",
                    Url = "/sample/page1",
                    SmartMeteringApplicableServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Gas.Wrap(context), MdmServiceKind.Water.Wrap(context)
                },
                    SmartGridApplicableServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Cathodic.Wrap(context)
                },
                });

                items.Add(new SwMenuItemActivationInfoV1()
                {
                    Id = xmnuKey2.GetId(context.Encryptor),
                    Description = "SamplePage2",
                    Url = "/sample/page2",
                    SmartMeteringApplicableServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Gas.Wrap(context), MdmServiceKind.Electric.Wrap(context)
                }
                });

                return items;
            }

            public static CustomerMainInfoV1 BuildSampleCustomerMainInfoV1(IMdmContext context)
            {
                UFIKEY keyUFI = new UFIKEY() { IDN = SampleORM.SampleIDN, KUF = SampleORM.SampleKUF };

                return new CustomerMainInfoV1()
                {
                    Id = keyUFI.GetId(context.Encryptor),
                    Code = SampleORM.SampleValue5Digit,
                    Description = String.Join(" ", new string[] { SampleDto.SampleFirstName, SampleDto.SampleLastName })
                };
            }

            public static DeviceReducedV1 BuildSampleDeviceReducedV1(string kse, IMdmContext context)
            {
                MSEKEY msekey = new MSEKEY() { IDN = SampleORM.SampleIDN, KSE = kse };
                return new DeviceReducedV1()
                {
                    Id = msekey.GetId(context.Encryptor),
                    SerialNumber = SampleORM.SampleValue5Digit,
                    Brand = "",
                    Description = "Meter",
                    Kind = MdmDeviceKind.Meter.Wrap(),
                    Model = "",
                };
            }

            public static DeviceReducedV1 BuildSampleDeviceReducedV1(IMdmContext context, string kse)
            {
                MSEKEY msekey = new MSEKEY() { IDN = SampleORM.SampleIDN, KSE = kse };
                return new DeviceReducedV1()
                {
                    Id = msekey.GetId(context.Encryptor),
                    SerialNumber = SampleORM.SampleValue5Digit,
                    Brand = "",
                    Description = "Meter",
                    Kind = MdmDeviceKind.Meter.Wrap(),
                    Model = "",
                };
            }

            public static GPSPointV1 BuildSampleGPSPointV1(IMdmContext context)
            {
                UTEKEY utekey = new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT };
                return new GPSPointV1()
                {
                    Id = utekey.GetId(context.Encryptor),
                    XCoordinate = SampleDto.SampleXCoordinate,
                    YCoordinate = SampleDto.SampleYCoordinate,
                    ZCoordinate = SampleDto.SampleZCoordinate,
                    MapDatum = SampleDto.SampleMapDatum.Wrap(),
                };
            }

            public static ServedMunicipalityV1 BuildSampleServedMunicipalityV1(IMdmContext context)
            {
                CSEKEY csekey = new CSEKEY() { IDN = SampleORM.SampleIDN, KCOM = SampleORM.SampleKCOM };
                return new ServedMunicipalityV1()
                {
                    Company = BuildSampleCompanyMainInfoV1(context),
                    City = SampleDto.SampleCity,
                    PostalCode = SampleDto.SamplePostalCode,
                    Province = SampleDto.SampleProvince,
                    State = SampleDto.SampleState,
                    Id = csekey.GetId(context.Encryptor)
                };
            }

            public static ServedMunicipalityStreetV1 BuildSampleServedMunicipalityStreetV1(IMdmContext context)
            {
                CSEKEY csekey = new CSEKEY() { IDN = SampleORM.SampleIDN, KCOM = SampleORM.SampleKCOM };
                return new ServedMunicipalityStreetV1()
                {
                    Company = BuildSampleCompanyMainInfoV1(context),
                    Block = SampleDto.SampleBlock,
                    ServedMunicipality = BuildSampleServedMunicipalityV1(context),
                    Street = SampleDto.SampleStreet,
                    Id = csekey.GetId(context.Encryptor),
                };
            }

            public static PositionV1 BuildSamplePositionV1(IMdmContext context)
            {
                UteCseSteKEY key = new UteCseSteKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT, KCOM = SampleORM.SampleKCOM, KST = SampleORM.SampleKST };
                return new PositionV1()
                {
                    Address = SampleDto.SampleAddress,
                    FullAddress = SampleDto.SampleFullAddress,
                    GPSPoint = BuildSampleGPSPointV1(context),
                    Id = key.GetId(context.Encryptor),
                    Room = SampleDto.SampleRoom,
                    Suite = SampleDto.SampleSuite,
                    ServedMunicipality = BuildSampleServedMunicipalityV1(context),
                    ServedMunicipalityStreet = BuildSampleServedMunicipalityStreetV1(context),
                    StreetNumber = SampleDto.SampleStreetNumber,
                };
            }

            public static UserV1 BuildSampleUserV1(IMdmContext context)
            {
                LGNKEY keyLgn = new LGNKEY()
                {
                    IDH = SampleORM.SampleIDH,
                    KLGN = SampleORM.SampleKLGN,
                    KAUTH = SampleORM.SampleKAUTH
                };

                return new UserV1()
                {
                    Id = keyLgn.GetId(context.Encryptor),
                    UserName = SampleDto.SampleUserName,
                    FirstName = "TAMM",
                    LastName = "3.0",
                    Email = SampleDto.SampleUserEmail,
                    Language = TrnLanguage.IT.Wrap(context),
                    CompanyProfile = BuildSampleCompanyProfileReducedV1(context),
                    Operators = new List<OperatorV1>() { BuildSampleOperatorV1(context) },
                    LastAccessDate = DateTime.Now,
                    Status = TrnUserStatus.Enabled.Wrap(context),
                    InternalId = "SampleInternalId",
                };
            }

            public static UserExtendedV1 BuildSampleUserExtendedV1(IMdmContext context)
            {
                var userEx = new UserExtendedV1(BuildSampleUserV1(context));
                userEx.AuthenticationKinds = new TrnEnumCollection<TrnAuthenticationKind>()
            {
                TrnAuthenticationKind.ActiveDirectory.Wrap(context)
            };
                return userEx;
            }

            public static SwPreferenceV1 BuildSampleSwPreferenceV1(IMdmContext context)
            {
                var keyLgn = SampleORM.GetContextUserLGNKEY(context);
                LGNPREFKEY keyLgnPref = new LGNPREFKEY() { IDH = keyLgn.IDH, KLGN = keyLgn.KLGN, TPREF = SampleORM.SampleKey3Digit };

                return new SwPreferenceV1()
                {
                    Id = keyLgnPref.GetId(context.Encryptor),
                    Key = SampleORM.SampleKey3Digit,
                    Value = SampleORM.SampleValue3Digit
                };
            }

            public static SwMenuItemV1 BuildSampleSwMenuItemV1(IMdmContext context)
            {
                XMNUKEY xmnuKey = new XMNUKEY() { APPN = TrnApplicationKind.Web, KMN = SampleORM.SampleKMN };
                return new SwMenuItemV1()
                {
                    Id = xmnuKey.GetId(context.Encryptor),
                    Description = "Sample Page",
                    ParentId = xmnuKey.GetId(context.Encryptor),
                    Url = "/myapp/samplepage",
                    SmartMeteringApplicableServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Gas.Wrap(context), MdmServiceKind.Water.Wrap(context)
                },
                    SmartGridApplicableServices = new TrnEnumCollection<MdmServiceKind>()
                {
                    MdmServiceKind.Cathodic.Wrap(context)
                }
                };
            }

            public static SwControlSettingV1 BuildSampleSwControlSettingV1(IMdmContext context)
            {
                LGCTLPKEY lgctlpKey = new LGCTLPKEY() { IDH = SampleORM.SampleIDH, KLGN = SampleORM.SampleKLGN, TYPP = SampleORM.SampleCTLPTYP, IDCTL = SampleORM.SampleValue3Digit, IDEL = SampleORM.SampleValue3Digit };
                return new SwControlSettingV1()
                {
                    Id = lgctlpKey.GetId(context.Encryptor),
                    ElementId = SampleORM.SampleKey3Digit,
                    ControlId = SampleORM.SampleKey3Digit,
                    Key = SampleORM.SampleCTLPTYP,
                    Value = SampleORM.SampleValue3Digit
                };
            }

            public static SwNotificationV1 BuildSampleSwNotificationV1(LGNNT lgnnt, IMdmContext context)
            {
                return new SwNotificationV1()
                {
                    Id = lgnnt.GetId(context.Encryptor),
                    Read = false,
                };
            }

            public static List<QuarterHourLoadProfileRawDataV1> BuildSampleQuarterHourLoadProfileRawDataV1List(string deviceSerialNumber, DateTime from, DateTime to, IMdmUnitOfWork uow, string remoteReadingId = "#", bool setNullIdtlt = false, bool generateInvalidSamples = false, bool generateOutOfRangeSamples = false, TypeDayOfSamples typeDay  = TypeDayOfSamples.NormalDay)
            {
                IMdmContext context = uow.Context;
                var numberOfSamples = typeDay == TypeDayOfSamples.DaylightSavingsTransitionEndDay ? 100 : 96;
                var items = new List<QuarterHourLoadProfileRawDataV1>();

                double?[] fakeValues = new double?[100];

                MdmLoadProfileValidityRawData?[] fakeChecks = new MdmLoadProfileValidityRawData?[100];
                for (int j = 0; j < numberOfSamples; j++)
                {
                    if (generateInvalidSamples && j >= 10 && j <= 19)
                        fakeChecks[j] = MdmLoadProfileValidityRawData.Invalid;
                    else if (generateOutOfRangeSamples && j >= 20 && j <= 29)
                        fakeChecks[j] = MdmLoadProfileValidityRawData.OutOfRange;
                    else fakeChecks[j] = MdmLoadProfileValidityRawData.Ok;
                }
                if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay) {
                    for (global::System.Int32 i = 8; i < 12; i++)
                    {
                        fakeChecks[i] = MdmLoadProfileValidityRawData.Null;
                    }
                    
                }
                // by default, adding 30 days before
                if (from > to)
                {
                    to = DateTime.Now;
                    from = DateTime.Now.AddDays(-30);
                }

                DateTime currentDate = from;

                while (currentDate <= to)
                {
                    fakeValues = new double?[100];
                    for (int j = 0; j < numberOfSamples; j++)
                    {
                        if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay && j >= 8 && j <= 11)
                        {
                            fakeValues[j] = null;
                        }
                        else
                        {
                            fakeValues[j] = TrnRandom.NextDouble() * 100;
                        }
                    }

                    items.Add(new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        RemoteReadingId = setNullIdtlt ? null : remoteReadingId,
                        ExternalId = SampleGuid1.ToString(),
                        PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import.Wrap(context),
                        Source = MdmExternalDataSource.Import.Wrap(context),
                        TimeZone = TrnTimeZone.CentralEuropeStandardTime,
                        Timestamp = currentDate,
                        Values = fakeValues,
                        Checks = fakeChecks
                    });

                    fakeValues = new double?[100];
                    for (int j = 0; j < numberOfSamples; j++)
                    {
                        if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay && j >= 8 && j <= 11)
                        {
                            fakeValues[j] = null;
                        }
                        else { 
                            fakeValues[j] = TrnRandom.NextDouble() * 100;
                        }
                    }

                    items.Add(new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        RemoteReadingId = setNullIdtlt ? null : remoteReadingId,
                        ExternalId = SampleGuid1.ToString(),
                        PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import.Wrap(context),
                        Source = MdmExternalDataSource.Import.Wrap(context),
                        TimeZone = TrnTimeZone.CentralEuropeStandardTime,
                        Timestamp = currentDate,
                        Values = fakeValues,
                        Checks = fakeChecks
                    });

                    fakeValues = new double?[100];
                    for (int j = 0; j < numberOfSamples; j++)
                    {
                        if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay && j >= 8 && j <= 11)
                        {
                            fakeValues[j] = null;
                        }
                        else
                        {
                            fakeValues[j] = TrnRandom.NextDouble() * 100;
                        }
                    }

                    items.Add(new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        RemoteReadingId = setNullIdtlt ? null : remoteReadingId,
                        ExternalId = SampleGuid1.ToString(),
                        PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export.Wrap(context),
                        Source = MdmExternalDataSource.Import.Wrap(context),
                        TimeZone = TrnTimeZone.CentralEuropeStandardTime,
                        Timestamp = currentDate,
                        Values = fakeValues,
                        Checks = fakeChecks
                    });

                    fakeValues = new double?[100];
                    for (int j = 0; j < numberOfSamples; j++)
                    {
                        if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay && j >= 8 && j <= 11)
                        {
                            fakeValues[j] = null;
                        }
                        else
                        {
                            fakeValues[j] = TrnRandom.NextDouble() * 100;
                        }
                    }

                    items.Add(new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        RemoteReadingId = setNullIdtlt ? null : remoteReadingId,
                        ExternalId = SampleGuid1.ToString(),
                        PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export.Wrap(context),
                        Source = MdmExternalDataSource.Import.Wrap(context),
                        TimeZone = TrnTimeZone.CentralEuropeStandardTime,
                        Timestamp = currentDate,
                        Values = fakeValues,
                        Checks = fakeChecks
                    });

                    fakeValues = new double?[100];
                    for (int j = 0; j < numberOfSamples; j++)
                    {
                        if (typeDay == TypeDayOfSamples.DaylightSavingsTransitionStartDay && j >= 8 && j <= 11)
                        {
                            fakeValues[j] = null;
                        }
                        else
                        {
                            fakeValues[j] = TrnRandom.NextDouble() * 100;
                        }
                    }

                    items.Add(new InternalQuarterHourLoadProfileRawDataV1()
                    {
                        DeviceSerialNumber = deviceSerialNumber,
                        RemoteReadingId = setNullIdtlt ? null : remoteReadingId,
                        ExternalId = SampleGuid1.ToString(),
                        PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import.Wrap(context),
                        Source = MdmExternalDataSource.Import.Wrap(context),
                        TimeZone = TrnTimeZone.CentralEuropeStandardTime,
                        Timestamp = currentDate,
                        Values = fakeValues,
                        Checks = fakeChecks
                    });

                    currentDate = currentDate.AddDays(1);
                }

                return items;
            }


            public enum TypeDayOfSamples
            {
                NormalDay = 0,
                DaylightSavingsTransitionStartDay,
                DaylightSavingsTransitionEndDay
            }
            public static List<TammHesCommandActionRequestV1> BuildSampleTammAmrCommandActionRequestList(IMdmContext context)
            {
                var items = new List<TammHesCommandActionRequestV1>();

                items.Add(new TammHesCommandActionRequestV1() { ExternalId = Guid.NewGuid().ToString(), Status = MdmCommandRequestedStatus.Completed });
                items.Add(new TammHesCommandActionRequestV1() { ExternalId = Guid.NewGuid().ToString(), Status = MdmCommandRequestedStatus.Failed, FailureInfo = new FailureInfoV1() { Code = MdmCommandErrorCode.Expired, Message = "Timeout" } });

                return items;
            }

            public static List<ReadingRawDataV1> BuildSampleValidReadingRawDataList(string deviceSerialNumber, MdmServiceKind service, IMdmContext context)
            {
                var items = new List<ReadingRawDataV1>();
                DateTime dNow = DateTime.Now;

                switch (service)
                {
                    case MdmServiceKind.Gas:
                        for (int i = 0; i < 100; i++)
                        {
                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected,
                                ReadingType = MdmReadingType.Instantaneous,
                                Timestamp = DateTime.Now.AddMinutes(-i),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100
                            });
                        }

                        for (int i = 0; i < 50; i++)
                        {
                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected,
                                ReadingType = MdmReadingType.Instantaneous,
                                Timestamp = DateTime.Now.AddMinutes(-i),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100
                            });
                        }

                        break;

                    case MdmServiceKind.Electric:
                        for (int i = 0; i < 100; i++)
                        {
                            dNow = DateTime.Now.AddDays(-i);

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Exc,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Wit,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Exc,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });

                            items.Add(new ReadingRawDataV1()
                            {
                                DeviceSerialNumber = deviceSerialNumber,
                                RemoteReadingId = "#",
                                Id = SampleGuid1.ToString(),
                                PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                                ReadingType = dNow.Day == 1 ? MdmReadingType.BillingPeriod : MdmReadingType.Daily,
                                Timestamp = new DateTime(dNow.Year, dNow.Month, dNow.Day, 0, 0, 0),
                                ValidationStatus = MdmReadingValidity.Ok,
                                ValueRate1 = TrnRandom.NextDouble() * 100,
                                ValueRate2 = TrnRandom.NextDouble() * 100,
                                ValueRate3 = TrnRandom.NextDouble() * 100
                            });
                        }

                        break;

                    default:
                        throw new TrnNotSupportedException($"BuildSampleValidReadingRawDataList: generation of Sample Readings for service {service} not supported");
                }

                items.ForEach(i =>
                {
                    if (i.ValueRate1.HasValue || i.ValueRate2.HasValue || i.ValueRate3.HasValue || i.ValueRate4.HasValue || i.ValueRate5.HasValue || i.ValueRate6.HasValue)
                    {
                        i.Value = (i.ValueRate1 ?? 0) + (i.ValueRate2 ?? 0) + (i.ValueRate3 ?? 0) + (i.ValueRate4 ?? 0) + (i.ValueRate5 ?? 0) + (i.ValueRate6 ?? 0);
                    }
                });

                return items;
            }

            public static List<ReadingRawDataV1> BuildSampleWrongReadingRawDataList(string deviceSerialNumber, MdmServiceKind service, IMdmContext context)
            {
                var items = new List<ReadingRawDataV1>();

                switch (service)
                {
                    case MdmServiceKind.Gas:

                        items.Add(new ReadingRawDataV1()
                        {
                            DeviceSerialNumber = deviceSerialNumber,
                            RemoteReadingId = "#",
                            Id = SampleGuid1.ToString(),
                            PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected,
                            ReadingType = MdmReadingType.Instantaneous,
                            ValidationStatus = MdmReadingValidity.Ok,
                            ValueRate1 = TrnRandom.NextDouble() * 100
                        });

                        items.Add(new ReadingRawDataV1()
                        {
                            DeviceSerialNumber = deviceSerialNumber,
                            RemoteReadingId = "#",
                            Id = SampleGuid1.ToString(),
                            PhysicalQuantity = MdmReadingMeasureType.Tot_Volume_Corrected,
                            Timestamp = DateTime.Now.AddMinutes(10),
                            ValidationStatus = MdmReadingValidity.Ok,
                            ValueRate1 = TrnRandom.NextDouble() * 100
                        });

                        break;

                    case MdmServiceKind.Electric:

                        items.Add(new ReadingRawDataV1()
                        {
                            DeviceSerialNumber = deviceSerialNumber,
                            RemoteReadingId = "#",
                            Id = SampleGuid1.ToString(),
                            PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Exc,
                            ReadingType = MdmReadingType.BillingPeriod,
                            ValidationStatus = MdmReadingValidity.Ok,
                            ValueRate1 = TrnRandom.NextDouble() * 100,
                            ValueRate2 = TrnRandom.NextDouble() * 100,
                            ValueRate3 = TrnRandom.NextDouble() * 100
                        });

                        items.Add(new ReadingRawDataV1()
                        {
                            Id = SampleGuid1.ToString(),
                            PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                            Timestamp = DateTime.Now,
                            ValidationStatus = MdmReadingValidity.Ok,
                            ValueRate1 = TrnRandom.NextDouble() * 100,
                            ValueRate2 = TrnRandom.NextDouble() * 100,
                            ValueRate3 = TrnRandom.NextDouble() * 100
                        });

                        break;

                    default:
                        throw new TrnNotSupportedException($"BuildSampleReadingRawDataList: generation of Sample Readings for service {service} not supported");
                }

                items.ForEach(i =>
                {
                    if (i.ValueRate1.HasValue || i.ValueRate2.HasValue || i.ValueRate3.HasValue || i.ValueRate4.HasValue || i.ValueRate5.HasValue || i.ValueRate6.HasValue)
                    {
                        i.Value = (i.ValueRate1 ?? 0) + (i.ValueRate2 ?? 0) + (i.ValueRate3 ?? 0) + (i.ValueRate4 ?? 0) + (i.ValueRate5 ?? 0) + (i.ValueRate6 ?? 0);
                    }
                });

                return items;
            }

            public static List<InternalReadingRawDataV1> CreateSampleInternalReadingRawDataSet(IMdmUnitOfWork uow, int itemsCount = 10)
            {
                var dataSet = BuildSampleInternalReadingRawDataSet(uow);
                var repoBufReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                repoBufReadings.CreateForDataSet(dataSet);
                return dataSet;
            }

            public static List<InternalReadingRawDataV1> BuildSampleInternalReadingRawDataSet(IMdmUnitOfWork uow, int itemsCount = 10, bool variableData = false, string idn = SampleORM.SampleIDN, MdmReadingValidity validity = MdmReadingValidity.Ok, string codmse = SampleORM.SampleCODMSE, string idtlt = SampleORM.SampleCODMSE)
            {
                var dataSet = new List<InternalReadingRawDataV1>();

                var sinfo = SINFODB.Load(new SINFOKEY { IDN = idn }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn), uow);

                var ute = UTEDB.Load(new UTEKEY() { IDN = idn, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn, codmse, idtlt), uow);
                MMU sampleMMU = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                sampleMMU.DMON = sampleMMU.DMON.AddYears(-1);
                sampleMMU = SampleORM.CreateSampleMMU(uow, sampleMMU);
                for (int i = 0; i < itemsCount; i++)
                {
                    var raw = new InternalReadingRawDataV1()
                    {
                        DeviceSerialNumber = mse.CODMSE,
                        RemoteReadingId = mse.IDTLT,
                        Origin = variableData ? (i % 2 == 0 ? MdmReadingOrigin.DataReading : MdmReadingOrigin.Installation) : MdmReadingOrigin.Spontaneous,
                        PhysicalQuantity = variableData ? (i % 2 == 0 ? MdmReadingMeasureType.Energy_Wit : MdmReadingMeasureType.MaxFlow_Corrected) : MdmReadingMeasureType.Tot_EnActive_Wit,
                        ReadingType = variableData ? (i % 2 == 0 ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous) : MdmReadingType.Daily,
                        Source = MdmExternalDataSource.Hes,
                        Timestamp = DateTime.Today.AddDays(-i - 1),
                        ValidationStatus = validity,
                        Value = variableData ? i + 1 : 10,
                        ValueRate1 = variableData ? i + 2 : 9,
                        ValueRate2 = variableData ? i + 3 : 8,
                        ValueRate3 = variableData ? i + 4 : 7,
                        ValueRate4 = variableData ? i + 5 : 6,
                        ValueRate5 = variableData ? i + 6 : 5,
                        ValueRate6 = variableData ? i + 7 : 4,
                        OrderIndex = variableData ? i + 8 : 0,
                        ValidationDetail = $"test-{i}",
                        RequestId = Guid.NewGuid()
                    };

                    dataSet.Add(raw);
                }

                return dataSet;
            }

            public static List<ReadingRawDataV1> BuildSampleReadingRawDataSet(IMdmUnitOfWork uow)
            {
                List<ReadingRawDataV1> bufferedReadings = new();

                var internalBufferedReadings = BuildSampleInternalReadingRawDataSet(uow);

                foreach (var internalBufferedReading in internalBufferedReadings)
                {
                    var bufferedReading = ReadingRawDataV1MappingHelper.MapReadingRawDataV1(internalBufferedReading);
                    bufferedReadings.Add(bufferedReading);
                }

                return bufferedReadings;
            }

            public static InternalReadingRawDataV1 BuildSampleInternalReadingRawDataV1(IMdmContext context, int? orderIdx = null)
            {
                var reading = BuildSampleReadingV1(SampleORM.SampleKSE, MdmServiceKind.Gas, MdmReadingType.Instantaneous, DateTime.Now, MdmReadingValidity.Ok, context);

                return new InternalReadingRawDataV1
                {
                    Id = reading.Id,
                    DeviceSerialNumber = reading.DeviceSerialNumber,
                    PhysicalQuantity = reading.PhysicalQuantity,
                    ReadingType = reading.ReadingType,
                    Source = reading.Source,
                    ValidationStatus = reading.ValidationStatus,
                    Timestamp = reading.Timestamp,
                    Value = reading.Value,
                    ValueRate1 = reading.ValueRate1,
                    ValueRate2 = reading.ValueRate2,
                    ValueRate3 = reading.ValueRate3,
                    ValueRate4 = reading.ValueRate4,
                    ValueRate5 = reading.ValueRate5,
                    ValueRate6 = reading.ValueRate6,
                    ValidationDetail = reading.ValidationDetail,
                    RemoteReadingId = SampleORM.SampleIDTLT,
                    OrderIndex = orderIdx,
                };
            }

            public static InternalDeviceReadingV1 BuildSampleInternalDeviceReadingV1(IMdmContext context)
            {
                var bufferedReading = BuildSampleInternalReadingRawDataV1(context);
                var company = BuildSampleCompanyV1(null, context);
                var device = BuildSampleDeviceMainInfoV1(SampleORM.SampleKSE, context);

                return new InternalDeviceReadingV1
                {
                    CompanyId = company.Id,
                    DeviceId = device.Id,
                    Reading = bufferedReading,
                };
            }

            public static InternalDeviceReadingForProcessingV1 BuildSampleInternalDeviceReadingForProcessingV1(IMdmContext context, string kse, Guid hesTicket, int? orderIdx)
            {
                var bufferedReading = BuildSampleInternalReadingRawDataV1(context, orderIdx);
                var company = BuildSampleCompanyV1(null, context);
                var device = BuildSampleDeviceMainInfoV1(kse, context);

                return new InternalDeviceReadingForProcessingV1
                {
                    HesTicket = hesTicket,
                    CompanyId = company.Id,
                    DeviceId = device.Id,
                    Reading = bufferedReading,
                };
            }

            public static CustomerV1 BuildSampleCustomerV1(IMdmContext context)
            {
                UFIKEY keyUFI = new UFIKEY() { IDN = SampleORM.SampleIDN, KUF = SampleORM.SampleKUF };

                return new CustomerV1()
                {
                    Id = keyUFI.GetId(context.Encryptor),
                    Code = SampleORM.SampleValue5Digit,
                    Description = String.Join(" ", new string[] { SampleDto.SampleFirstName, SampleDto.SampleLastName }),
                    FirstName = SampleDto.SampleFirstName,
                    LastName = SampleDto.SampleLastName,
                    BusinessName = SampleDto.SampleBusinessName,
                    Kind = MdmCustomerKind.PrivateCitizen.Wrap(context),
                    TaxOrVatCode = SampleORM.SampleCODUTE,
                    RegisterDate = SampleDateTime,
                    Email = SampleDto.SampleUserEmail,
                    Company = BuildSampleCompanyMainInfoV1(context)
                };
            }

            public static CustomerExtendedEditV1 BuildSampleCustomerExtendedEditV1(IMdmContext context)
            {
                UFIKEY keyUFI = new UFIKEY() { IDN = SampleORM.SampleIDN, KUF = SampleORM.SampleKUF };

                return new CustomerExtendedEditV1()
                {
                    Id = keyUFI.GetId(context.Encryptor),
                    Code = SampleORM.SampleValue5Digit,
                    Description = String.Join(" ", new string[] { SampleDto.SampleFirstName, SampleDto.SampleLastName }),
                    FirstName = SampleDto.SampleFirstName,
                    LastName = SampleDto.SampleLastName,
                    BusinessName = SampleDto.SampleBusinessName,
                    Kind = MdmCustomerKind.PrivateCitizen.Wrap(context),
                    TaxOrVatCode = SampleORM.SampleCODUTE,
                    RegisterDate = SampleDateTime,
                    Email = SampleDto.SampleUserEmail,
                    Company = BuildSampleCompanyMainInfoV1(context),
                    Attachments = new List<Abstractions.V1.Attachments.AttachmentEditInfoV1>()
                };
            }

            public static DeviceFirmwareV1 BuildDeviceFirmwareV1(IMdmContext context)
            {
                DeviceFirmwareAdditionalInfoV1 additionalInfo = new DeviceFirmwareAdditionalInfoV1()
                {
                    Category = "cat",
                    Cia = "cia",
                    FileSize = "9633433",
                    HashTag = "#",
                    Id = "",
                    Kdl = "kdl",
                    Version = "x.x.x.x"
                };
                return new DeviceFirmwareV1()
                {
                    UploadedFileId = SampleDto.SampleFileName,
                    Description = String.Join(" ", new string[] { SampleDto.SampleFirstName, SampleDto.SampleLastName }),
                    HesProtocolCode = String.Join(" ", new string[] { SampleDto.SampleProtocol }),
                    AdditionalInfo = additionalInfo,
                    Company = BuildSampleCompanyMainInfoV1(context),
                };
            }

            public static ITrnWebApiFile BuildSampleWebApiFile()
            {
                return new TrnWebApiFile()
                {
                    ContentStream = SampleDto.BuildSampleImage(),
                    Kind = TrnWebApiFileKind.Jpg,
                    Name = SampleDto.SampleFileName
                };
            }

            public static WorkOrderRequestV1 BuildSameplSupplyACtivationWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderSupplyActivationElectricContentV1 content = new WorkOrderSupplyActivationElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3300,
                    EngagedPowerT2 = 3300,
                    EngagedPowerT3 = 3300,
                    EngagedPowerT4 = 3300,
                    EngagedPowerT5 = 3300,
                    EngagedPowerT6 = 3300,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.SupplyActivation,
                    SupplyPointCode = SampleEnelTwoBeat.SampleSupplyPointCode,
                    DeviceSerialNumber = SampleEnelTwoBeat.SampleMeterSerialNumber,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WorkOrderRequestV1 BuildSampleWorkForceInstallationWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderInstallationElectricContentV1 content = new WorkOrderInstallationElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3000,
                    EngagedPowerT2 = 3000,
                    EngagedPowerT3 = 3000,
                    EngagedPowerT4 = 3000,
                    EngagedPowerT5 = 3000,
                    EngagedPowerT6 = 3000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    ReductionFactor = 100,
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    Code = MdmWorkOrderCode.Installation,
                    SupplyPointCode = SampleEnelTwoBeat.SampleSupplyPointCode,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WorkOrderRequestV1 BuildSampleHesUpdateAddDeviceWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                var commandContent = new AddDeviceToHesElectricCommandContentV1()
                {
                    DeviceId = "1111",
                    BidirectionalSupply = true,
                    CalendarCode = "222",
                    DisconnectableSupply = true,
                    ExtendedStatusWord = "000001",
                    FixedSwVersion = "2.1",
                    HwVersion = "3",
                    LoadProfileSamplingFrequency = 15,
                    ReadingDay = 1,
                    ReadingMonth = 1,
                    ReadingRecurrence = 31,
                    StatusWord = "000001",
                    SwVersion = "3333",
                    TariffCode = "5345634534",
                    DeviceStatusKind = MdmDeviceStatusKind.Installed,
                };

                var content = new WorkOrderHesUpdateElectricContentV1()
                {
                    Command = new CommandContentV1()
                    {
                        Code = MdmCommandCode.AddDeviceinHes,
                        Raw = commandContent.SerializeAsJson(dtoSettings.Json)
                    }
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.HesUpdate,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WorkOrderRequestV1 BuildSampleHesUpdateUpdateDeviceWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                var commandContent = new UpdateDeviceToHesElectricCommandContentV1()
                {
                    BidirectionalSupply = true,
                    CalendarCode = "222",
                    DisconnectableSupply = true,
                    ExtendedStatusWord = "000001",
                    FixedSwVersion = "2.1",
                    HwVersion = "3",
                    LoadProfileSamplingFrequency = 15,
                    ReadingDay = 1,
                    ReadingMonth = 1,
                    ReadingRecurrence = 31,
                    StatusWord = "000001",
                    SwVersion = "3333",
                    TariffCode = "5345634534",
                };

                var content = new WorkOrderHesUpdateElectricContentV1()
                {
                    Command = new CommandContentV1()
                    {
                        Code = MdmCommandCode.UpdateDeviceToHes,
                        Raw = commandContent.SerializeAsJson(dtoSettings.Json)
                    }
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.HesUpdate,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.Tamm,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WorkOrderRequestV1 BuildSampleHesUpdateRemoveDeviceWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                var commandContent = new RemoveDeviceFromHesElectricCommandContentV1()
                {
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                };

                var content = new WorkOrderHesUpdateElectricContentV1()
                {
                    Command = new CommandContentV1()
                    {
                        Code = MdmCommandCode.RemoveDeviceFromHes,
                        Raw = commandContent.SerializeAsJson(dtoSettings.Json)
                    }
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.HesUpdate,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.Tamm,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WorkOrderRequestV1 BuildSampleRemoteDisconnectionWorkOrderRequest(string erpCode, TrnDtoSettings dtoSettings)
            {
                WorkOrderSupplyDisconnectionElectricContentV1 content = new WorkOrderSupplyDisconnectionElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3000,
                    EngagedPowerT2 = 3000,
                    EngagedPowerT3 = 3000,
                    EngagedPowerT4 = 3000,
                    EngagedPowerT5 = 3000,
                    EngagedPowerT6 = 3000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    NumberOfTokenValidityDays = 10,
                };

                return new WorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 3424 - E",
                    ExternalActivityCode = "MIS001",
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.SupplyDisconnection,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = erpCode,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WebWorkOrderRequestV1 BuildSampleWebRemoteDisconnectionWorkOrderRequest(string erpCode, string companyId, SupplyPointMeterV1 supplyPoint, IMdmContext context)
            {
                WorkOrderSupplyDisconnectionElectricContentV1 content = new WorkOrderSupplyDisconnectionElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3000,
                    EngagedPowerT2 = 3000,
                    EngagedPowerT3 = 3000,
                    EngagedPowerT4 = 3000,
                    EngagedPowerT5 = 3000,
                    EngagedPowerT6 = 3000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    NumberOfTokenValidityDays = 10,
                };

                SINFOKEY sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, context.Encryptor);

                return new WebWorkOrderRequestV1()
                {
                    CompanyId = companyId,
                    DeviceId = supplyPoint.Meter.Id,
                    SupplyPointId = supplyPoint.SupplyPoint.Id,
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 3424 - E",
                    ExternalActivityCode = "MIS001",
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.SupplyDisconnection,
                    SupplyPointCode = supplyPoint.SupplyPoint.Code,
                    DeviceSerialNumber = supplyPoint.Meter.SerialNumber,
                    ExternalCompanyCode = sinfoKey.IDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = erpCode,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(context),
                    }
                };
            }

            public static MassiveWorkOrderRequestV1 BuildSampleMassiveRemoteDataReadingWorkOrderRequest(string erpCode, TrnDtoSettings dtoSettings)
            {
                WorkOrderDataReadingElectricContentV1 content = new WorkOrderDataReadingElectricContentV1()
                {
                    Code = MdmDataReadingCode.Totalizers,
                    Criteria = MdmDataReadingFilterMode.Billing,
                    BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    Sign = MdmElectricReadingSign.Input,
                };

                var workOrderRequests = new List<WorkOrderRequestMainInfoV1>();
                workOrderRequests.Add(new WorkOrderRequestMainInfoV1()
                {
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    RequestId = "001",
                });

                return new MassiveWorkOrderRequestV1()
                {
                    ExternalId = "ODL - 3424 - E",
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.DataReading,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = erpCode,
                    StartDate = DateTime.Now,
                    WorkOrderRequests = workOrderRequests,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WebMassiveWorkOrderRequestV1 BuildSampleWebMassiveRemoteDataReadingWorkOrderRequest(string erpCode, IMdmContext context)
            {
                WorkOrderDataReadingElectricContentV1 content = new WorkOrderDataReadingElectricContentV1()
                {
                    Code = MdmDataReadingCode.Totalizers,
                    Criteria = MdmDataReadingFilterMode.Billing,
                    BillingPeriod = MdmDataReadingBillingPeriod.Last,
                    Sign = MdmElectricReadingSign.Input,
                };

                var workOrderRequests = new List<WorkOrderRequestMainInfoV1>();
                workOrderRequests.Add(new WorkOrderRequestMainInfoV1()
                {
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    RequestId = "001",
                });

                return new WebMassiveWorkOrderRequestV1()
                {
                    CompanyId = new SINFOKEY() { IDN = SampleORM.SampleIDN }.GetId(context.Encryptor),
                    ExternalId = "ODL - 3424 - E",
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    Code = MdmWorkOrderCode.DataReading,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = erpCode,
                    StartDate = DateTime.Now,
                    WorkOrderRequests = workOrderRequests,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(context),
                    }
                };
            }

            public static WebWorkOrderRequestV1 BuildSampleWorkForceDisconnectionWebWorkOrderRequest(string companyId, string supplyPoinId, string deviceId, TrnDtoSettings dtoSettings)
            {
                WorkOrderSupplyDisconnectionElectricContentV1 content = new WorkOrderSupplyDisconnectionElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3000,
                    EngagedPowerT2 = 3000,
                    EngagedPowerT3 = 3000,
                    EngagedPowerT4 = 3000,
                    EngagedPowerT5 = 3000,
                    EngagedPowerT6 = 3000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    NumberOfTokenValidityDays = 10,
                };

                return new WebWorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 3424 - E",
                    ExternalActivityCode = "MIS001",
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    Code = MdmWorkOrderCode.SupplyDisconnection,
                    SupplyPointCode = SampleORM.SampleCODUTE,
                    DeviceSerialNumber = SampleORM.SampleCODMSE,
                    CompanyId = companyId,
                    DeviceId = deviceId,
                    SupplyPointId = supplyPoinId,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.Tamm,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WfmWorkOrderRequestV1 BuildSampleWfmInstallationWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderInstallationElectricContentV1 content = new WorkOrderInstallationElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3300,
                    EngagedPowerT2 = 3300,
                    EngagedPowerT3 = 3300,
                    EngagedPowerT4 = 3300,
                    EngagedPowerT5 = 3300,
                    EngagedPowerT6 = 3300,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    ReductionFactor = 100,
                };

                return new WfmWorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    Code = MdmWorkOrderCode.Installation,
                    SupplyPointCode = SampleEnelTwoBeat.SampleSupplyPointCode,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    OperatorDescription = SampleDto.SampleFirstName,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WfmWorkOrderRequestV1 BuildSampleWfmEmergencySubstitutionWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderEmergencySubstitutionElectricContentV1 content = new WorkOrderEmergencySubstitutionElectricContentV1()
                {
                    NumberOfTokenValidityDays = 25,
                };

                return new WfmWorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    Code = MdmWorkOrderCode.EmergencySubstitution,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    OperatorDescription = SampleDto.SampleFirstName,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WfmWorkOrderRequestV1 BuildSampleWfmAccountTransferWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderAccountTransferElectricContentV1 content = new WorkOrderAccountTransferElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3300,
                    EngagedPowerT2 = 3300,
                    EngagedPowerT3 = 3300,
                    EngagedPowerT4 = 3300,
                    EngagedPowerT5 = 3300,
                    EngagedPowerT6 = 3300,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYB3FM.ToString()
                };

                return new WfmWorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    Code = MdmWorkOrderCode.AccountTransfer,
                    SupplyPointCode = SampleEnelTwoBeat.SampleSupplyPointCode,
                    DeviceSerialNumber = SampleEnelTwoBeat.SampleMeterSerialNumber,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    OperatorDescription = SampleDto.SampleFirstName,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static WfmWorkOrderRequestV1 BuildSampleWfmSupplyActivationWorkOrderRequest(TrnDtoSettings dtoSettings)
            {
                WorkOrderSupplyActivationElectricContentV1 content = new WorkOrderSupplyActivationElectricContentV1()
                {
                    AvailablePowerT1 = 3300,
                    AvailablePowerT2 = 3300,
                    AvailablePowerT3 = 3300,
                    AvailablePowerT4 = 3300,
                    AvailablePowerT5 = 3300,
                    AvailablePowerT6 = 3300,
                    EngagedPowerT1 = 3300,
                    EngagedPowerT2 = 3300,
                    EngagedPowerT3 = 3300,
                    EngagedPowerT4 = 3300,
                    EngagedPowerT5 = 3300,
                    EngagedPowerT6 = 3300,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = null,
                    CalendarCode = null,
                    MaximumProducedPower = 6000,
                    NumberOfTokenValidityDays = 15,
                    BillingStartDate = DateTime.Now.AddMinutes(-10),
                    BillingPeriodicity = 1,
                    DeviceDisplayCode = "DISP"
                };

                return new WfmWorkOrderRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    ExternalId = "ODL - 163123 - E",
                    ExternalActivityCode = "MIS001",
                    Code = MdmWorkOrderCode.SupplyActivation,
                    SupplyPointCode = SampleEnelTwoBeat.SampleSupplyPointCode,
                    DeviceSerialNumber = SampleEnelTwoBeat.SampleMeterSerialNumber,
                    ExternalCompanyCode = SampleORM.SampleIDN,
                    Service = MdmServiceKind.Electric,
                    OperatorDescription = SampleDto.SampleFirstName,
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content.SerializeAsJson(dtoSettings.Json),
                    }
                };
            }

            public static MemoryStream BuildSampleImage()
            {
                List<byte> sampleImage = new List<byte>();

                sampleImage.Add(0x89);
                sampleImage.Add(0x50);
                sampleImage.Add(0x4E);
                sampleImage.Add(0x47);
                sampleImage.Add(0x0D);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x1A);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x0D);
                sampleImage.Add(0x49);
                sampleImage.Add(0x48);
                sampleImage.Add(0x44);
                sampleImage.Add(0x52);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x1E);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x1E);
                sampleImage.Add(0x08);
                sampleImage.Add(0x06);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x3B);
                sampleImage.Add(0x30);
                sampleImage.Add(0xAE);
                sampleImage.Add(0xA2);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x06);
                sampleImage.Add(0x62);
                sampleImage.Add(0x4B);
                sampleImage.Add(0x47);
                sampleImage.Add(0x44);
                sampleImage.Add(0x00);
                sampleImage.Add(0xFF);
                sampleImage.Add(0x00);
                sampleImage.Add(0xFF);
                sampleImage.Add(0x00);
                sampleImage.Add(0xFF);
                sampleImage.Add(0xA0);
                sampleImage.Add(0xBD);
                sampleImage.Add(0xA7);
                sampleImage.Add(0x93);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x09);
                sampleImage.Add(0x70);
                sampleImage.Add(0x48);
                sampleImage.Add(0x59);
                sampleImage.Add(0x73);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x0B);
                sampleImage.Add(0x13);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x0B);
                sampleImage.Add(0x13);
                sampleImage.Add(0x01);
                sampleImage.Add(0x00);
                sampleImage.Add(0x9A);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x18);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x07);
                sampleImage.Add(0x74);
                sampleImage.Add(0x49);
                sampleImage.Add(0x4D);
                sampleImage.Add(0x45);
                sampleImage.Add(0x07);
                sampleImage.Add(0xE2);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x1C);
                sampleImage.Add(0x0C);
                sampleImage.Add(0x61);
                sampleImage.Add(0x16);
                sampleImage.Add(0x4E);
                sampleImage.Add(0x95);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x04);
                sampleImage.Add(0x72);
                sampleImage.Add(0x49);
                sampleImage.Add(0x44);
                sampleImage.Add(0x41);
                sampleImage.Add(0x54);
                sampleImage.Add(0x48);
                sampleImage.Add(0xC7);
                sampleImage.Add(0xAD);
                sampleImage.Add(0x57);
                sampleImage.Add(0x5D);
                sampleImage.Add(0x68);
                sampleImage.Add(0x1C);
                sampleImage.Add(0x55);
                sampleImage.Add(0x14);
                sampleImage.Add(0xFE);
                sampleImage.Add(0xCE);
                sampleImage.Add(0xBD);
                sampleImage.Add(0x33);
                sampleImage.Add(0x93);
                sampleImage.Add(0xEC);
                sampleImage.Add(0x76);
                sampleImage.Add(0xDB);
                sampleImage.Add(0x4D);
                sampleImage.Add(0xD2);
                sampleImage.Add(0xC6);
                sampleImage.Add(0xAC);
                sampleImage.Add(0xD9);
                sampleImage.Add(0x4D);
                sampleImage.Add(0x51);
                sampleImage.Add(0x34);
                sampleImage.Add(0x21);
                sampleImage.Add(0x69);
                sampleImage.Add(0x9B);
                sampleImage.Add(0x40);
                sampleImage.Add(0x4D);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x4B);
                sampleImage.Add(0xD4);
                sampleImage.Add(0x06);
                sampleImage.Add(0x89);
                sampleImage.Add(0xD4);
                sampleImage.Add(0x14);
                sampleImage.Add(0x6C);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x82);
                sampleImage.Add(0xA1);
                sampleImage.Add(0x48);
                sampleImage.Add(0x55);
                sampleImage.Add(0x0A);
                sampleImage.Add(0xE2);
                sampleImage.Add(0x83);
                sampleImage.Add(0xF8);
                sampleImage.Add(0xA0);
                sampleImage.Add(0x16);
                sampleImage.Add(0x05);
                sampleImage.Add(0x29);
                sampleImage.Add(0xA8);
                sampleImage.Add(0x0F);
                sampleImage.Add(0xBE);
                sampleImage.Add(0x56);
                sampleImage.Add(0xEA);
                sampleImage.Add(0x8B);
                sampleImage.Add(0x28);
                sampleImage.Add(0x08);
                sampleImage.Add(0xFE);
                sampleImage.Add(0x15);
                sampleImage.Add(0x05);
                sampleImage.Add(0x45);
                sampleImage.Add(0x10);
                sampleImage.Add(0x94);
                sampleImage.Add(0x22);
                sampleImage.Add(0x5A);
                sampleImage.Add(0xA1);
                sampleImage.Add(0xD6);
                sampleImage.Add(0x6A);
                sampleImage.Add(0xB4);
                sampleImage.Add(0x21);
                sampleImage.Add(0x31);
                sampleImage.Add(0x18);
                sampleImage.Add(0x30);
                sampleImage.Add(0x49);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x21);
                sampleImage.Add(0x8D);
                sampleImage.Add(0x59);
                sampleImage.Add(0xA3);
                sampleImage.Add(0x26);
                sampleImage.Add(0x31);
                sampleImage.Add(0x69);
                sampleImage.Add(0xF3);
                sampleImage.Add(0xB7);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x73);
                sampleImage.Add(0xCF);
                sampleImage.Add(0xF1);
                sampleImage.Add(0x21);
                sampleImage.Add(0xBB);
                sampleImage.Add(0x9B);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x66);
                sampleImage.Add(0x26);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x6B);
                sampleImage.Add(0xCF);
                sampleImage.Add(0xDB);
                sampleImage.Add(0xCC);
                sampleImage.Add(0xDC);
                sampleImage.Add(0x7B);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x3D);
                sampleImage.Add(0xE7);
                sampleImage.Add(0xFB);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x77);
                sampleImage.Add(0xEE);
                sampleImage.Add(0x50);
                sampleImage.Add(0x47);
                sampleImage.Add(0x47);
                sampleImage.Add(0xBB);
                sampleImage.Add(0x85);
                sampleImage.Add(0x25);
                sampleImage.Add(0x23);
                sampleImage.Add(0x00);
                sampleImage.Add(0x82);
                sampleImage.Add(0x95);
                sampleImage.Add(0x96);
                sampleImage.Add(0x7F);
                sampleImage.Add(0xE7);
                sampleImage.Add(0x92);
                sampleImage.Add(0x42);
                sampleImage.Add(0xCB);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x09);
                sampleImage.Add(0x55);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x63);
                sampleImage.Add(0x05);
                sampleImage.Add(0x4D);
                sampleImage.Add(0x06);
                sampleImage.Add(0x92);
                sampleImage.Add(0xFD);
                sampleImage.Add(0x38);
                sampleImage.Add(0xAF);
                sampleImage.Add(0x6D);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x09);
                sampleImage.Add(0x55);
                sampleImage.Add(0xBA);
                sampleImage.Add(0x03);
                sampleImage.Add(0x5B);
                sampleImage.Add(0x77);
                sampleImage.Add(0xB0);
                sampleImage.Add(0x2D);
                sampleImage.Add(0x8C);
                sampleImage.Add(0x8D);
                sampleImage.Add(0xF8);
                sampleImage.Add(0x02);
                sampleImage.Add(0x20);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x06);
                sampleImage.Add(0x15);
                sampleImage.Add(0x40);
                sampleImage.Add(0x0C);
                sampleImage.Add(0x29);
                sampleImage.Add(0x8C);
                sampleImage.Add(0x04);
                sampleImage.Add(0xB7);
                sampleImage.Add(0x49);
                sampleImage.Add(0x4A);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x9C);
                sampleImage.Add(0xFE);
                sampleImage.Add(0xED);
                sampleImage.Add(0x42);
                sampleImage.Add(0xA7);
                sampleImage.Add(0xCD);
                sampleImage.Add(0xFC);
                sampleImage.Add(0x32);
                sampleImage.Add(0x80);
                sampleImage.Add(0x6A);
                sampleImage.Add(0x00);
                sampleImage.Add(0x06);
                sampleImage.Add(0x80);
                sampleImage.Add(0x06);
                sampleImage.Add(0xF0);
                sampleImage.Add(0x4F);
                sampleImage.Add(0xDB);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x89);
                sampleImage.Add(0x57);
                sampleImage.Add(0x5B);
                sampleImage.Add(0x8F);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x3C);
                sampleImage.Add(0x57);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x36);
                sampleImage.Add(0x4C);
                sampleImage.Add(0xD1);
                sampleImage.Add(0xE4);
                sampleImage.Add(0x9C);
                sampleImage.Add(0xD2);
                sampleImage.Add(0xC2);
                sampleImage.Add(0x42);
                sampleImage.Add(0xFE);
                sampleImage.Add(0x41);
                sampleImage.Add(0x01);
                sampleImage.Add(0x00);
                sampleImage.Add(0xCA);
                sampleImage.Add(0x2F);
                sampleImage.Add(0x68);
                sampleImage.Add(0x4A);
                sampleImage.Add(0x69);
                sampleImage.Add(0x99);
                sampleImage.Add(0xB7);
                sampleImage.Add(0x6C);
                sampleImage.Add(0xDC);
                sampleImage.Add(0x73);
                sampleImage.Add(0xE3);
                sampleImage.Add(0x6F);
                sampleImage.Add(0x35);
                sampleImage.Add(0x5A);
                sampleImage.Add(0xBE);
                sampleImage.Add(0x0D);
                sampleImage.Add(0x9F);
                sampleImage.Add(0xF6);
                sampleImage.Add(0x7C);
                sampleImage.Add(0xD1);
                sampleImage.Add(0x60);
                sampleImage.Add(0xB1);
                sampleImage.Add(0x1C);
                sampleImage.Add(0x65);
                sampleImage.Add(0xD0);
                sampleImage.Add(0xD7);
                sampleImage.Add(0x33);
                sampleImage.Add(0xB6);
                sampleImage.Add(0x73);
                sampleImage.Add(0xEF);
                sampleImage.Add(0x4D);
                sampleImage.Add(0xCB);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x74);
                sampleImage.Add(0xCA);
                sampleImage.Add(0xEF);
                sampleImage.Add(0x63);
                sampleImage.Add(0xA2);
                sampleImage.Add(0xF3);
                sampleImage.Add(0x96);
                sampleImage.Add(0x70);
                sampleImage.Add(0xFC);
                sampleImage.Add(0x87);
                sampleImage.Add(0x2F);
                sampleImage.Add(0xCF);
                sampleImage.Add(0xD4);
                sampleImage.Add(0x8F);
                sampleImage.Add(0x97);
                sampleImage.Add(0x87);
                sampleImage.Add(0xD0);
                sampleImage.Add(0x32);
                sampleImage.Add(0x3B);
                sampleImage.Add(0x41);
                sampleImage.Add(0x73);
                sampleImage.Add(0x96);
                sampleImage.Add(0x83);
                sampleImage.Add(0x94);
                sampleImage.Add(0xD2);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x66);
                sampleImage.Add(0x4F);
                sampleImage.Add(0x05);
                sampleImage.Add(0xA5);
                sampleImage.Add(0xCE);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x4B);
                sampleImage.Add(0x76);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x4D);
                sampleImage.Add(0xD1);
                sampleImage.Add(0xB1);
                sampleImage.Add(0xC4);
                sampleImage.Add(0xD0);
                sampleImage.Add(0x6D);
                sampleImage.Add(0x5B);
                sampleImage.Add(0xDD);
                sampleImage.Add(0xF4);
                sampleImage.Add(0x2E);
                sampleImage.Add(0x00);
                sampleImage.Add(0xDA);
                sampleImage.Add(0x12);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x50);
                sampleImage.Add(0x22);
                sampleImage.Add(0xF7);
                sampleImage.Add(0x1B);
                sampleImage.Add(0xD2);
                sampleImage.Add(0x1F);
                sampleImage.Add(0xEE);
                sampleImage.Add(0x4D);
                sampleImage.Add(0xB8);
                sampleImage.Add(0x9F);
                sampleImage.Add(0xE7);
                sampleImage.Add(0x16);
                sampleImage.Add(0xF7);
                sampleImage.Add(0xC5);
                sampleImage.Add(0x74);
                sampleImage.Add(0x5C);
                sampleImage.Add(0xB3);
                sampleImage.Add(0x74);
                sampleImage.Add(0x31);
                sampleImage.Add(0xD1);
                sampleImage.Add(0x45);
                sampleImage.Add(0x43);
                sampleImage.Add(0x74);
                sampleImage.Add(0x8D);
                sampleImage.Add(0x00);
                sampleImage.Add(0x33);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x39);
                sampleImage.Add(0x83);
                sampleImage.Add(0x1F);
                sampleImage.Add(0x47);
                sampleImage.Add(0x1B);
                sampleImage.Add(0x27);
                sampleImage.Add(0x86);
                sampleImage.Add(0x42);
                sampleImage.Add(0x55);
                sampleImage.Add(0x70);
                sampleImage.Add(0xD8);
                sampleImage.Add(0x78);
                sampleImage.Add(0x95);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x95);
                sampleImage.Add(0x17);
                sampleImage.Add(0x0E);
                sampleImage.Add(0x97);
                sampleImage.Add(0x3A);
                sampleImage.Add(0x9F);
                sampleImage.Add(0x36);
                sampleImage.Add(0x8F);
                sampleImage.Add(0x8E);
                sampleImage.Add(0x0D);
                sampleImage.Add(0xD6);
                sampleImage.Add(0x56);
                sampleImage.Add(0xA5);
                sampleImage.Add(0x93);
                sampleImage.Add(0x6F);
                sampleImage.Add(0x95);
                sampleImage.Add(0xB1);
                sampleImage.Add(0x79);
                sampleImage.Add(0xD7);
                sampleImage.Add(0x61);
                sampleImage.Add(0xF3);
                sampleImage.Add(0x8A);
                sampleImage.Add(0x12);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x12);
                sampleImage.Add(0x60);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x4D);
                sampleImage.Add(0x34);
                sampleImage.Add(0x5A);
                sampleImage.Add(0xB8);
                sampleImage.Add(0xC1);
                sampleImage.Add(0x25);
                sampleImage.Add(0x75);
                sampleImage.Add(0x1D);
                sampleImage.Add(0x90);
                sampleImage.Add(0x05);
                sampleImage.Add(0x2D);
                sampleImage.Add(0x7C);
                sampleImage.Add(0xC2);
                sampleImage.Add(0x61);
                sampleImage.Add(0xF3);
                sampleImage.Add(0x9A);
                sampleImage.Add(0xC3);
                sampleImage.Add(0xE6);
                sampleImage.Add(0x83);
                sampleImage.Add(0xAA);
                sampleImage.Add(0xF4);
                sampleImage.Add(0xE2);
                sampleImage.Add(0x9B);
                sampleImage.Add(0xC7);
                sampleImage.Add(0x12);
                sampleImage.Add(0x43);
                sampleImage.Add(0xB5);
                sampleImage.Add(0x17);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x3C);
                sampleImage.Add(0x6E);
                sampleImage.Add(0xFC);
                sampleImage.Add(0x70);
                sampleImage.Add(0xB6);
                sampleImage.Add(0x3C);
                sampleImage.Add(0x71);
                sampleImage.Add(0x78);
                sampleImage.Add(0x2E);
                sampleImage.Add(0x2E);
                sampleImage.Add(0x81);
                sampleImage.Add(0x98);
                sampleImage.Add(0x55);
                sampleImage.Add(0xAD);
                sampleImage.Add(0x20);
                sampleImage.Add(0x91);
                sampleImage.Add(0xE6);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x25);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x20);
                sampleImage.Add(0x9A);
                sampleImage.Add(0x5D);
                sampleImage.Add(0xD3);
                sampleImage.Add(0x06);
                sampleImage.Add(0xE0);
                sampleImage.Add(0xA9);
                sampleImage.Add(0x42);
                sampleImage.Add(0x4F);
                sampleImage.Add(0xFB);
                sampleImage.Add(0xFF);
                sampleImage.Add(0xC8);
                sampleImage.Add(0xF4);
                sampleImage.Add(0x16);
                sampleImage.Add(0x39);
                sampleImage.Add(0xC7);
                sampleImage.Add(0x40);
                sampleImage.Add(0x2D);
                sampleImage.Add(0xC5);
                sampleImage.Add(0x42);
                sampleImage.Add(0x26);
                sampleImage.Add(0x53);
                sampleImage.Add(0x8D);
                sampleImage.Add(0x53);
                sampleImage.Add(0x4F);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x47);
                sampleImage.Add(0x47);
                sampleImage.Add(0xBB);
                sampleImage.Add(0xF2);
                sampleImage.Add(0x2A);
                sampleImage.Add(0xB9);
                sampleImage.Add(0xE7);
                sampleImage.Add(0x4B);
                sampleImage.Add(0x88);
                sampleImage.Add(0x10);
                sampleImage.Add(0x83);
                sampleImage.Add(0x00);
                sampleImage.Add(0x20);
                sampleImage.Add(0x8D);
                sampleImage.Add(0x12);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x00);
                sampleImage.Add(0x23);
                sampleImage.Add(0x2B);
                sampleImage.Add(0x71);
                sampleImage.Add(0xDD);
                sampleImage.Add(0x20);
                sampleImage.Add(0xB9);
                sampleImage.Add(0x0C);
                sampleImage.Add(0xA0);
                sampleImage.Add(0x21);
                sampleImage.Add(0x82);
                sampleImage.Add(0x12);
                sampleImage.Add(0x8D);
                sampleImage.Add(0xD6);
                sampleImage.Add(0x09);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x80);
                sampleImage.Add(0x94);
                sampleImage.Add(0x67);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x59);
                sampleImage.Add(0x54);
                sampleImage.Add(0x7A);
                sampleImage.Add(0xD4);
                sampleImage.Add(0xE5);
                sampleImage.Add(0x60);
                sampleImage.Add(0xC0);
                sampleImage.Add(0x0D);
                sampleImage.Add(0xF1);
                sampleImage.Add(0xED);
                sampleImage.Add(0x67);
                sampleImage.Add(0x85);
                sampleImage.Add(0xB5);
                sampleImage.Add(0xFB);
                sampleImage.Add(0x8D);
                sampleImage.Add(0xBC);
                sampleImage.Add(0xBC);
                sampleImage.Add(0x76);
                sampleImage.Add(0xD7);
                sampleImage.Add(0x39);
                sampleImage.Add(0xFB);
                sampleImage.Add(0xFA);
                sampleImage.Add(0xA3);
                sampleImage.Add(0xEA);
                sampleImage.Add(0xD4);
                sampleImage.Add(0xE5);
                sampleImage.Add(0x3A);
                sampleImage.Add(0x7B);
                sampleImage.Add(0x9F);
                sampleImage.Add(0x5F);
                sampleImage.Add(0x64);
                sampleImage.Add(0x06);
                sampleImage.Add(0x01);
                sampleImage.Add(0x61);
                sampleImage.Add(0x92);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x91);
                sampleImage.Add(0xCB);
                sampleImage.Add(0xE3);
                sampleImage.Add(0x98);
                sampleImage.Add(0x85);
                sampleImage.Add(0x16);
                sampleImage.Add(0x34);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x41);
                sampleImage.Add(0x5E);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x63);
                sampleImage.Add(0x13);
                sampleImage.Add(0xF0);
                sampleImage.Add(0x5B);
                sampleImage.Add(0xA3);
                sampleImage.Add(0x56);
                sampleImage.Add(0x7B);
                sampleImage.Add(0xD8);
                sampleImage.Add(0x18);
                sampleImage.Add(0xB9);
                sampleImage.Add(0x00);
                sampleImage.Add(0xF2);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x13);
                sampleImage.Add(0x7E);
                sampleImage.Add(0x89);
                sampleImage.Add(0xEA);
                sampleImage.Add(0x23);
                sampleImage.Add(0x04);
                sampleImage.Add(0x69);
                sampleImage.Add(0x62);
                sampleImage.Add(0xE0);
                sampleImage.Add(0x0D);
                sampleImage.Add(0x12);
                sampleImage.Add(0xD9);
                sampleImage.Add(0xDD);
                sampleImage.Add(0x17);
                sampleImage.Add(0xD3);
                sampleImage.Add(0x47);
                sampleImage.Add(0x3D);
                sampleImage.Add(0xC8);
                sampleImage.Add(0x05);
                sampleImage.Add(0x94);
                sampleImage.Add(0xA0);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x94);
                sampleImage.Add(0x3D);
                sampleImage.Add(0xF1);
                sampleImage.Add(0xAA);
                sampleImage.Add(0xFD);
                sampleImage.Add(0xE7);
                sampleImage.Add(0xEF);
                sampleImage.Add(0xDC);
                sampleImage.Add(0x12);
                sampleImage.Add(0xD1);
                sampleImage.Add(0x90);
                sampleImage.Add(0x4E);
                sampleImage.Add(0x00);
                sampleImage.Add(0x19);
                sampleImage.Add(0x57);
                sampleImage.Add(0xE9);
                sampleImage.Add(0xAF);
                sampleImage.Add(0x00);
                sampleImage.Add(0x18);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x7C);
                sampleImage.Add(0xF0);
                sampleImage.Add(0xDB);
                sampleImage.Add(0x3B);
                sampleImage.Add(0x82);
                sampleImage.Add(0xB7);
                sampleImage.Add(0x7B);
                sampleImage.Add(0x92);
                sampleImage.Add(0x4B);
                sampleImage.Add(0x84);
                sampleImage.Add(0x36);
                sampleImage.Add(0x4A);
                sampleImage.Add(0x2E);
                sampleImage.Add(0xCA);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x5A);
                sampleImage.Add(0x2E);
                sampleImage.Add(0xEA);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x8C);
                sampleImage.Add(0x77);
                sampleImage.Add(0xA4);
                sampleImage.Add(0x93);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x43);
                sampleImage.Add(0xA4);
                sampleImage.Add(0x96);
                sampleImage.Add(0x89);
                sampleImage.Add(0xBE);
                sampleImage.Add(0xB3);
                sampleImage.Add(0x84);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x1A);
                sampleImage.Add(0xA2);
                sampleImage.Add(0xEF);
                sampleImage.Add(0x09);
                sampleImage.Add(0xA8);
                sampleImage.Add(0xD9);
                sampleImage.Add(0x9E);
                sampleImage.Add(0x49);
                sampleImage.Add(0x1E);
                sampleImage.Add(0xF2);
                sampleImage.Add(0xD0);
                sampleImage.Add(0x79);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x02);
                sampleImage.Add(0xAC);
                sampleImage.Add(0x22);
                sampleImage.Add(0x57);
                sampleImage.Add(0xEE);
                sampleImage.Add(0x64);
                sampleImage.Add(0xE2);
                sampleImage.Add(0x43);
                sampleImage.Add(0xA8);
                sampleImage.Add(0x46);
                sampleImage.Add(0x25);
                sampleImage.Add(0xFC);
                sampleImage.Add(0xA0);
                sampleImage.Add(0x21);
                sampleImage.Add(0x75);
                sampleImage.Add(0x21);
                sampleImage.Add(0xAD);
                sampleImage.Add(0xF4);
                sampleImage.Add(0x65);
                sampleImage.Add(0x02);
                sampleImage.Add(0x42);
                sampleImage.Add(0x86);
                sampleImage.Add(0x74);
                sampleImage.Add(0x1F);
                sampleImage.Add(0x13);
                sampleImage.Add(0x5D);
                sampleImage.Add(0x52);
                sampleImage.Add(0x22);
                sampleImage.Add(0x0F);
                sampleImage.Add(0xFD);
                sampleImage.Add(0xB8);
                sampleImage.Add(0xD3);
                sampleImage.Add(0x69);
                sampleImage.Add(0x5C);
                sampleImage.Add(0xE5);
                sampleImage.Add(0x9F);
                sampleImage.Add(0xA8);
                sampleImage.Add(0x38);
                sampleImage.Add(0xA9);
                sampleImage.Add(0x7C);
                sampleImage.Add(0xF6);
                sampleImage.Add(0xCA);
                sampleImage.Add(0x0F);
                sampleImage.Add(0x03);
                sampleImage.Add(0x29);
                sampleImage.Add(0xC2);
                sampleImage.Add(0x38);
                sampleImage.Add(0xC0);
                sampleImage.Add(0xEE);
                sampleImage.Add(0x61);
                sampleImage.Add(0x00);
                sampleImage.Add(0x65);
                sampleImage.Add(0x7B);
                sampleImage.Add(0x13);
                sampleImage.Add(0xE6);
                sampleImage.Add(0x75);
                sampleImage.Add(0x00);
                sampleImage.Add(0x22);
                sampleImage.Add(0x82);
                sampleImage.Add(0x09);
                sampleImage.Add(0x06);
                sampleImage.Add(0xD2);
                sampleImage.Add(0x2D);
                sampleImage.Add(0x23);
                sampleImage.Add(0xA9);
                sampleImage.Add(0x38);
                sampleImage.Add(0x80);
                sampleImage.Add(0x40);
                sampleImage.Add(0xD0);
                sampleImage.Add(0xB8);
                sampleImage.Add(0x87);
                sampleImage.Add(0x57);
                sampleImage.Add(0x86);
                sampleImage.Add(0x15);
                sampleImage.Add(0x78);
                sampleImage.Add(0x74);
                sampleImage.Add(0x87);
                sampleImage.Add(0xAC);
                sampleImage.Add(0x2D);
                sampleImage.Add(0x20);
                sampleImage.Add(0x22);
                sampleImage.Add(0x84);
                sampleImage.Add(0x02);
                sampleImage.Add(0x8C);
                sampleImage.Add(0x7B);
                sampleImage.Add(0xEA);
                sampleImage.Add(0xEC);
                sampleImage.Add(0xFD);
                sampleImage.Add(0x4A);
                sampleImage.Add(0xD0);
                sampleImage.Add(0xE1);
                sampleImage.Add(0x2A);
                sampleImage.Add(0xF5);
                sampleImage.Add(0x51);
                sampleImage.Add(0x56);
                sampleImage.Add(0x9F);
                sampleImage.Add(0x53);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x34);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x0B);
                sampleImage.Add(0xCA);
                sampleImage.Add(0xB6);
                sampleImage.Add(0xDB);
                sampleImage.Add(0x0C);
                sampleImage.Add(0xA9);
                sampleImage.Add(0xF7);
                sampleImage.Add(0x95);
                sampleImage.Add(0xC8);
                sampleImage.Add(0x03);
                sampleImage.Add(0xE9);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x12);
                sampleImage.Add(0xE7);
                sampleImage.Add(0x7C);
                sampleImage.Add(0x7B);
                sampleImage.Add(0xBA);
                sampleImage.Add(0x08);
                sampleImage.Add(0x52);
                sampleImage.Add(0xE5);
                sampleImage.Add(0x83);
                sampleImage.Add(0x41);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x35);
                sampleImage.Add(0x03);
                sampleImage.Add(0x80);
                sampleImage.Add(0xC3);
                sampleImage.Add(0xA6);
                sampleImage.Add(0x0B);
                sampleImage.Add(0x10);
                sampleImage.Add(0x3B);
                sampleImage.Add(0x43);
                sampleImage.Add(0xFA);
                sampleImage.Add(0x4A);
                sampleImage.Add(0xF7);
                sampleImage.Add(0x4E);
                sampleImage.Add(0xA7);
                sampleImage.Add(0xC9);
                sampleImage.Add(0x16);
                sampleImage.Add(0x53);
                sampleImage.Add(0x03);
                sampleImage.Add(0x48);
                sampleImage.Add(0xCA);
                sampleImage.Add(0x66);
                sampleImage.Add(0x8E);
                sampleImage.Add(0xFC);
                sampleImage.Add(0x54);
                sampleImage.Add(0xE7);
                sampleImage.Add(0x34);
                sampleImage.Add(0xA5);
                sampleImage.Add(0x94);
                sampleImage.Add(0xBA);
                sampleImage.Add(0x0A);
                sampleImage.Add(0xA0);
                sampleImage.Add(0x6C);
                sampleImage.Add(0xB0);
                sampleImage.Add(0xB5);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x70);
                sampleImage.Add(0x59);
                sampleImage.Add(0xFB);
                sampleImage.Add(0xF2);
                sampleImage.Add(0xE4);
                sampleImage.Add(0x82);
                sampleImage.Add(0x07);
                sampleImage.Add(0x8F);
                sampleImage.Add(0xC4);
                sampleImage.Add(0xF2);
                sampleImage.Add(0xA4);
                sampleImage.Add(0x3D);
                sampleImage.Add(0x91);
                sampleImage.Add(0x20);
                sampleImage.Add(0x66);
                sampleImage.Add(0xE5);
                sampleImage.Add(0x37);
                sampleImage.Add(0x90);
                sampleImage.Add(0xC8);
                sampleImage.Add(0x1E);
                sampleImage.Add(0x00);
                sampleImage.Add(0xE1);
                sampleImage.Add(0x80);
                sampleImage.Add(0xC9);
                sampleImage.Add(0xBC);
                sampleImage.Add(0x08);
                sampleImage.Add(0xC0);
                sampleImage.Add(0x11);
                sampleImage.Add(0x40);
                sampleImage.Add(0x13);
                sampleImage.Add(0xA0);
                sampleImage.Add(0xB5);
                sampleImage.Add(0x88);
                sampleImage.Add(0xB1);
                sampleImage.Add(0xC1);
                sampleImage.Add(0x06);
                sampleImage.Add(0x40);
                sampleImage.Add(0x06);
                sampleImage.Add(0x40);
                sampleImage.Add(0x05);
                sampleImage.Add(0x89);
                sampleImage.Add(0x34);
                sampleImage.Add(0x4F);
                sampleImage.Add(0x7E);
                sampleImage.Add(0xF2);
                sampleImage.Add(0xDE);
                sampleImage.Add(0x49);
                sampleImage.Add(0x00);
                sampleImage.Add(0x71);
                sampleImage.Add(0x59);
                sampleImage.Add(0xE6);
                sampleImage.Add(0xA5);
                sampleImage.Add(0x6C);
                sampleImage.Add(0x4A);
                sampleImage.Add(0x40);
                sampleImage.Add(0xB2);
                sampleImage.Add(0xA6);
                sampleImage.Add(0x01);
                sampleImage.Add(0xA0);
                sampleImage.Add(0xB1);
                sampleImage.Add(0x6F);
                sampleImage.Add(0x8C);
                sampleImage.Add(0xDD);
                sampleImage.Add(0x99);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x61);
                sampleImage.Add(0xB0);
                sampleImage.Add(0x51);
                sampleImage.Add(0x00);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x10);
                sampleImage.Add(0x65);
                sampleImage.Add(0xF2);
                sampleImage.Add(0xCB);
                sampleImage.Add(0x73);
                sampleImage.Add(0x2D);
                sampleImage.Add(0xA3);
                sampleImage.Add(0xF4);
                sampleImage.Add(0x90);
                sampleImage.Add(0x55);
                sampleImage.Add(0x51);
                sampleImage.Add(0x19);
                sampleImage.Add(0x76);
                sampleImage.Add(0x22);
                sampleImage.Add(0xD1);
                sampleImage.Add(0xD3);
                sampleImage.Add(0xE3);
                sampleImage.Add(0xCF);
                sampleImage.Add(0x9E);
                sampleImage.Add(0xF8);
                sampleImage.Add(0x19);
                sampleImage.Add(0x90);
                sampleImage.Add(0x25);
                sampleImage.Add(0x72);
                sampleImage.Add(0x75);
                sampleImage.Add(0xB4);
                sampleImage.Add(0x7B);
                sampleImage.Add(0xFA);
                sampleImage.Add(0xF7);
                sampleImage.Add(0xBD);
                sampleImage.Add(0xFA);
                sampleImage.Add(0xF0);
                sampleImage.Add(0x12);
                sampleImage.Add(0xB9);
                sampleImage.Add(0x08);
                sampleImage.Add(0x00);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x48);
                sampleImage.Add(0xF4);
                sampleImage.Add(0x90);
                sampleImage.Add(0x13);
                sampleImage.Add(0x89);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x4A);
                sampleImage.Add(0xAB);
                sampleImage.Add(0x4B);
                sampleImage.Add(0xBB);
                sampleImage.Add(0xFA);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x09);
                sampleImage.Add(0x65);
                sampleImage.Add(0x05);
                sampleImage.Add(0xA4);
                sampleImage.Add(0xD4);
                sampleImage.Add(0x59);
                sampleImage.Add(0x51);
                sampleImage.Add(0xE2);
                sampleImage.Add(0x74);
                sampleImage.Add(0xDA);
                sampleImage.Add(0x4E);
                sampleImage.Add(0xFF);
                sampleImage.Add(0x73);
                sampleImage.Add(0x38);
                sampleImage.Add(0x65);
                sampleImage.Add(0x4B);
                sampleImage.Add(0xB5);
                sampleImage.Add(0x70);
                sampleImage.Add(0x8B);
                sampleImage.Add(0xA7);
                sampleImage.Add(0xD3);
                sampleImage.Add(0x46);
                sampleImage.Add(0xCC);
                sampleImage.Add(0x80);
                sampleImage.Add(0x08);
                sampleImage.Add(0x01);
                sampleImage.Add(0x7F);
                sampleImage.Add(0xCD);
                sampleImage.Add(0x56);
                sampleImage.Add(0xEB);
                sampleImage.Add(0x94);
                sampleImage.Add(0xA4);
                sampleImage.Add(0xE4);
                sampleImage.Add(0x84);
                sampleImage.Add(0x15);
                sampleImage.Add(0x44);
                sampleImage.Add(0x3C);
                sampleImage.Add(0x94);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x9D);
                sampleImage.Add(0xE9);
                sampleImage.Add(0xB4);
                sampleImage.Add(0x4C);
                sampleImage.Add(0xAE);
                sampleImage.Add(0x5B);
                sampleImage.Add(0x81);
                sampleImage.Add(0xB1);
                sampleImage.Add(0xA7);
                sampleImage.Add(0x7F);
                sampleImage.Add(0xCB);
                sampleImage.Add(0x33);
                sampleImage.Add(0xD3);
                sampleImage.Add(0x6E);
                sampleImage.Add(0x21);
                sampleImage.Add(0xF5);
                sampleImage.Add(0x88);
                sampleImage.Add(0x9D);
                sampleImage.Add(0x01);
                sampleImage.Add(0x10);
                sampleImage.Add(0x1A);
                sampleImage.Add(0x68);
                sampleImage.Add(0x8D);
                sampleImage.Add(0x3D);
                sampleImage.Add(0xD9);
                sampleImage.Add(0xDC);
                sampleImage.Add(0x3B);
                sampleImage.Add(0xF6);
                sampleImage.Add(0xCE);
                sampleImage.Add(0xE2);
                sampleImage.Add(0xD5);
                sampleImage.Add(0xC1);
                sampleImage.Add(0xB3);
                sampleImage.Add(0xE9);
                sampleImage.Add(0xB1);
                sampleImage.Add(0xD1);
                sampleImage.Add(0x6B);
                sampleImage.Add(0x00);
                sampleImage.Add(0xE0);
                sampleImage.Add(0xC4);
                sampleImage.Add(0x76);
                sampleImage.Add(0xDE);
                sampleImage.Add(0x55);
                sampleImage.Add(0x7E);
                sampleImage.Add(0x77);
                sampleImage.Add(0xE3);
                sampleImage.Add(0xF1);
                sampleImage.Add(0xE4);
                sampleImage.Add(0xEF);
                sampleImage.Add(0x43);
                sampleImage.Add(0x67);
                sampleImage.Add(0xC9);
                sampleImage.Add(0x29);
                sampleImage.Add(0xDB);
                sampleImage.Add(0x02);
                sampleImage.Add(0x22);
                sampleImage.Add(0x91);
                sampleImage.Add(0x54);
                sampleImage.Add(0x72);
                sampleImage.Add(0x21);
                sampleImage.Add(0x50);
                sampleImage.Add(0xDF);
                sampleImage.Add(0x74);
                sampleImage.Add(0xBC);
                sampleImage.Add(0xBF);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x7A);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x01);
                sampleImage.Add(0xCF);
                sampleImage.Add(0x33);
                sampleImage.Add(0xE0);
                sampleImage.Add(0x6E);
                sampleImage.Add(0xFA);
                sampleImage.Add(0x5E);
                sampleImage.Add(0xDD);
                sampleImage.Add(0x53);
                sampleImage.Add(0x11);
                sampleImage.Add(0xE1);
                sampleImage.Add(0xB7);
                sampleImage.Add(0x7F);
                sampleImage.Add(0xFD);
                sampleImage.Add(0x26);
                sampleImage.Add(0xD8);
                sampleImage.Add(0x30);
                sampleImage.Add(0x37);
                sampleImage.Add(0xDD);
                sampleImage.Add(0xA5);
                sampleImage.Add(0x85);
                sampleImage.Add(0x9F);
                sampleImage.Add(0xC9);
                sampleImage.Add(0x56);
                sampleImage.Add(0x46);
                sampleImage.Add(0x7C);
                sampleImage.Add(0xF5);
                sampleImage.Add(0x6F);
                sampleImage.Add(0xF9);
                sampleImage.Add(0x99);
                sampleImage.Add(0x00);
                sampleImage.Add(0xB0);
                sampleImage.Add(0x80);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x0C);
                sampleImage.Add(0x87);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x7B);
                sampleImage.Add(0x61);
                sampleImage.Add(0xF7);
                sampleImage.Add(0x81);
                sampleImage.Add(0x64);
                sampleImage.Add(0xC3);
                sampleImage.Add(0xDC);
                sampleImage.Add(0xB4);
                sampleImage.Add(0x17);
                sampleImage.Add(0xCE);
                sampleImage.Add(0x5C);
                sampleImage.Add(0x1C);
                sampleImage.Add(0x98);
                sampleImage.Add(0x90);
                sampleImage.Add(0x15);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x32);
                sampleImage.Add(0x36);
                sampleImage.Add(0xD8);
                sampleImage.Add(0x33);
                sampleImage.Add(0x3B);
                sampleImage.Add(0xA9);
                sampleImage.Add(0x63);
                sampleImage.Add(0x8B);
                sampleImage.Add(0x73);
                sampleImage.Add(0xBA);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x5D);
                sampleImage.Add(0x48);
                sampleImage.Add(0xD6);
                sampleImage.Add(0xBD);
                sampleImage.Add(0x4B);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x42);
                sampleImage.Add(0x04);
                sampleImage.Add(0x9B);
                sampleImage.Add(0x4D);
                sampleImage.Add(0x3E);
                sampleImage.Add(0x64);
                sampleImage.Add(0x46);
                sampleImage.Add(0x69);
                sampleImage.Add(0x28);
                sampleImage.Add(0x11);
                sampleImage.Add(0x68);
                sampleImage.Add(0x61);
                sampleImage.Add(0x08);
                sampleImage.Add(0x08);
                sampleImage.Add(0x23);
                sampleImage.Add(0xC1);
                sampleImage.Add(0xB0);
                sampleImage.Add(0xDB);
                sampleImage.Add(0x1F);
                sampleImage.Add(0xAE);
                sampleImage.Add(0x96);
                sampleImage.Add(0x0C);
                sampleImage.Add(0x29);
                sampleImage.Add(0xBF);
                sampleImage.Add(0x5F);
                sampleImage.Add(0x19);
                sampleImage.Add(0xB1);
                sampleImage.Add(0x0A);
                sampleImage.Add(0x0E);
                sampleImage.Add(0x4F);
                sampleImage.Add(0x39);
                sampleImage.Add(0x6D);
                sampleImage.Add(0x26);
                sampleImage.Add(0x00);
                sampleImage.Add(0x69);
                sampleImage.Add(0xA5);
                sampleImage.Add(0xD1);
                sampleImage.Add(0x17);
                sampleImage.Add(0xAE);
                sampleImage.Add(0x31);
                sampleImage.Add(0xBD);
                sampleImage.Add(0xE1);
                sampleImage.Add(0x88);
                sampleImage.Add(0x5B);
                sampleImage.Add(0x04);
                sampleImage.Add(0x1F);
                sampleImage.Add(0x15);
                sampleImage.Add(0x8D);
                sampleImage.Add(0xDB);
                sampleImage.Add(0xAC);
                sampleImage.Add(0x33);
                sampleImage.Add(0x2A);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x4C);
                sampleImage.Add(0x94);
                sampleImage.Add(0xFB);
                sampleImage.Add(0x50);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x69);
                sampleImage.Add(0xEE);
                sampleImage.Add(0xE1);
                sampleImage.Add(0x3F);
                sampleImage.Add(0x30);
                sampleImage.Add(0x63);
                sampleImage.Add(0x03);
                sampleImage.Add(0x1C);
                sampleImage.Add(0xE9);
                sampleImage.Add(0x9C);
                sampleImage.Add(0x69);
                sampleImage.Add(0xD6);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x00);
                sampleImage.Add(0x49);
                sampleImage.Add(0x45);
                sampleImage.Add(0x4E);
                sampleImage.Add(0x44);
                sampleImage.Add(0xAE);
                sampleImage.Add(0x42);
                sampleImage.Add(0x60);
                sampleImage.Add(0x82);

                return new MemoryStream(sampleImage.ToArray());
            }

            public static List<DeviceRawDataV1> BuildSampleDeviceRawDataList(string deviceSerialNumber, string remoteReadingId, IMdmContext context)
            {
                var items = new List<DeviceRawDataV1>();
                DateTime dNow = DateTime.Now;

                items.Add(new DeviceRawDataV1()
                {
                    AcquisitionDate = DateTime.Now.AddHours(-5),
                    Id = "RequestId1",
                    DeviceSerialNumber = deviceSerialNumber,
                    RemoteReadingId = remoteReadingId,
                    Kind = MdmDeviceRawDataKind.FirmwareVersion,
                    RawValue = "3.0.1 - 3.0.4",
                    DeviceCommunicationDate = DateTime.Now,
                });

                items.Add(new DeviceRawDataV1()
                {
                    AcquisitionDate = DateTime.Now.AddHours(-4),
                    Id = "RequestId2",
                    DeviceSerialNumber = deviceSerialNumber,
                    RemoteReadingId = remoteReadingId,
                    Kind = MdmDeviceRawDataKind.ClockMisalignment,
                    RawValue = "22",
                    CustomInfo = new CustomDeviceRawDataInfoV1() { UnitOfMeasurement = "h" },
                });

                items.Add(new DeviceRawDataV1()
                {
                    AcquisitionDate = DateTime.Now.AddHours(-3),
                    Id = "RequestId3",
                    DeviceSerialNumber = deviceSerialNumber,
                    RemoteReadingId = remoteReadingId,
                    Kind = MdmDeviceRawDataKind.Custom,
                    RawValue = "Custom value",

                    CustomInfo = new CustomDeviceRawDataInfoV1() { Code = "C_CINFO", Category = MdmDeviceDataCategory.DeviceInfo, StorageKind = MdmDeviceDataStorageKind.History, UnitOfMeasurement = "cum" },
                });

                return items;
            }

            public static List<DeviceRawDataV1> BuildSampleDeviceRawDataList(MMU mmu, int nDataRecords, int nDataKinds, DateTime lastAcquisitionDate, int timeGapMinutes = 5)
            {
                var items = new List<DeviceRawDataV1>();

                for (int nData = 0; nData < nDataRecords; nData++)
                {
                    items.Add(new DeviceRawDataV1()
                    {
                        AcquisitionDate = lastAcquisitionDate.AddMinutes(-timeGapMinutes * (nData + 1)),
                        Id = $"RequestId{nData}",
                        DeviceSerialNumber = mmu.CODMSE,
                        RemoteReadingId = mmu.IDTLT,
                        Kind = (MdmDeviceRawDataKind)((nData / nDataKinds) % 22 + 1),
                        RawValue = $"{nData}",
                        DeviceCommunicationDate = lastAcquisitionDate.AddMinutes(-nData * 2)
                    });
                }

                return items;
            }

            public static List<DeviceCommunicationSessionStatisticsRawDataV1> BuildSampleDeviceCommunicationSessionRawDataList(IMdmContext context)
            {
                var items = new List<DeviceCommunicationSessionStatisticsRawDataV1>();
                DateTime dNow = DateTime.Now;

                items.Add(new DeviceCommunicationSessionStatisticsRawDataV1()
                {
                    Source = "SMGR034014021276",
                    Date = DateTime.Now.AddMinutes(-95),
                    Mode = MdmDeviceCommunicationMode.Async,
                    Result = MdmDeviceCommunicationResult.Success,
                    LastHesStrategyStep = HesStrategyStepKind.Logout,
                });

                items.Add(new DeviceCommunicationSessionStatisticsRawDataV1()
                {
                    Source = "SLB761MA96125002",
                    Date = DateTime.Now.AddMinutes(-84),
                    Mode = MdmDeviceCommunicationMode.Primary,
                    //Result = MdmDeviceCommunicationResult.Success, // No value in order to generate error
                    DurationSecs = 52,
                    ReceivedPacketsCount = 0,
                    SentPacketsCount = 2,
                    ReceivedBytesCount = 0,
                    SentBytesCount = 24,
                });

                items.Add(new DeviceCommunicationSessionStatisticsRawDataV1()
                {
                    Source = "35738998",
                    Date = DateTime.Now.AddMinutes(-56),
                    Mode = MdmDeviceCommunicationMode.Primary,
                    Result = MdmDeviceCommunicationResult.Success,
                    LastHesStrategyStep = HesStrategyStepKind.Logout,
                    DurationSecs = 74,
                    ReceivedPacketsCount = 39,
                    SentPacketsCount = 19,
                    ReceivedBytesCount = 25503,
                    SentBytesCount = 170,
                });

                return items;
            }

            public static WebWorkForceOrderRequestV1 BuildSampleWebWorkForceOrderRequestV1(IMdmContext context, string idn = SampleORM.SampleIDN, string opeWfm = SampleORM.SampleKOP, MdmServiceKind service = MdmServiceKind.Electric, string code = null, WorkOrderContentV1 content = null, string deviceSerialNumber = SampleORM.SampleCODMSE, string supplyPointCode = SampleORM.SampleCODUTE, MdmWorkForceOrderCreationStrategy creationStrategy = MdmWorkForceOrderCreationStrategy.Default)
            {
                var request = new WebWorkForceOrderRequestV1
                {
                    Code = code,
                    CompanyId = new SINFOKEY { IDN = idn }.GetId(context.Encryptor),
                    Content = content,
                    CreationStrategy = creationStrategy,
                    DeviceSerialNumber = deviceSerialNumber,
                    SupplyPointCode = supplyPointCode,
                    Service = service,
                    WorkForceOperatorId = new OPEKEY { IDN = idn, KOP = opeWfm }.GetId(context.Encryptor),
                };

                return request;
            }

            public static InternalHesPluginV1 BuildSampleInternalHesPluginV1(IMdmContext context, string idn = SampleORM.SampleIDN, MdmHesPluginKind kind = MdmHesPluginKind.Terranova, bool isPrimary = false)
            {
                var hesPlugin = new InternalHesPluginV1
                {
                    CompanyInternalId = idn,
                    CompanyId = new SINFOKEY { IDN = idn }.GetId(context.Encryptor),
                    IsPrimary = isPrimary,
                    Description = "Sample Hes plugin",
                    Kind = kind,
                    PrimaryAddress = "Primary address",
                };

                return hesPlugin;
            }

            public static HesPluginV1 BuildSampleHesPluginV1(IMdmContext context, MdmHesPluginKind pluginKind, string id, string description, InternalHesPluginV1CustomParameters internalCustomParameters = null, string primaryAddress = null, string primaryAddressFeatures = null, string secondaryAddress = null, string secondaryAddressFeatures = null, string deviceSecurityKeysAddress = null, byte[] clientCertificateRawContent = null, string clientCertificatePassword = null, byte[] serviceCertificateRawContent = null, string serviceCertificatePassword = null, IEnumerable<string> hesProtocolCodesEnabled = null)
            {
                HesPluginV1 hesPlugin = new HesPluginV1()
                {
                    Kind = pluginKind.Wrap(context),
                    Id = id,
                    Description = !description.IsNullOrEmpty() ? description : "fake_Description",
                    PrimaryAddress = primaryAddress,
                    PrimaryAddressFeatures = primaryAddressFeatures,
                    SecondaryAddress = secondaryAddress,
                    SecondaryAddressFeatures = secondaryAddressFeatures,
                    DeviceSecurityKeysAddress = deviceSecurityKeysAddress,
                    ClientCertificateRawContent = clientCertificateRawContent,
                    ClientCertificatePassword = clientCertificatePassword,
                    ServiceCertificateRawContent = serviceCertificateRawContent,
                    ServiceCertificatePassword = serviceCertificatePassword,
                    HesProtocolCodesEnabled = hesProtocolCodesEnabled,
                    SecurityImplementationKind = internalCustomParameters?.SecurityImplementationKind.Wrap(context),
                    ConnectionFactory = internalCustomParameters?.ConnectionFactory,
                    AccessTokenUrl = internalCustomParameters?.TokenServiceInfo?.Url,
                    AccessTokenUserId = internalCustomParameters?.TokenServiceInfo?.UserId,
                    MasterfilesTriggerAlignmentMode = internalCustomParameters?.MasterfilesTriggerAlignmentMode.Wrap(context),
                    ClientCertificateDnsIdentity = internalCustomParameters?.ClientCertificateDnsIdentity,
                    ServiceCertificateDnsIdentity = internalCustomParameters?.ServiceCertificateDnsIdentity,
                    WSUrl = internalCustomParameters?.WSUrl,
                    WSServerFeatures = internalCustomParameters?.WSServerFeatures,
                };

                return hesPlugin;
            }

            public static HesPluginCompanySettingsV1 BuildSampleHesPluginCompanySettingsV1(CompanyV1 company, bool IsPrimaryHesPluginEnabled, HesPluginV1 primaryHesPlugin, bool IsSecondaryHesPluginEnabled, HesPluginV1 secondaryHesPlugin)
            {
                var hesPluginCompanySettings = new HesPluginCompanySettingsV1()
                {
                    Company = company,
                    IsPrimaryHesPluginEnabled = IsPrimaryHesPluginEnabled,
                    PrimaryHesPlugin = primaryHesPlugin,
                    IsSecondaryHesPluginEnabled = IsSecondaryHesPluginEnabled,
                    SecondaryHesPlugin = secondaryHesPlugin,
                };

                return hesPluginCompanySettings;
            }

            public static InternalHesPluginV1CustomParameters BuildSampleInternalHesPluginV1CustomParametersFakeForEnelTest(MdmHesMeterKeyClientSecurityImplementationKind securityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken, string connectionFactory = "fake_testConnectionFactory", string url = "fake_AccessTokenUrl", string userId = "fake_AccessTokenUserId", MdmHesMasterfilesTriggerAlignmentMode masterfilesTriggerAlignmentMode = MdmHesMasterfilesTriggerAlignmentMode.Process, string clientCertificateDnsIdentity = "fake_ClientCertificateDnsIdentity", string serviceCertificateDnsIdentity = "fake_ServiceCertificateDnsIdentity", string endUserDeviceConfigurationUrl = "fake_EndUserDeviceConfigurationUrl", string wsServerFeatures = "fake_WSServerFeatures")
            {
                var tokenServiceInfo = new InternalHesPluginV1TokenServiceInfo()
                {
                    Url = url,
                    UserId = userId,
                };
                var internalCustomParameters = BuildSampleInternalHesPluginV1CustomParametersV1(securityImplementationKind, tokenServiceInfo, connectionFactory, masterfilesTriggerAlignmentMode, clientCertificateDnsIdentity, serviceCertificateDnsIdentity, endUserDeviceConfigurationUrl, wsServerFeatures);
                return internalCustomParameters;
            }

            public static InternalHesPluginV1CustomParameters BuildSampleInternalHesPluginV1CustomParametersV1(MdmHesMeterKeyClientSecurityImplementationKind securityImplementationKind = MdmHesMeterKeyClientSecurityImplementationKind.None, InternalHesPluginV1TokenServiceInfo tokenServiceInfo = null, string connectionFactory = null, MdmHesMasterfilesTriggerAlignmentMode? masterfilesTriggerAlignmentMode = null, string clientCertificateDnsIdentity = null, string serviceCertificateDnsIdentity = null, string endUserDeviceConfigurationUrl = null, string wsServerFeatures = null)
            {
                var internalCustomParameters = new InternalHesPluginV1CustomParameters()
                {
                    SecurityImplementationKind = securityImplementationKind,
                    ConnectionFactory = connectionFactory,
                    TokenServiceInfo = tokenServiceInfo,
                    MasterfilesTriggerAlignmentMode = masterfilesTriggerAlignmentMode,
                    ClientCertificateDnsIdentity = clientCertificateDnsIdentity,
                    ServiceCertificateDnsIdentity = serviceCertificateDnsIdentity,
                    WSUrl = endUserDeviceConfigurationUrl,
                    WSServerFeatures = wsServerFeatures
                };

                return internalCustomParameters;
            }





            public static WebStandAloneCommandRequestV1 BuildWebStandAloneCommandRequest(string companyId, string commandCode, ICommandContent content, TrnDtoSettings dtoSettings, string targetExternalId = null, string supplyPointCode = null, MdmServiceKind service = MdmServiceKind.Electric)
            {
                return new WebStandAloneCommandRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    Code = commandCode,
                    TargetExternalId = targetExternalId.IfNullOrEmpty(() => SampleORM.SampleTID),
                    SupplyPointCode = supplyPointCode,
                    CompanyId = companyId,
                    StartDate = DateTime.Now,
                    Service = service,
                    DueDate = DateTime.Now.AddDays(3),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = MdmErpCode.Tamm,
                    Content = new StandAloneCommandContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content != null ? content.SerializeAsJson(dtoSettings.Json) : null,
                    }
                };
            }

            public static StandAloneCommandRequestV1 BuildErpStandAloneCommandRequest(string companyExternalId, string commandCode, ICommandContent content, TrnDtoSettings dtoSettings, string targetExternalId = null, string supplyPointCode = null, string erpCode = MdmErpCode.TerranovaWorkForce)
            {
                return new StandAloneCommandRequestV1()
                {
                    RequestId = SampleGuid1.ToString(),
                    Code = commandCode,
                    TargetExternalId = targetExternalId.IfNullOrEmpty(() => SampleORM.SampleTID),
                    SupplyPointCode = supplyPointCode,
                    ExternalCompanyCode = companyExternalId,
                    CreationStrategy = MdmStandAloneCommandCreationStrategy.RetrieveExistingIfAlreadyCreated,
                    ExternalId = "ID PRATICA ERP",
                    StartDate = DateTime.Now,
                    Service = MdmServiceKind.Electric,
                    DueDate = DateTime.Now.AddDays(15),
                    OperatorDescription = SampleDto.SampleFirstName,
                    ErpCode = erpCode,
                    Content = new StandAloneCommandContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content != null ? content.SerializeAsJson(dtoSettings.Json) : null,
                    }
                };
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddSubstationToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddSubstationToHesElectricCommandContentV1()
                {
                    GeographicalAreaCode = "GEOCODE",
                    HouseNumber = "HOUSENUM",
                    Location = "LOCATION",
                    Street = "STREET",
                    SubstationCode = "SUBCODE",
                    SubstationDescription = "SUBDESCR",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddSubstationToHes, content, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateSubstationToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new UpdateSubstationToHesElectricCommandContentV1()
                {
                    GeographicalAreaCode = "GEOCODE",
                    HouseNumber = "HOUSENUM",
                    Location = "LOCATION",
                    Street = "STREET",
                    SubstationCode = "SUBCODE",
                    SubstationDescription = "SUBDESCR",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateSubstationToHes, content, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveSubstationFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveSubstationFromHes, null, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddTransformerToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddTransformerToHesElectricCommandContentV1()
                {
                    SubstationExternalId = "SUBID",
                    TransformerCode = "TRCODE",
                    TransformerTechnology = "ST",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddTransformerToHes, content, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveTransformerFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveTransformerFromHes, null, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddSupplyPointToTransformerLinkToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddSupplyPointToTransformerLinkToHesElectricCommandContentV1()
                {
                    Feeder = "Feeder",
                    NetworkConnectionPoint = "NetworkConnectionPoint",
                    XCoordinate = "XCoordinate",
                    YCoordinate = "YCoordinate",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddSupplyPointToTransformerLinkToHes, content, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveSupplyPointToTransformerLinkFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, null, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddLineToTransformerLinkToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddLineToTransformerLinkToHesElectricCommandContentV1()
                {
                    TransformerCode = "TRCODE",
                    LineCode = "LNCODE",
                    TransformerExternalId = "TRFEXT0001",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddLineToTransformerLinkToHes, content, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveLineToTransformerLinkFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new RemoveLineToTransformerLinkFromHesElectricCommandContentV1()
                {
                    LineCode = "LNCODE",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveLineToTransformerLinkFromHes, content, dtoSettings);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleInterruptionsReadingWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new InterruptionsReadingElectricCommandContentV1()
                {
                    Period = MdmInterruptionsReadingPeriod.Current,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.InterruptionsReading, content, dtoSettings, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE);
            }

            public static StandAloneCommandRequestV1 BuildSampleInterruptionsReadingTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new InterruptionsReadingElectricCommandContentV1()
                {
                    Period = MdmInterruptionsReadingPeriod.Current, //scelta periodo di riferimento: Current->Corrent, Previous->Precedente , è obbligatorio
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.InterruptionsReading, content, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static StandAloneCommandRequestV1 BuildSampleVoltageVariationTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new VoltageVariationsReadingElectricCommandContentV1()
                {
                    Period = MdmVoltageVariationsReadingPeriod.Current, //scelta periodo di riferimento: Current->Corrent, Previous->Precedente , è obbligatorio
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.VoltageVariationsReading, content, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static StandAloneCommandRequestV1 BuildSampleAddTransformerToHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new AddTransformerToHesElectricCommandContentV1()
                {
                    SubstationExternalId = "SUBID", //Identificativo della cabina , obbligatorio
                    TransformerCode = "TRCODE", //Codice del trasformatore, obbligatorio
                    TransformerTechnology = "ST", //Tecnologia, opzionale, se non la conoscete non inseritela
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.AddTransformerToHes, content, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleRemoveTransformerFromHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.RemoveTransformerFromHes, null, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleAddSubstationToHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new AddSubstationToHesElectricCommandContentV1()
                {
                    GeographicalAreaCode = "GEOCODE",
                    HouseNumber = "HOUSENUM",
                    Location = "LOCATION",
                    Street = "STREET",
                    SubstationCode = "SUBCODE",
                    SubstationDescription = "SUBDESCR",
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.AddSubstationToHes, content, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleUpdateSubstationToHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new UpdateSubstationToHesElectricCommandContentV1()
                {
                    GeographicalAreaCode = "GEOCODE", //Codice area geografica, opzionale
                    HouseNumber = "HOUSENUM", //Numero civico, opzionale
                    Location = "LOCATION", //località (città), opzionale
                    Street = "STREET", //via, opzionale
                    SubstationCode = "SUBCODE", //codice cabina, obbligatorio
                    SubstationDescription = "SUBDESCR", //descrizione cabina, opzionale
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.UpdateSubstationToHes, content, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleRemoveSubstationFromHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.RemoveSubstationFromHes, null, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleAddSupplyPointToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new AddSupplyPointToTransformerLinkToHesElectricCommandContentV1()
                {
                    Feeder = "Feeder", //Alimentatore, opzionale
                    NetworkConnectionPoint = "NetworkConnectionPoint", //opzionale
                    XCoordinate = "XCoordinate",//Coordinata X (posizione), opzionale
                    YCoordinate = "YCoordinate",//Coordinata Y (posizione), opzionale
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.AddSupplyPointToTransformerLinkToHes, content, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static StandAloneCommandRequestV1 BuildSampleRemoveSupplyPointToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes, null, dtoSettings, SampleORM.SampleTID, SampleORM.SampleCODUTE);
            }

            public static StandAloneCommandRequestV1 BuildSampleAddLineToTransformerLinkToHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new AddLineToTransformerLinkToHesElectricCommandContentV1()
                {
                    LineCode = "LNCODE",
                    TransformerCode = "TRCODE",
                    TransformerExternalId = "TREXTID"
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.AddLineToTransformerLinkToHes, content, dtoSettings, SampleORM.SampleTID);
            }

            public static StandAloneCommandRequestV1 BuildSampleRemoveLineToTransformerLinkFromHesTerranovaWorkForceStandAloneCommandRequest(string idnExt, TrnDtoSettings dtoSettings)
            {
                var content = new RemoveLineToTransformerLinkFromHesElectricCommandContentV1()
                {
                    LineCode = "LNCODE",
                };

                return BuildErpStandAloneCommandRequest(idnExt, MdmCommandCode.RemoveLineToTransformerLinkFromHes, content, dtoSettings, SampleORM.SampleTID);
            }

            public static WebDeviceCommunicationPeriodInfoV1 BuildSampleWebDeviceCommunicationPeriodInfoV1(string hesDeviceCode, string supplyPointCode, string SerialNumber, DateTime date, IMdmUnitOfWork uow)
            {
                SINFOKEY sinfoKey = new SINFOKEY() { IDN = SampleORM.SampleIDN };

                return new WebDeviceCommunicationPeriodInfoV1()
                {
                    Company = new CompanyMainInfoV1()
                    {
                        Id = sinfoKey.GetId(uow.Context.Encryptor),
                        Description = "Device communication period info"
                    },

                    DailyInformations = new List<WebDailyDeviceCommunicationReducedInfoV1>() {
                             new WebDailyDeviceCommunicationReducedInfoV1()
                            {
                                Id = "000543",
                                CommunicationsCount = 5,
                                Date = date,
                                ExpectedCommunicationsCount = 4,
                                IsDeviceInstalled = true,
                                Outcome = MdmDailyDeviceCommunicationOutcome.AllCompletedSuccessfully.Wrap(uow.Context)
                            },
                             new WebDailyDeviceCommunicationReducedInfoV1()
                            {
                                Id = "000654",
                                CommunicationsCount = 3,
                                Date = date.AddDays(-1),
                                ExpectedCommunicationsCount = 6,
                                IsDeviceInstalled = true,
                                Outcome = MdmDailyDeviceCommunicationOutcome.NoCommunications.Wrap(uow.Context)
                            },
                              new WebDailyDeviceCommunicationReducedInfoV1()
                            {
                                Id = "000765",
                                CommunicationsCount = 1,
                                Date = date.AddDays(-2),
                                ExpectedCommunicationsCount = 5,
                                IsDeviceInstalled = true,
                                Outcome = MdmDailyDeviceCommunicationOutcome.AllFailed.Wrap(uow.Context)
                            }
                    },

                    Device = new WebDeviceReducedV1()
                    {
                        FurtherInfo = new DeviceFurtherInfoV1()
                        {
                            ElectricMeterCategory = MdmMeterCategoryForElectricServiceKind.Enel2G.Wrap(uow.Context)
                        },
                        HesProtocol = new DeviceHesProtocolV1()
                        {
                            Code = hesDeviceCode,
                            Description = $"Device Hes Protocol code: {hesDeviceCode}"
                        },
                        Id = "123456",
                        RemoteReadingId = "000456",
                        SerialNumber = SerialNumber
                    },

                    SupplyPoint = new WebSupplyPointReducedV1()
                    {
                        Code = supplyPointCode,
                        FurtherInfo = new SupplyPointFurtherInfoV1()
                        {
                            PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricChargingStation.Wrap(uow.Context)
                        },
                        Id = SampleORM.SampleCODUTE,
                        MasterCode = SampleORM.SampleCODUTE
                    },

                    PeriodFrom = DateTime.Now.AddDays(-2),
                    PeriodTo = DateTime.Now
                };
            }

            public static WebStandAloneCommandRequestV1 BuildSampleClockSynchronizationWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.ClockSynchronization, null, dtoSettings, SampleORM.SampleTID);
            }

            public static WebStandAloneCommandRequestV1 BuildSamplePartialLoadProfileRecoveryWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.PartialLoadProfileRecovery, null, dtoSettings, SampleORM.SampleTID);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleOutboundCallWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.OutboundCall, null, dtoSettings, SampleORM.SampleTID);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddSupplyPointToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, string supplyPointGroup = "0001")
            {
                var content = new AddSupplyPointToHesCommandContentV1()
                {
                    LineExternalId = "LineExtId",
                    SupplyPointGroup = supplyPointGroup,
                    PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                    PositionAddress = "Address",
                    PositionMunicipality = "municipality",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddSupplyPointToHes, content, dtoSettings, SampleORM.SampleCODUTE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateSupplyPointToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, string supplyPointGroup = "0001")
            {
                var content = new UpdateSupplyPointToHesCommandContentV1()
                {
                    LineExternalId = "LineExtId",
                    SupplyPointGroup = supplyPointGroup,
                    PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                    PositionAddress = "Address",
                    PositionMunicipality = "municipality",
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateSupplyPointToHes, content, dtoSettings, SampleORM.SampleCODUTE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveSupplyPointFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, string supplyPointGroup = "0001")
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveSupplyPointFromHes, null, dtoSettings, SampleORM.SampleCODUTE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddDeviceToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddDeviceToHesCommandContentV1()
                {
                    DeviceStatusKind = MdmDeviceStatusKind.Available,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddDeviceToHes, content, dtoSettings, SampleORM.SampleCODMSE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateDeviceToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new UpdateDeviceToHesCommandContentV1()
                {
                    DeviceStatusKind = MdmDeviceStatusKind.Available,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateDeviceToHes, content, dtoSettings, SampleORM.SampleCODMSE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveDeviceFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveDeviceFromHes, null, dtoSettings, SampleORM.SampleCODMSE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, DateTime? removalDate = null)
            {
                var content = new AddDeviceToSupplyPointLinkToHesCommandContentV1()
                {
                    InstallationDate = DateTime.Now,
                    RemovalDate = removalDate,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddDeviceToSupplyPointLinkToHes, content, dtoSettings, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateDeviceToSupplyPointLinkToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, DateTime? removalDate = null)
            {
                var content = new UpdateDeviceToSupplyPointLinkToHesCommandContentV1()
                {
                    InstallationDate = DateTime.Now,
                    RemovalDate = removalDate,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes, content, dtoSettings, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveDeviceToSupplyPointLinkFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings, DateTime? removalDate = null)
            {
                var content = new RemoveDeviceToSupplyPointLinkFromHesCommandContentV1()
                {
                    RemovalDate = removalDate ?? DateTime.Now,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes, content, dtoSettings, SampleORM.SampleCODMSE, SampleORM.SampleCODUTE);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddOperationalUnitToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddOperationalUnitToHesCommandContentV1()
                {
                    Description = "Description",
                    Kind = MdmOperationalUnitKind.External,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddOperationalUnitToHes, content, dtoSettings, null, null, MdmServiceKind.All);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateOperationalUnitToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new UpdateOperationalUnitToHesCommandContentV1()
                {
                    Description = "Description",
                    Kind = MdmOperationalUnitKind.External,
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateOperationalUnitToHes, content, dtoSettings, null, null, MdmServiceKind.All);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveOperationalUnitFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveOperationalUnitFromHes, null, dtoSettings, null, null, MdmServiceKind.All);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleAddWorkForceOperatorToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new AddWorkForceOperatorToHesCommandContentV1()
                {
                    Description = "Description",
                    Email = "email@email.it",
                    OperationalUnitExternalId = new List<string>() { "0000001" },
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.AddWorkForceOperatorToHes, content, dtoSettings, null, null, MdmServiceKind.All);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleUpdateWorkForceOperatorToHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                var content = new UpdateWorkForceOperatorToHesCommandContentV1()
                {
                    Description = "Description",
                    Email = null, // "email@email.it",
                    OperationalUnitExternalId = new List<string>() { "0000001" },
                };

                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.UpdateWorkForceOperatorToHes, content, dtoSettings, null, null, MdmServiceKind.All);
            }

            public static WebStandAloneCommandRequestV1 BuildSampleRemoveWorkForceOperatorFromHesWebStandAloneCommandRequest(string companyId, TrnDtoSettings dtoSettings)
            {
                return BuildWebStandAloneCommandRequest(companyId, MdmCommandCode.RemoveWorkForceOperatorFromHes, null, dtoSettings, null, null, MdmServiceKind.All);
            }
        }
        
        public static MSE Create(MSE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into MSE (IDN, KSE, KS, CODMSE, TYP, FMS, MOM, MAM, CLM, POI, POM, NCM, NDM, PRT, IDTLT, TEL, OPE, PIN, PUK, KTM, UPS, UPD)
                    values (@IDN, @KSE, @KS, @CODMSE, @TYP, @FMS, @MOM, @MAM, @CLM, @POI, @POM, @NCM, @NDM, @PRT, @IDTLT, @TEL, @OPE, @PIN, @PUK, @KTM, @UPS, @UPD)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }
        public static UTE Create(UTE item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    @"insert into UTE (IDN, KUT, KS, CODUTE, KPP, DTON, DTOF, IND, NCN, NCA, NSC, NPI, NIN, POSX, POSY, POSZ, TGPS, XMB, UBM, FAC, NTE, KCOM, KST, UPS, UPD, KUTP)
                    values (@IDN, @KUT, @KS, @CODUTE, @KPP, @DTON, @DTOF, @IND, @NCN, @NCA, @NSC, @NPI, @NIN, @POSX, @POSY, @POSZ, @TGPS, @XMB, @UBM, @FAC, @NTE, @KCOM, @KST, @UPS, @UPD, @KUTP)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }
    }
}