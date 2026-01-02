using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CAL;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class CALDBTest : MdmNonParallelTester
    {
        [Fact]
        public void CALDB_LoadDay()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                CAL calendarDay = CALDB.Load(new CALKEY() { IDN = "0011", DTG = new DateTime(2018, 12, 26) }, uow);

                //TODO[TestReview]: test method need to be ran whatever the DB is
                //if (calendarDay == null)
                //    Assert.True(false, );
            }
        }

        [Fact]
        public void CALDB_LoadBackwardDaysFirstDayOfMonths()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                List<DateTime> daysList = CALDB.SearchBackwardDays("000", 2, true, uow);

                //TODO[TestReview]: test method need to be ran whatever the DB is
                //if (daysList.Count == 0 || daysList.Any(x => x.Day != 1))
                //    Assert.True(false, );
            }
        }

        [Fact]
        public void CALDB_LoadBackwardDays()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                List<DateTime> daysList = CALDB.SearchBackwardDays("000", 2, false, uow);

                //TODO[TestReview]: test method need to be ran whatever the DB is
                //if (daysList.Count == 0)
                //    Assert.True(false, );
            }
        }

        [Fact]
        public void CALDB_GetWorkingDay()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                DateTime? calendarDay = CALDB.SearchWorkingDay("000", new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1), 5, uow);

                //TODO[TestReview]: test method need to be ran whatever the DB is
                //if (calendarDay == null || calendarDay == DateTime.MinValue)
                //    Assert.True(false, );
            }
        }
    }
}