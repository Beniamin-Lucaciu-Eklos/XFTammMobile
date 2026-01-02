//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using TammMobile.Core.Configuration;
//using TammMobile.Core.Web.MDM;
//using Xunit;

//namespace TammMobile.Tests.Web
//{
//    public class SynchronizeWithMdmServiceTester : TMTester
//    {
//        public SynchronizeWithMdmServiceTester(TestsFixture testsFixture)
//            : base(testsFixture)
//        {
//        }

//        [Fact]
//        public async Task TestSynchronization()
//        {
//            using (var uow = new DbUnitOfWorkForTests())
//            {
//                var configurationData = new TMConfigurationData
//                {
//                    WebServiceAddress = "http://twswebtest.terranovasoftware.eu:8081/",
//                    WfmId = "70072707757707",
//                    OpticalProbePort = null,
//                    EipMode = "MDM",
//                };

//                uow.Acquire(configurationData);

//                var task = new SynchronizeWithMdmServiceTask(uow);
//                await task.Run();
//            }
//        }
//    }
//}
