using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public class SupplyPointMeterEnvironmentSetup
        {
            public MSE Mse { get; set; }

            public MMU Mmu { get; set; }

            public UTE Ute { get; set; }

            public SINFO Sinfo { get; set; }

            public CompanyMainInfoV1 Company { get; protected set; }

            public DeviceMainInfoV1 Device { get; protected set; }

            public SupplyPointMainInfoV1 SupplyPoint { get; protected set; }

            public string SupplyPointMeterId { get; protected set; }

            public void Create(IMdmUnitOfWork uow, MdmServiceKind service, string idn, string idnex, string codmse, string codute, DateTime mmuDmon, DateTime? mmuDmof = null, SINFO sinfo = null, MSE mse = null, UTE ute = null)
            {
                if (sinfo == null)
                {
                    Sinfo = SampleORM.BuildSampleSINFO(idn, $"Company {idn}", idn);
                    Sinfo = SampleORM.CreateSampleSINFO(uow, Sinfo);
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

                if (ute == null)
                {
                    Ute = SampleORM.BuildSampleUTE(service, uow.Context, Sinfo.IDN, codute);
                    Ute = SampleORM.CreateSampleUTE(uow, Ute);
                }
                else
                    Ute = ute;

                Mmu = SampleORM.BuildSampleMMU(Ute, Mse, uow.Context);
                Mmu.DMON = mmuDmon;
                if (mmuDmof.HasValue)
                    Mmu.DMOF = mmuDmof.Value;
                Mmu = SampleORM.CreateSampleMMU(uow, Mmu);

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

                SupplyPoint = new SupplyPointMainInfoV1()
                {
                    Id = Ute.GetId(uow.Context.Encryptor),
                    Code = Ute.CODUTE,
                };

                SupplyPointMeterId = Mmu.GetId(uow.Context.Encryptor);
            }

        }

public static void UpdateKapiKasi(IMdmUnitOfWork uow, string idn, string kmu, uint? kapi, uint? kasi)
        {
            var qb = uow.CreateQueryBuilder();
            if (kapi.HasValue)
                qb.Append($" update MMU set KAPI={kapi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KAPI=null where IDN='{idn}' and KMU='{kmu}' ");

            qb.Execute();

            if (kasi.HasValue)
                qb.Append($" update MMU set KASI={kasi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KASI=null where IDN='{idn}' and KMU='{kmu}' ");

            qb.Execute();
        }

public static void ConfigureMMU(IMdmUnitOfWork uow, string idn, string kmu, uint? kapi, uint? kasi, string ktm, uint? kvpi = null, uint? kvsi = null)
        {
            var qb = uow.CreateQueryBuilder();
            if (kapi.HasValue)
                qb.Append($" update MMU set KAPI={kapi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KAPI=null where IDN='{idn}' and KMU='{kmu}' ");

            qb.Execute();

            if (kasi.HasValue)
                qb.Append($" update MMU set KASI={kasi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KASI=null where IDN='{idn}' and KMU='{kmu}' ");
            
            qb.Execute();

            if (kvpi.HasValue)
                qb.Append($" update MMU set KVPI={kvpi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KVPI=null where IDN='{idn}' and KMU='{kmu}' ");

            qb.Execute();

            if (kvsi.HasValue)
                qb.Append($" update MMU set KVSI={kvsi.Value} where IDN='{idn}' and KMU='{kmu}' ");
            else
                qb.Append($" update MMU set KVSI=null where IDN='{idn}' and KMU='{kmu}' ");

            qb.Execute();

            qb.Append($" update MMU set KTM='{ktm}' where IDN='{idn}' and KMU='{kmu}' ");
            qb.Execute();
        }
    }
}