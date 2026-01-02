using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;
using Terranova.EIP.Plugin.MDM.Tests.BL;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class AlarmV1RepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void DtoMapping()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    AlarmV1DbRepository repo = new() { UnitOfWork = uow };
                    string companyId = new SINFOKEY { IDN = SampleORM.TestIDN }.GetId(uow.Context.Encryptor);
                    TrnModelKeyArrayFilter<SINFOKEY> keySinfo = new(companyId, TestContext.Encryptor);

                    DateTime dateFrom = new(2022, 09, 01);
                    DateTime dateTo = new(2022, 09, 30);

                    WebAlarmV1Filters filters = AlarmV1ServiceTest.SetWebAlarmV1Filters(companyId, null, null,
                                                            new int?[] { (int)MdmAlarmValue.ClockMisalignment }, MdmAlarmCategory.Clock,
                                                            MdmMeterCategoryForElectricServiceKind.GME,
                                                            DeviceHesProtocolCode.PAFAL, MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
                                                            MdmAlarmSource.Device, dateFrom, dateTo, true);

                    List<M_ALMEx> items = M_ALMDB.Search(keySinfo, filters.DeviceSerialNumber, filters.SupplyPointCode, filters.HesProtocolCode,
                                                            MdmRepositoryMappingV1Helper.ConvertToOrmPhysicalDeliveryPointsCategory(filters.PhysicalDeliveryPointsCategory),
                                                            filters.ElectricMeterCategory, filters.Source, filters.Status, filters.Category, filters.Value,
                                                            filters.StartDate, filters.IncludeActiveAlarmsOnStartDate, MdmServiceKind.Electric,
                                                            false, 0, uow);

                    Assert.True(items.Count == 1);

                    foreach (var item in items)
                    {
                        var webAlarmV1 = AlarmV1DbMappingHelper.MapWebAlarmV1(item, uow.Context);

                        Assert.True(webAlarmV1.Category.Value == MdmAlarmCategory.Clock);
                        Assert.True(!webAlarmV1.Description.IsNullOrEmpty() && webAlarmV1.Description != webAlarmV1.Value.ToString());
                        Assert.True(webAlarmV1.Source.Value == MdmAlarmSource.Device);
                        Assert.True(webAlarmV1.Status.Value == MdmAlarmStatus.Solved);
                        Assert.True(webAlarmV1.Value == MdmAlarmValue.ClockMisalignment);
                        Assert.True(webAlarmV1.StartDate == new DateTime(2022, 09, 22, 18, 30, 00));
                        Assert.True(webAlarmV1.EndDate == new DateTime(2022, 09, 25, 11, 30, 00));
                        Assert.True(webAlarmV1.Device.FurtherInfo != null);
                        Assert.True(webAlarmV1.Device.HesProtocol != null);
                        Assert.False(webAlarmV1.Device.Id.IsNullOrEmpty());
                        Assert.False(webAlarmV1.Device.RemoteReadingId.IsNullOrEmpty());
                        Assert.False(webAlarmV1.Device.SerialNumber.IsNullOrEmpty());
                    }
                });
            }
        }
    }
}