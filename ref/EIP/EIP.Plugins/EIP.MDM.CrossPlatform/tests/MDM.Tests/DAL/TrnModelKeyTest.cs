using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL
{
    [Collection(NonParallelCollection)]
    public class TrnModelKeyTest : MdmNonParallelTester
    {
        [Fact]
        public void TestIdVsKeys()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                DateTime dateTimeIn24HourClock = new DateTime(2019, 01, 01, 13, 52, 1);

                LGNNTKEY keyLgnnt = new LGNNTKEY() { IDH = "IDH", KLGN = "KLGN", DTNT = dateTimeIn24HourClock, TYPNT = TrnNotificationArea.Credentials };

                string lgnntId = keyLgnnt.GetId(uow.Encryptor);

                LGNNTKEY decodedLgnnt = TrnModelKey.FromId<LGNNT>(lgnntId, uow.Encryptor);

                Assert.Equal(keyLgnnt.IDH, decodedLgnnt.IDH);
                Assert.Equal(keyLgnnt.KLGN, decodedLgnnt.KLGN);
                Assert.Equal(keyLgnnt.DTNT, decodedLgnnt.DTNT);
                Assert.Equal(keyLgnnt.TYPNT, decodedLgnnt.TYPNT);
            }
        }
    }
}