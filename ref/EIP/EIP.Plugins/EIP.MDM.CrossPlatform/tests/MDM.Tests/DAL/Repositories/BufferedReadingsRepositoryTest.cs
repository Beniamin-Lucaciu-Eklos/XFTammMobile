using System;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Xunit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class BufferedReadingsRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void BufferedCommandV1DbRepository_CreateAndImportNewItems()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                WorkOrderReadingElectricContentV1 woContent = new WorkOrderReadingElectricContentV1
                {
                    DeviceSerialNumber = "443223342323",
                    Origin = MdmReadingOrigin.SupplyActivation,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Timestamp = DateTime.Now,
                    Type = MdmElectricReadingType.ImportedActive,
                    ValueTotal = 210,
                    ValueRate1 = 10,
                    ValueRate2 = 20,
                    ValueRate3 = 30,
                    ValueRate4 = 40,
                    ValueRate5 = 50,
                    ValueRate6 = 60
                };
                var reading = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(woContent, uow.Context);

                AssertTrue(reading.Count() == 1);
                Assert.Null(reading.First().RequestId);
                AssertTrue(reading.First().Value == woContent.ValueTotal.Value);
                AssertTrue(reading.First().ValueRate1.Value == woContent.ValueRate1.Value);
                AssertTrue(reading.First().ValueRate2.Value == woContent.ValueRate2.Value);
                AssertTrue(reading.First().ValueRate3.Value == woContent.ValueRate3.Value);
                AssertTrue(reading.First().ValueRate4.Value == woContent.ValueRate4.Value);
                AssertTrue(reading.First().ValueRate5.Value == woContent.ValueRate5.Value);
                AssertTrue(reading.First().ValueRate6.Value == woContent.ValueRate6.Value);
                AssertTrue(reading.First().PhysicalQuantity == MdmReadingMeasureType.Tot_EnActive_Wit);

                woContent = new WorkOrderReadingElectricContentV1
                {
                    DeviceSerialNumber = "443223342323",
                    Origin = MdmReadingOrigin.SupplyActivation,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Timestamp = DateTime.Now,
                    Type = MdmElectricReadingType.ImportedActive,
                    ValueTotal = null,
                    ValueRate1 = 10,
                    ValueRate2 = 20,
                    ValueRate3 = 30,
                    ValueRate4 = 40,
                    ValueRate5 = 50,
                    ValueRate6 = null
                };

                reading = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(woContent, uow.Context);

                AssertTrue(reading.Count() == 1);
                Assert.Null(reading.First().RequestId);
                AssertTrue(reading.First().Value == 150);
                AssertTrue(reading.First().ValueRate1.Value == woContent.ValueRate1.Value);
                AssertTrue(reading.First().ValueRate2.Value == woContent.ValueRate2.Value);
                AssertTrue(reading.First().ValueRate3.Value == woContent.ValueRate3.Value);
                AssertTrue(reading.First().ValueRate4.Value == woContent.ValueRate4.Value);
                AssertTrue(reading.First().ValueRate5.Value == woContent.ValueRate5.Value);
                AssertTrue(!reading.First().ValueRate6.HasValue);
                AssertTrue(reading.First().PhysicalQuantity == MdmReadingMeasureType.Tot_EnActive_Wit);


                woContent = new WorkOrderReadingElectricContentV1
                {
                    DeviceSerialNumber = "443223342323",
                    Origin = MdmReadingOrigin.SupplyActivation,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Timestamp = DateTime.Now,
                    Type = MdmElectricReadingType.ExportedMaxPower,
                    ValueTotal = 100,
                    ValueRate1 = 10,
                    ValueRate2 = 20,
                    ValueRate3 = 30,
                    ValueRate4 = 40,
                    ValueRate5 = 50,
                    ValueRate6 = 60,
                };

                reading = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(woContent, uow.Context);

                AssertTrue(reading.Count() == 1);
                Assert.Null(reading.First().RequestId);
                AssertTrue(reading.First().Value == 100);
                AssertTrue(reading.First().ValueRate1.Value == woContent.ValueRate1.Value);
                AssertTrue(reading.First().ValueRate2.Value == woContent.ValueRate2.Value);
                AssertTrue(reading.First().ValueRate3.Value == woContent.ValueRate3.Value);
                AssertTrue(reading.First().ValueRate4.Value == woContent.ValueRate4.Value);
                AssertTrue(reading.First().ValueRate5.Value == woContent.ValueRate5.Value);
                AssertTrue(reading.First().ValueRate6.Value == woContent.ValueRate6.Value);
                AssertTrue(reading.First().PhysicalQuantity == MdmReadingMeasureType.PeakPower_Active_Exc);


                woContent = new WorkOrderReadingElectricContentV1
                {
                    DeviceSerialNumber = "443223342323",
                    Origin = MdmReadingOrigin.SupplyActivation,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Timestamp = DateTime.Now,
                    Type = MdmElectricReadingType.ImportedMaxPower,
                    ValueTotal = null,
                    ValueRate1 = 10,
                    ValueRate2 = 20,
                    ValueRate3 = 30,
                    ValueRate4 = 40,
                    ValueRate5 = 50,
                    ValueRate6 = null
                };

                reading = ReadingRawDataV1MappingHelper.MapInternalReadingRawDataV1(woContent, uow.Context);

                AssertTrue(reading.Count() == 1);
                Assert.Null(reading.First().RequestId);
                AssertTrue(reading.First().Value == 50);
                AssertTrue(reading.First().ValueRate1.Value == woContent.ValueRate1.Value);
                AssertTrue(reading.First().ValueRate2.Value == woContent.ValueRate2.Value);
                AssertTrue(reading.First().ValueRate3.Value == woContent.ValueRate3.Value);
                AssertTrue(reading.First().ValueRate4.Value == woContent.ValueRate4.Value);
                AssertTrue(reading.First().ValueRate5.Value == woContent.ValueRate5.Value);
                AssertTrue(!reading.First().ValueRate6.HasValue);
                AssertTrue(reading.First().PhysicalQuantity == MdmReadingMeasureType.PeakPower_Active_Wit);
            }
        }

    }
}
