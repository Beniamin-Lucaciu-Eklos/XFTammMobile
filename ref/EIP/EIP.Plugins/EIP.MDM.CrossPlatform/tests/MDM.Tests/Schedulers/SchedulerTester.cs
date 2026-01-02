using Terranova.EIP.Model.Common;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Schedulers
{
    [Collection(NonParallelCollection)]
    public class SchedulerTester : MdmNonParallelTester
    {
        [Fact(Skip = "For debug only")]
        public void TestWorkOrdersNotifyOutcomeToErpV2_CMO()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update m_proc set fstp3='N', ptag = null where IDN='0025' and kproc='158368'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.WorkOrders_NotifyOutcomeToErpV2(1000, 3);
        }

        [Fact(Skip = "For debug only")]
        public void TestWorkOrdersNotifyOutcomeToErpV2_RRO()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update m_proc set fstp3='N', ptag = null where IDN='0025' and kproc='158379'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.WorkOrders_NotifyOutcomeToErpV2(1000, 3);
        }

        [Fact(Skip = "For debug only")]
        public void TestSupplyPointMeters_Apply2GEnablingAlghorithmAndNotifyToErpV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_NTFE set FST='P', DSENT = null, ptag = null where IDN='0025' and TYPN='2GED' and kntfe='0848F3'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.SupplyPointMeters_Apply2GEnablingAlghorithmAndNotifyToErpV1(1000, 3);
        }

        [Fact(Skip = "For debug only")]
        public void TestComputePerformanceCMOAndNotifyForRetiEnergia()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_NTFE set FST='P', DSENT = null, ptag = null where IDN='0025' and TYPN='CMOP' and kntfe='158366'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.WorkOrders_ComputePerformanceAndNotifyForRetiEnergia(1000, 3);
        }

        [Fact(Skip = "For debug only")]
        public void TestSupplyPointMeters_ApplyCommissioningAlghorithmAndNotifyToErpV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_NTFE set FST='P', DSENT = null, ptag = null where IDN='0025' and TYPN='COMM' and kntfe='08496B'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.SupplyPointMeters_ApplyCommissioningAlghorithmAndNotifyToErpV1(1000, 1);
        }

        [Fact(Skip = "For debug only")]
        public void TestDataExport_SendQuarterHourLoadProfileToErpV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_ILPQ set DSENT=null, ptag = null where IDN='0025' and KSE='00336F' and DTQ='202108010000' and TYPQ='APQ'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.DataExport_SendQuarterHourLoadProfileToErpV1(500, 100, 2);
        }

        [Fact(Skip = "For debug only")]
        public void TestDataExport_QuarterHourLoadProfileToMCDM()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_ILPQ set DSENTE = null, FST='N' where DSENTE is not null")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.QuarterlyHourLoadProfiles_WorkFlowManagerV1_PerformPrevalidationBase(500, 100, 2);
            scheduler.QuarterlyHourLoadProfiles_WorkFlowManagerV1_UpdateCuttedOffItemsReadyToBeSent(500, 100, 2);
            scheduler.QuarterlyHourLoadProfiles_WorkFlowManagerV1_SendToValidationAndReconstructionModule(500, 100);
        }

        [Fact(Skip = "For debug only")]
        public void TestDataExport_SendGeneralPurposeNotificationsToErpV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount;
                var qb = uow.CreateQueryBuilder();

                affectedRowsCount = qb.Append("update M_NTFE set FST='P', DSENT = null, ptag = null  where IDN='0025' and TYPN='REAS' and kntfe='000015'")
                                        .Execute();

                affectedRowsCount = qb.Append("update M_NTFE set FST='P', DSENT = null, ptag = null  where IDN='0025' and TYPN='INSS' and kntfe='000017'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.ErpNotifications_SendGeneralPurposeNotificationsToErpV1(500, 100);
        }

        [Fact(Skip = "For debug only")]
        public void TestCommands_NotifyStandAloneCommandsOutcomeToErpV1()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                int affectedRowsCount = uow.CreateQueryBuilder()
                                        .Append("update M_SCMD set FSTC = 'N' where idn='0025' and kscmd='0002E9' and dkey='ADDSUPTRAHES'")
                                        .Execute();
            }

            var scheduler = new EIPScheduler(null, new ECDataProvider(), TUFramework.Logging.LoggerManager.GetInstance(), new Terranova.EIP.Model.BusinessObject.ThreadCollection(100));
            scheduler.Commands_NotifyStandAloneCommandsOutcomeToErpV1(500, 100);
        }
    }
}
