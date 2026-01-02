using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class WorkOrderNotificationsServiceTest : MdmNonParallelTester
    {
        private const int MAX_ITEMS = 99999;
        private const string TerranovaRetiSupportEipModeParamForTest = "TWS";
        private const string TerranovaRetiSupportApiUrlParamForTest = "http://10.0.0.89:8082";

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderNotificationsService_ComputePerformanceAndNotifyForRetiEnergiaSingleDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "XMDL");

                    CreateSampleEnvironmentForWorkOrderPerformance(uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    CreateSamplePdmAndMeterAndWorkOrderForPerformance(service, uow);

                    await uow.RetiEnergia.ComputeWorkOrderPerformanceAndNotifyForRetiEnergiaAsync(3, 2, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private static void CreateSampleEnvironmentForWorkOrderPerformance(IMdmUnitOfWork uow)
        {
            string idn = SampleORM.SampleIDN;

            // creare SINFO, XMDL, CFGNEG
            SampleDto.CreateSampleCompany(idn, uow);

            SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportApiUrl, TerranovaRetiSupportApiUrlParamForTest, uow);
            SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ParamCodeForTerranovaRetiSupportEipMode, TerranovaRetiSupportEipModeParamForTest, uow);

            SampleORM.CreateSampleModule(SampleORM.BuildSampleModule(idn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem, uow), uow);
            SampleORM.CreateSampleCFGNEG(idn, MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem, "X", uow);
        }

        private static void CreateSamplePdmAndMeterAndWorkOrderForPerformance(MdmServiceKind service, IMdmUnitOfWork uow)
        {
            MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
            mse.CODMSE = "08I4E5Q2104204952";
            mse.KSE = null;
            mse.TYP = null; //MSE.TYP := Meter
            mse.PRT = "0F"; // protocol ENEL_2G_GEMIS
            mse.KS = service;
            mse = MSEDB.Create(mse, uow);

            UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
            ute.CODUTE = "00007E06004135";
            ute.KUT = null;
            ute = UTEDB.Create(ute, uow);

            MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
            mmu.IDN = ute.IDN;
            mmu.KMU = null;
            mmu.KUT = ute.KUT;
            mmu.KSE = mse.KSE;
            mmu.DMON = DateTime.Now;
            mmu.DMOF = DateTime.MaxValue;
            mmu.PRT = mse.PRT;
            MMUDB.Create(mmu, uow);

            M_PROC m_proc = new M_PROC()
            {
                IDN = ute.IDN,
                KS = service
            };

            //need to create take XSEQUENCES in order to generate every time a random KPROC
            SampleORM.CreateSampleXSEQUENCES(m_proc.IDN, "M_PROC", TrnRandom.Next(1, 16777210), uow);

            m_proc = SampleORM.BuildSampleM_PROC(m_proc);
            m_proc = SampleORM.CreateSampleM_PROC(m_proc, uow);

            m_proc.FST = MdmWorkOrderStatus.Completed;
            m_proc.KUT = ute.KUT;
            m_proc.KSE = mse.KSE;
            M_PROCDB.Update(m_proc, uow);

            M_PROCD m_procd = new M_PROCD()
            {
                IDN = m_proc.IDN,
                KPROC = m_proc.KPROC,
                KSE = m_proc.KSE,
                FPY = true,
                FST = MdmCommandStatus.Canceled,
                DTEX = DateTime.Now.AddMinutes(15)
            };
            SampleORM.CreateSampleM_PROCD(m_procd, uow);
        }
    }
}
