using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MSEEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public class StandAloneCommandEnvironmentSetup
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

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, string codmse, string codute, DateTime? mmuDmon = null, DateTime? mmuDmof = null, MdmHesPluginKind? hesPlugin = null, SINFO sinfo = null, M_PLG mplg = null, string hesProtocolCode = null, string idtlt = null, MSE mse = null, string primaryAddressFeatures = null, string queueServiceUserName = null, string queueServiceEncryptedPassword = null, string serverAddress = null)
            {
                if (sinfo == null)
                {
                    Sinfo = SampleORM.BuildSampleSINFO(idn, $"Company {idn}", idn);
                    var existingItem = SINFODB.Load(Sinfo, uow);
                    Sinfo = existingItem != null && !existingItem.IDN.IsNullOrEmpty() ? existingItem : SampleORM.CreateSampleSINFO(uow, Sinfo);
                }
                else
                    Sinfo = sinfo;

                if (mse == null)
                {
                    if (!codmse.IsNullOrEmpty())
                    {
                        string remoteReadingId = idtlt.IfNullOrWhiteSpace(() => codmse);
                        Mse = SampleORM.BuildSampleMSE(service, uow.Context, Sinfo.IDN, codmse, remoteReadingId);
                        Mse = SampleORM.CreateSampleMSE(uow, Mse);
                    }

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

                if (!codute.IsNullOrEmpty())
                {
                    Ute = SampleORM.BuildSampleUTE(service, uow.Context, Sinfo.IDN, codute);
                    Ute = SampleORM.CreateSampleUTE(uow, Ute);
                }

                if (Ute != null && Mse != null)
                {
                    Mmu = SampleORM.BuildSampleMMU(Ute, Mse, uow.Context);
                    Mmu.DMON = mmuDmon ?? DateTime.Now.AddDays(-1);
                    if (mmuDmof.HasValue)
                        Mmu.DMOF = mmuDmof.Value;
                    Mmu = SampleORM.CreateSampleMMU(uow, Mmu);
                }

                if (mplg == null && hesPlugin.HasValue)
                {
                    Mplg = SampleORM.BuildSampleM_PLG(hesPlugin.Value, serverAddress ?? "url", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, Sinfo.IDN, true, primaryAddressFeatures: primaryAddressFeatures, queueServiceUserName: queueServiceUserName, queueServiceEncryptedPassword: queueServiceEncryptedPassword);
                    var existingItems = M_PLGDB.Search(null, null, new TrnModelKeyArrayFilter<SINFOKEY>(Sinfo, uow.Encryptor), null, new TrnBooleanFilter(true), 0, uow);
                    Mplg = !existingItems.IsNullOrEmpty() ? existingItems.First() : SampleORM.CreateSampleM_PLG(uow, Mplg);
                }
                else
                    Mplg = mplg;

                if (Mse != null)
                    MplgMse = SampleORM.CreateSampleM_PLGMSE(Mplg, uow, Sinfo.IDN, Mse.KSE);

                Company = new CompanyMainInfoV1()
                {
                    Id = Sinfo.GetId(uow.Context.Encryptor),
                    Description = Sinfo.DNE1,
                };


                if (Mse != null)
                    Device = new DeviceMainInfoV1()
                    {
                        Id = Mse.GetId(uow.Context.Encryptor),
                        SerialNumber = Mse.CODMSE,
                        RemoteReadingId = Mse.IDTLT,
                    };

                if (Ute != null)
                    SupplyPoint = new SupplyPointMainInfoV1()
                    {
                        Id = Ute.GetId(uow.Context.Encryptor),
                        Code = Ute.CODUTE,
                    };

                if (Mmu != null)
                    SupplyPointMeterId = Mmu.GetId(uow.Context.Encryptor);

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
    }
}