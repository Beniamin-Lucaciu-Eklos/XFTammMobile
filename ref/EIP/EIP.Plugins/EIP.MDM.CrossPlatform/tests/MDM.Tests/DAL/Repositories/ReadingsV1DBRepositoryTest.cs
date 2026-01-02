using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    [Collection(NonParallelCollection)]
    public class ReadingsV1DbRepositoryTest : MdmNonParallelTester
    {
        [Fact]
        public void InternalDeviceReadingV1_BulkCreate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IREAP");

                    var internalDeviceReading1 = SampleDto.BuildSampleInternalDeviceReadingForProcessingV1(uow.Context, "000991", Guid.NewGuid(), 1);
                    var internalDeviceReading2 = SampleDto.BuildSampleInternalDeviceReadingForProcessingV1(uow.Context, "000992", Guid.NewGuid(), 2);
                    var internalDeviceReading3 = SampleDto.BuildSampleInternalDeviceReadingForProcessingV1(uow.Context, "000993", Guid.NewGuid(), 3);

                    var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };

                    var internalDeviceReadings = new List<InternalDeviceReadingForProcessingV1> { internalDeviceReading1, internalDeviceReading2, internalDeviceReading3 };

                    repoReading.BulkCreateForProcessing(internalDeviceReadings);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREAP");
                    var mireaps = qb.Search<M_IREAP>();
                    Assert.Equal(3, mireaps.Count);
                    AssertEqual(internalDeviceReading1, mireaps.Find(x => x.ORDC == internalDeviceReading1.Reading.OrderIndex), uow);
                    AssertEqual(internalDeviceReading2, mireaps.Find(x => x.ORDC == internalDeviceReading2.Reading.OrderIndex), uow);
                    AssertEqual(internalDeviceReading3, mireaps.Find(x => x.ORDC == internalDeviceReading3.Reading.OrderIndex), uow);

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
        public void InternalDeviceReadingV1_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_IREAP");

                    var internalDeviceReading = SampleDto.BuildSampleInternalDeviceReadingForProcessingV1(uow.Context, "000991", Guid.NewGuid(), 1);

                    var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };

                    repoReading.CreateForProcessing(internalDeviceReading);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREAP");
                    var mireaps = qb.Search<M_IREAP>();
                    Assert.Single(mireaps);
                    AssertEqual(internalDeviceReading, mireaps.Find(x => x.ORDC == internalDeviceReading.Reading.OrderIndex), uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        private void AssertEqual(InternalDeviceReadingForProcessingV1 reading, M_IREAP mireap, MdmV1UnitOfWork uow)
        {
            Assert.Equal(MdmReadingStatus.New, mireap.FST);
            var skey = SINFOKEY.FromId<SINFOKEY>(reading.CompanyId, uow.Encryptor);
            Assert.Equal(skey.IDN, mireap.IDN);
            var msek = MSEKEY.FromId<MSEKEY>(reading.DeviceId, uow.Encryptor);
            Assert.Equal(msek.KSE, mireap.KSE);
            Assert.Equal(reading.Reading.Timestamp.TryPackDateTimeyyyyMMddHHmm(), mireap.DTCL.AsFormattedDateTimeString("yyyyMMddHHmm"));
            Assert.Equal(reading.Reading.PhysicalQuantity, mireap.TYPL);
            Assert.Equal(reading.Reading.ReadingType, mireap.TLE);
            Assert.Equal(MdmReadingOrigin.Spontaneous, mireap.TSRC);
            Assert.Equal(MdmReadingValidity.Ok, mireap.FVAL);
            Assert.Empty(mireap.FVALD);
            Assert.Equal(reading.Reading.Source, mireap.RSRC);
            Assert.Equal(reading.Reading.Value, mireap.VTOT);
            Assert.Equal(reading.Reading.ValueRate1, mireap.VR1);
            Assert.Equal(reading.Reading.ValueRate2, mireap.VR2);
            Assert.Equal(reading.Reading.ValueRate3, mireap.VR3);
            Assert.Equal(reading.Reading.ValueRate4, mireap.VR4);
            Assert.Equal(reading.Reading.ValueRate5, mireap.VR5);
            Assert.Equal(reading.Reading.ValueRate6, mireap.VR6);
            Assert.Equal(reading.HesTicket, mireap.REQID);
        }
    }
}
