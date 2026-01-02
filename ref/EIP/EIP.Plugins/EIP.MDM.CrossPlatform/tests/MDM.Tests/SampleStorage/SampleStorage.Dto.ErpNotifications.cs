using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public class ErpNotificationEnvironmentSetup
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

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, string codmse, MdmHesPluginKind? hesPlugin = null, SINFO sinfo = null, M_PLG mplg = null)
            {
                if (sinfo == null)
                {
                    Sinfo = SampleORM.BuildSampleSINFO(idn, $"Company {idn}", idn);
                    Sinfo = SampleORM.CreateSampleSINFO(uow, Sinfo);
                }
                else
                    Sinfo = sinfo;

                Mse = SampleORM.BuildSampleMSE(service, uow.Context, Sinfo.IDN, codmse);
                Mse = SampleORM.CreateSampleMSE(uow, Mse);

                if (mplg == null)
                {
                    Mplg = SampleORM.BuildSampleM_PLG(hesPlugin.Value, "url", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow.Context, Sinfo.IDN, true);
                    Mplg = SampleORM.CreateSampleM_PLG(uow, Mplg);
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

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, string codmse, string codute, DateTime mmuDmon, DateTime? mmuDmof = null, MdmHesPluginKind? hesPlugin = null, SINFO sinfo = null, M_PLG mplg = null)
            {
                Create(uow, service, idn, idnex, codmse, hesPlugin, sinfo, mplg);

                Ute = SampleORM.BuildSampleUTE(service, uow.Context, Sinfo.IDN, codute);
                Ute = SampleORM.CreateSampleUTE(uow, Ute);

                Mmu = SampleORM.BuildSampleMMU(Ute, Mse, uow.Context);
                Mmu.DMON = mmuDmon;
                if (mmuDmof.HasValue)
                    Mmu.DMOF = mmuDmof.Value;
                Mmu = SampleORM.CreateSampleMMU(uow, Mmu);

                SupplyPoint = new SupplyPointMainInfoV1()
                {
                    Id = Ute.GetId(uow.Context.Encryptor),
                    Code = Ute.CODUTE,
                };

                SupplyPointMeterId = Mmu.GetId(uow.Context.Encryptor);
            }
        }
    }
}