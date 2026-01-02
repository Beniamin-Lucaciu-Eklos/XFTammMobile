using EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static DefaultWorkOrderCommandSettingsV1 BuildSampleDefaultWorkOrderCommandSettings()
        {
            Func<DateTime> buildDefaultBillingStartDate = () =>
            {
                DateTime today = DateTime.Today;
                return new DateTime(today.Year, today.Month, 1);

            };
            var woCmdSettings = new DefaultWorkOrderCommandSettingsV1();

            woCmdSettings.CompanyCode = "edyna";
            woCmdSettings.GeographicalAreaCode = "21008OLT";
            woCmdSettings.BidirectionalSupplyTariffCode = "EDYB3FM";
            woCmdSettings.UnidirectionalSupplyTariffCode = "EDYM3FM";
            woCmdSettings.CalendarCode = "it_cal";
            woCmdSettings.PegiCode = "ND";
            woCmdSettings.MonoPhaseDeviceEngagedPower = 10000;
            woCmdSettings.MonoPhaseDeviceAvailablePower = 11000;
            woCmdSettings.BidirectionalSupply = true;
            woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
            woCmdSettings.DeviceDisplayCode = "EDY2GB_1";
            woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
            woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
            woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
            woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
            woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
            woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
            woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
            woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
            woCmdSettings.DeviceDisplayTraderDescription = "No Name";
            woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
            woCmdSettings.DisconnectableSupply = true;
            woCmdSettings.LoadProfileSamplingFrequency = 15;
            woCmdSettings.PrimaryElementRatioTransformer = 125;
            woCmdSettings.SecondaryElementRatioTransformer = 5;
            woCmdSettings.ReadingDay = 31;
            woCmdSettings.ReadingMonth = 1;
            woCmdSettings.ReadingRecurrence = 1;
            woCmdSettings.ReductionFactor = 100;
            woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
            woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
            woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
            woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
            woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
            woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
            woCmdSettings.Tsen = 1;
            woCmdSettings.EnabledCategoriesForCompanyCode = Enum.GetValues(typeof(MdmCommandCategory)).Cast<MdmCommandCategory>().ToList();
            woCmdSettings.BillingPeriodicity = 1;

            return woCmdSettings;
        }

        public static partial class WorkOrders
        {
            public static WorkOrderRequestV1Builder Request(TrnDtoSettings dtoSettings) => new WorkOrderRequestV1Builder(dtoSettings);

            public static WorkOrderRequestV1Builder Request(MdmServiceKind service, string supplyPointCode, string serialNumber, TrnDtoSettings dtoSettings)
            {
                return new WorkOrderRequestV1Builder(service, supplyPointCode, serialNumber, dtoSettings);
            }

            public static WfmWorkOrderRequestV1Builder WfmRequest(MdmServiceKind service, string supplyPointCode, string serialNumber, string externalCompanyCode, TrnDtoSettings dtoSettings)
            {
                return new WfmWorkOrderRequestV1Builder(service, supplyPointCode, serialNumber, externalCompanyCode, dtoSettings);
            }

            public static WebWorkOrderRequestV1Builder WebRequest(MdmServiceKind service, string supplyPointId, string supplyPointCode, string deviceId, string serialNumber, TrnDtoSettings dtoSettings)
            {
                return new WebWorkOrderRequestV1Builder(service, supplyPointId, supplyPointCode, deviceId, serialNumber, dtoSettings);
            }


            public static WorkForceOrderInfoV1 BuildSampleWorkForceOrderInfo()
            {
                return new WorkForceOrderInfoV1
                {
                    AppointmentDate = DateTime.Today,
                    CustomerDescription = "Mario Rossi",
                    CustomerPhoneNumber = "3334455666",
                    Notes = "Note per l'attività in campo",
                    OperationalUnitExternalId = "ZZZZ111",
                    OperatorExternalId = "ZZZZ333",
                    PositionAddress = "Via xxxx 1",
                    PositionMunicipality = "Grosseto",
                };
            }
        }

        public static UnplannedWorkOrderRequestV1 BuildSampleUnplannedWorkOrderRequestV1(string code, MdmHesPluginKind hesPlugin,string installedDeviceSerialNumber, string removedDeviceSerialNumber, string installedMeterCode = MdmElectricMeterCode.GEMIS, string supplyPointCode = SampleORM.SampleCODUTE, string companyCode = SampleORM.SampleIDN)
        {
            var request = new UnplannedWorkOrderRequestV1
            {
                Code = code,
                RequestId = Guid.NewGuid().ToString(),
                SupplyPointCode = supplyPointCode,
                Service = MdmServiceKind.Electric,
                ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                HesPlugin = hesPlugin,
                ExternalId = Guid.NewGuid().ToString(),
                WorkForceExecutionInfo = new WorkForceExecutionInfoV1()
                {
                    AppointmentDate = DateTime.Now,
                    CustomerAttending = false,
                    OperationalUnitExternalId = "123",
                    OperatorExternalId = "OPEEXTID",
                    OperatorNotes = "Ope notes",
                    PositionAddress = "Address",
                    PositionMunicipality = "Municipality",
                },
                ExternalCompanyCode = companyCode,
                ExecutionDate = DateTime.Now,
                Result = true,
                ReceivedTimestamp = DateTime.Now,
            };

            switch (code)
            {
                case MdmWorkOrderCode.EmergencySubstitution:
                    {
                        request.RemovedDeviceSerialNumber = removedDeviceSerialNumber;
                        request.DeviceSerialNumber = installedDeviceSerialNumber;
                        request.InstalledMeterCode = installedMeterCode;
                        request.RemovedDeviceStatus = MdmDeviceStatusKind.Verify;
                        request.RemovalCause = "REMCAUSE";
                    }
                    break;

                case MdmWorkOrderCode.EmergencyRemoval:
                    {
                        request.RemovedDeviceSerialNumber = removedDeviceSerialNumber;
                        request.DeviceSerialNumber = removedDeviceSerialNumber;
                        request.RemovedDeviceStatus = MdmDeviceStatusKind.Verify;
                        request.RemovalCause = "REMCAUSE";
                    }
                    break;

                case MdmWorkOrderCode.EmergencyInstallation:
                    {
                        request.DeviceSerialNumber = installedDeviceSerialNumber;
                        request.InstalledMeterCode = installedMeterCode;
                    }
                    break;
            }

            return request;

        }


        public class WorkOrderEnvironmentSetup
        {
            public MSE Mse { get; set; }

            public MMU Mmu { get; set; }

            public UTE Ute { get; set; }

            public SINFO Sinfo { get; set; }

            public M_PLG Mplg { get; set; }

            public M_PLGMSE MplgMse { get; set; }

            public CompanyMainInfoV1 Company { get; protected set; }

            public DeviceMainInfoV1 Device { get; protected set; }

            public SupplyPointMainInfoV1 SupplyPoint { get; protected set; }

            public string SupplyPointMeterId { get; protected set; }

            public InternalHesPluginMainInfoV1 Plugin { get; protected set; }

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, string codmse, string codute, DateTime? mmuDmon, DateTime? mmuDmof = null, MdmHesPluginKind? hesPlugin = null, SINFO sinfo = null, M_PLG mplg = null, string hesProtocolCode = null, MSE mse = null, string primaryAddressFeatures = null, string queueServiceUserName = null, string queueServiceEncryptedPassword = null, string serverAddress = null, UTE ute = null)
            {
                if (sinfo == null)
                {
                    CreateSINFO(uow, idn, idnex);
                }
                else
                    Sinfo = sinfo;

                if (mse == null)
                {
                    Mse = SampleORM.BuildSampleMSE(service, uow.Context, Sinfo.IDN, codmse);
                    Mse = SampleORM.CreateSampleMSE(uow, Mse);
                }
                else
                    Mse = mse;

                if (!hesProtocolCode.IsNullOrEmpty())
                {
                    var lut = XLUTDB.SearchForHesProtocolCode(new TrnEnumArrayFilter<MdmServiceKind>(service), new TrnStringArrayFilter(hesProtocolCode), true, 0, uow).FirstOrDefault();
                    if (lut == null)
                    {
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($"insert into XLUT(KLU,LUT,LKS,DL,AO,ORN) values ('######','PRT','{service.GetDbValue()}','{hesProtocolCode}','AT','1')");
                        qb.Execute();
                        lut = XLUTDB.SearchForHesProtocolCode(new TrnEnumArrayFilter<MdmServiceKind>(service), new TrnStringArrayFilter(hesProtocolCode), true, 0, uow).FirstOrDefault();
                    }

                    Mse.PRT = lut.KLU;

                    var mseex = new M_MSEEX()
                    {
                        IDN = Mse.IDN,
                        KSE = Mse.KSE,
                        PRT = lut.DL,
                        UPD = 0,
                        VCHECK = "###",
                    };

                    M_MSEEXDB.Create(mseex, uow);
                    MSEDB.Update(Mse, uow);
                }

                if (ute is null)
                {
                    Ute = SampleORM.BuildSampleUTE(service, uow.Context, Sinfo.IDN, codute);
                    Ute = SampleORM.CreateSampleUTE(uow, Ute);
                }
                else
                {
                    Ute = ute;
                }


                if (mmuDmon.HasValue)
                {
                    CreateMMU(uow, mmuDmon.Value, mmuDmof);
                }

                if (mplg == null)
                {
                    Mplg = SampleORM.BuildSampleM_PLG(hesPlugin.Value, serverAddress ?? "url", "http://172.31.60.67/TexnoparkWSFake/WSImplService.svc", uow.Context, Sinfo.IDN, true, primaryAddressFeatures: primaryAddressFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: queueServiceEncryptedPassword);
                    var existingItems = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(Sinfo, uow.Encryptor), null, new TrnBooleanFilter(true), 0, uow);
                    Mplg = !existingItems.IsNullOrEmpty() ? existingItems.First() : SampleORM.CreateSampleM_PLG(uow, Mplg);
                }
                else
                    Mplg = mplg;

                MplgMse = SampleORM.CreateSampleM_PLGMSE(Mplg, uow, Sinfo.IDN, Mse.KSE);

                Company = new CompanyMainInfoV1()
                {
                    Id = Sinfo.GetId(uow.Context.Encryptor),
                    Description = Sinfo.DNE1,
                };

                Device = new DeviceMainInfoV1()
                {
                    Id = Mse.GetId(uow.Context.Encryptor),
                    SerialNumber = Mse.CODMSE,
                    RemoteReadingId = Mse.IDTLT,
                };

                SupplyPoint = new SupplyPointMainInfoV1()
                {
                    Id = Ute.GetId(uow.Context.Encryptor),
                    Code = Ute.CODUTE,
                };

                Plugin = new InternalHesPluginMainInfoV1
                {
                    CompanyInternalId = Sinfo.IDN,
                    Kind = Mplg.TYP,
                    CompanyId = Company.Id,
                    Id = Mplg.GetId(uow.Context.Encryptor),
                    IsPrimary = true,
                    PrimaryAddress = Mplg.URL,
                };
            }

            public void CreateMMU(IMdmUnitOfWork uow, DateTime mmuDmon, DateTime? mmuDmof = null)
            {
                Mmu = SampleORM.BuildSampleMMU(Ute, Mse, uow.Context);
                Mmu.DMON = mmuDmon;
                if (mmuDmof.HasValue)
                    Mmu.DMOF = mmuDmof.Value;
                Mmu = SampleORM.CreateSampleMMU(uow, Mmu);

                if (Mmu != null)
                    SupplyPointMeterId = Mmu.GetId(uow.Context.Encryptor);
            }

            public void CreateSINFO(IMdmUnitOfWork uow, string idn, string idnex)
            {
                Sinfo = SampleORM.BuildSampleSINFO(idn, $"Company {idn}", idnex);
                var existingItem = SINFODB.Load(Sinfo, uow);
                Sinfo = existingItem != null && !existingItem.IDN.IsNullOrEmpty() ? existingItem : SampleORM.CreateSampleSINFO(uow, Sinfo);
            }
        }

        public class WorkForceOrderEnvironmentSetup
        {
            public SINFO Sinfo { get; set; }

            public M_PLG Mplg { get; set; }

            public OPE Ope { get; set; }

            public CompanyMainInfoV1 Company { get; protected set; }

            public OperatorMainInfoV1 Operator { get; protected set; }

            public InternalHesPluginMainInfoV1 Plugin { get; protected set; }

            public MdmServiceKind Service { get; protected set; }

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, MdmHesPluginKind? hesPlugin = null, SINFO sinfo = null, M_PLG mplg = null, OPE ope = null, bool tryActivateModule = false)
            {
                Service = service;

                if (sinfo == null)
                {
                    Sinfo = SampleORM.BuildSampleSINFO(idn, $"Company {idn}", idn);
                    Sinfo = SampleORM.CreateSampleSINFO(uow, Sinfo);
                }
                else
                    Sinfo = sinfo;

                if (mplg == null && hesPlugin.HasValue)
                {
                    Mplg = SampleORM.BuildSampleM_PLG(hesPlugin.Value, "url", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, Sinfo.IDN, true);
                    Mplg = SampleORM.CreateSampleM_PLG(uow, Mplg);
                }
                else
                    Mplg = mplg;

                if (ope == null)
                {
                    Ope = SampleORM.BuildSampleOPE(Sinfo.IDN, $"Operator {Sinfo.IDN}");
                    Ope = SampleORM.CreateSampleOperator(Ope, uow);
                }
                else
                    Ope = ope;


                if (tryActivateModule)
                {
                    TryActivateModule(uow);
                }


                Company = new CompanyMainInfoV1()
                {
                    Id = Sinfo.GetId(uow.Context.Encryptor),
                    Description = Sinfo.DNE1,
                };

                Operator = new OperatorMainInfoV1()
                {
                    Id = Ope.GetId(uow.Context.Encryptor),
                    Description = Ope.DOP,
                };

                if (Mplg != null)
                {
                    Plugin = new InternalHesPluginMainInfoV1
                    {
                        CompanyInternalId = Sinfo.IDN,
                        Kind = Mplg.TYP,
                        CompanyId = Company.Id,
                        Id = Mplg.GetId(uow.Context.Encryptor),
                        IsPrimary = true,
                        PrimaryAddress = Mplg.URL,
                    };
                }
            }

            public void TryActivateModule(IMdmUnitOfWork uow)
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                try
                {
                    qb.Append($"insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) values ('W', 'TEP1', 'EN', 'T-EMMP001', 'TAMM MOBILE - MMP - Backoffice commands management for local execution using Enel SM-PR');" +
                        $"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) SELECT '{Sinfo.IDN}', 'TEP1', 'X';" +
                        $"insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) values ('W', 'M010', 'IT', 'T-XMDM010', 'TAMM - MDM - Monitor comunicazione comandi');" +
                        $"INSERT INTO CFGNEG (IDN, PARAM, VALPARAM) SELECT '{Sinfo.IDN}', 'M010', 'X';");
                    qb.Execute();
                }
                catch (Exception ex)
                {
                    _ = ex;
                }
            }
        }
    }
}