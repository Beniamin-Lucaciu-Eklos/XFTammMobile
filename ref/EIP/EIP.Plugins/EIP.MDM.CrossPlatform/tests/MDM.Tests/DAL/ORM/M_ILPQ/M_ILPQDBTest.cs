using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ILPQDBTest : MdmNonParallelTester
    {
        [Fact]
        public void Test_M_ILPQ_CreateLoadSearchUpdateDelete()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    SampleORM.CreateSampleCalendar(DateTime.Now.AddDays(-7), DateTime.Now.AddDays(1), uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.KSE = null;
                    mse.TYP = null;
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu = MMUDB.Create(mmu, uow);

                    DateTime date = DateTime.Now;

                    var typq = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;

                    double?[] values = new double?[100];
                    values[0] = 12.34;

                    MdmLoadProfileValidityRawData?[] validities = new MdmLoadProfileValidityRawData?[100];
                    validities[0] = MdmLoadProfileValidityRawData.Ok;

                    M_ILPQ ilpq1 = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, date, typq, values, validities, null, null, null);
                    ilpq1 = M_ILPQDB.Create(ilpq1, uow);

                    double?[] values2 = new double?[100];
                    values[0] = 12.34;
                    values[1] = 5;
                    values[2] = 6;
                    values[3] = 7;

                    MdmLoadProfileValidityRawData?[] validities2 = new MdmLoadProfileValidityRawData?[100];
                    validities[0] = MdmLoadProfileValidityRawData.Ok;
                    validities[1] = MdmLoadProfileValidityRawData.Invalid;
                    validities[2] = MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                    validities[3] = MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;

                    M_ILPQ ilpq2 = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, date.AddDays(-1), typq, values2, validities2, null, null, null);
                    ilpq2 = M_ILPQDB.Create(ilpq2, uow);

                    TrnStringFilter codute = new TrnStringFilter(ute.CODUTE);
                    TrnStringArrayFilter coduteArr = new TrnStringArrayFilter(ute.CODUTE);

                    //var monthlyItems = M_ILPQDB.SearchMonthly(service, null, codute, null, null, null, null, null, 0, uow);

                    //if (monthlyItems == null || monthlyItems.Count == 0)
                    //    throw new InvalidOperationException("Search M_ILPQMonthly SearchMonthly failed!");

                    var groupedMItems = M_ILPQDB.SearchMonthly(service, date.AddMonths(-11), date, typq, null, null, coduteArr, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    //if (groupedMItems == null || groupedMItems.Count == 0)
                    //    throw new InvalidOperationException("Search M_ILPQ MonthlyGrouped failed!");

                    var groupedDItems = M_ILPQDB.SearchDaily(service, date, typq, null, null, coduteArr, null, null, null, null, null, null, null, null, null, null, null, 0, uow);
                    //if (groupedDItems == null || groupedDItems.Count == 0)
                    //    throw new InvalidOperationException("Search M_ILPQ DailyGrouped failed!");

                    var groupedHItems = M_ILPQDB.SearchHourly(service, date, date, typq, null, null, coduteArr, null, null, null, null, null, null, null, null, null, 0, uow);
                    //if (groupedHItems == null || groupedHItems.Count == 0)
                    //    throw new InvalidOperationException("Search M_ILPQ HourlyGrouped failed!");

                    var groupedQHItems = M_ILPQDB.SearchQuarterHourly(service, date, date, typq, null, null, coduteArr, null, null, null, null, null, null, null, null, null, 0, uow);
                    //if (groupedQHItems == null || groupedQHItems.Count == 0)
                    //    throw new InvalidOperationException("Search M_ILPQ HourlyGrouped failed!");

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void Test_M_ILPQD_Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MdmServiceKind service = MdmServiceKind.Electric;

                    DateTime to = new DateTime(2023, 3, 3);
                    DateTime from = new DateTime(2022, 10, 10); ;
                    var timestampFilter = new TrnDateTimeFilter();
                    timestampFilter.FromValue = from;
                    timestampFilter.ToValue = to;
                    timestampFilter.Mode = TrnFilterMode.Between;

                    var qb = uow.CreateQueryBuilder();

                    var typqFilter = new List<MdmQuarterHourLoadProfileMeasureType>() { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import };

                    var ute = qb.AppendSelectQuery<UTE>().Search<UTE>().First();
                    var coduteFilterFirst = new TrnStringArrayFilter(ute.CODUTE);

                    var test1 = M_ILPQDB.SearchforUTELoadProfile(service, typqFilter, null, timestampFilter, null, null, coduteFilterFirst, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                    foreach (var testItem in test1)
                    {
                        var item = LoadProfileInfoV1MappingHelper.MapVersionedLoadProfileV1(0, testItem, uow.Context);
                    }

                    var test2 = M_ILPQDB.SearchforM_ILPQChartEx(service, typqFilter, timestampFilter, null, uow);

                    var test3 = M_ILPQDB.SearchforUTELoadProfileInfo(service, typqFilter, null, timestampFilter, null, null, coduteFilterFirst, 0, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Fact]
        public void Test_M_ILPQ_SearchDaily_AllSamples_Validities()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    Action<List<M_ILPQDailyGrouped>, MdmServiceKind, DateTime, MdmQuarterHourLoadProfileMeasureType, M_ILPQ, MdmLoadProfileValidityGrouped, int> validateSearch = (groupedItems, service, currentDate, typq, ilpq, validity, expectedTotalDailyValue) =>
                    {
                        groupedItems.ForEach(dailyGrouped =>
                        {
                            var mappedItem = QuarterHourLoadProfileV1MappingHelper.MapDailyLoadProfileV1(service, 0, dailyGrouped, currentDate, currentDate, currentDate.AddDays(31), typq, uow.Context);

                            Assert.True(ilpq.AVOL == expectedTotalDailyValue);

                            Assert.True(dailyGrouped.DAILY01 == ilpq.AVOL);
                            Assert.True(mappedItem.DailyValue1.Validity.Value == validity);

                            Assert.True(dailyGrouped.DAILY02 == ilpq.AVOL);
                            Assert.True(mappedItem.DailyValue2.Validity.Value == validity);

                            Assert.True(dailyGrouped.DAILY03 == ilpq.AVOL);
                            Assert.True(mappedItem.DailyValue3.Validity.Value == validity);

                            Assert.True(dailyGrouped.DAILY04 == ilpq.AVOL);
                            Assert.True(mappedItem.DailyValue4.Validity.Value == validity);

                            Assert.True(dailyGrouped.DAILY05 == ilpq.AVOL);
                            Assert.True(mappedItem.DailyValue5.Validity.Value == validity);

                            Assert.True(dailyGrouped.DAILY06 == null);
                            Assert.True(mappedItem.DailyValue7.Validity.Value == MdmLoadProfileValidityGrouped.NoSamples);

                            Assert.True(dailyGrouped.DAILY07 == null);
                            Assert.True(mappedItem.DailyValue7.Validity.Value == MdmLoadProfileValidityGrouped.NoSamples);

                            Assert.True(dailyGrouped.DAILY08 == null);
                            Assert.True(mappedItem.DailyValue8.Validity.Value == MdmLoadProfileValidityGrouped.NoSamples);

                            Assert.True(dailyGrouped.DAILY09 == null);
                            Assert.True(mappedItem.DailyValue9.Validity.Value == MdmLoadProfileValidityGrouped.NoSamples);

                            Assert.True(dailyGrouped.DAILY10 == null);
                            Assert.True(mappedItem.DailyValue10.Validity.Value == MdmLoadProfileValidityGrouped.NoSamples);
                        });
                    };

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    var currentDateTime = new DateTime(2023, 6, 20, 10, 30, 0);
                    SampleORM.CreateSampleCalendar(currentDateTime.AddDays(-7), currentDateTime.AddDays(1), uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    DateTime currentDate = new DateTime(currentDateTime.Year, currentDateTime.Month, currentDateTime.Day, 0, 0, 0);

                    DateTime firstDayMonth = currentDate.AddDays(-currentDateTime.Day).AddDays(1);

                    MSE mse = MSEDB.Load(new MSEKEY() { IDN = SampleORM.TestIDN, KSE = SampleORM.SampleKSE }, uow);
                    MMU mmu = MMUDB.Load(new MMUKEY() { IDN = mse.IDN, KMU = SampleORM.SampleKUT }, uow);
                    UTE ute = UTEDB.Load(new UTEKEY() { IDN = mmu.IDN, KUT = mmu.KUT }, uow);

                    var typq = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                    var values = new double?[100];
                    var validities = new MdmLoadProfileValidityRawData?[100];

                    var MdmLoadProfileValidities = new List<MdmLoadProfileValidityGrouped>
                    {
                        MdmLoadProfileValidityGrouped.AllSamplesAllValid,
                        MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInterruption,
                        MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInvalid,
                        MdmLoadProfileValidityGrouped.NoAllSamplesAllValid,
                        MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInterruption,
                        MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid
                    };

                    List<M_ILPQDailyGrouped> groupedDItems = null;

                    M_ILPQ ilpq = null;

                    MdmLoadProfileValidities.ForEach(item =>
                    {
                        switch (item)
                        {
                            case MdmLoadProfileValidityGrouped.AllSamplesAllValid:

                                CleanUpDbTables(uow, "M_ILPQ");

                                for (int i = 0; i < 100; i++)
                                {
                                    values[i] = i < 5 ? i + 1 : 0;
                                    validities[i] = MdmLoadProfileValidityRawData.Ok;
                                }

                                int expectedValue = 0;

                                Array.ForEach(values, value => expectedValue += (int) value);

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.AllSamplesAllValid, expectedValue);

                                break;

                            case MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInterruption:

                                CleanUpDbTables(uow, "M_ILPQ");

                                values = new double?[100];
                                validities = new MdmLoadProfileValidityRawData?[100];

                                for (int i = 0; i < 100; i++)
                                {
                                    values[i] = i < 5 ? i + 1 : 0;
                                    validities[i] = i < 5 ? MdmLoadProfileValidityRawData.OutageLongerThan1Minute : MdmLoadProfileValidityRawData.Ok;
                                }

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInterruption, 15);

                                break;

                            case MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInvalid:

                                CleanUpDbTables(uow, "M_ILPQ");

                                values = new double?[100];
                                validities = new MdmLoadProfileValidityRawData?[100];

                                for (int i = 0; i < 100; i++)
                                {
                                    values[i] = i < 5 ? i + 1 : 0;
                                    validities[i] = i < 5 ? MdmLoadProfileValidityRawData.Invalid : MdmLoadProfileValidityRawData.Ok;
                                }

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.AllSamplesAtLeastOneInvalid, 15);

                                break;

                            case MdmLoadProfileValidityGrouped.NoAllSamplesAllValid:

                                CleanUpDbTables(uow, "M_ILPQ");

                                values = new double?[100];
                                validities = new MdmLoadProfileValidityRawData?[100];

                                for (int i = 0; i < 5; i++)
                                {
                                    values[i] = i + 1;
                                    validities[i] = MdmLoadProfileValidityRawData.Ok;
                                }

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.NoAllSamplesAllValid, 15);

                                break;

                            case MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInterruption:

                                CleanUpDbTables(uow, "M_ILPQ");

                                values = new double?[100];
                                validities = new MdmLoadProfileValidityRawData?[100];

                                for (int i = 0; i < 5; i++)
                                {
                                    values[i] = i + 1;
                                    validities[i] = i < 3 ? MdmLoadProfileValidityRawData.Ok : MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                                }

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInterruption, 15);

                                break;

                            case MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid:

                                CleanUpDbTables(uow, "M_ILPQ");

                                values = new double?[100];
                                validities = new MdmLoadProfileValidityRawData?[100];

                                for (int i = 0; i < 5; i++)
                                {
                                    values[i] = i + 1;
                                    validities[i] = i < 3 ? MdmLoadProfileValidityRawData.Ok : MdmLoadProfileValidityRawData.Invalid;
                                }

                                for (int i = 0; i < 5; i++)
                                {
                                    ilpq = SampleORM.BuildSampleM_ILPQ(mse.IDN, mse.KSE, firstDayMonth.AddDays(i), typq, values, validities, null, null, firstDayMonth.AddDays(i));

                                    ilpq = M_ILPQDB.Create(ilpq, uow);
                                }

                                groupedDItems = M_ILPQDB.SearchDaily(service, firstDayMonth, typq, null, null, new TrnStringArrayFilter(ute.CODUTE), null, null, null, null, null, null, null, null, null, null, null, 0, uow);

                                validateSearch(groupedDItems, service, currentDate, typq, ilpq, MdmLoadProfileValidityGrouped.NoAllSamplesAtLeastOneInvalid, 15);

                                break;
                        }
                    });

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}