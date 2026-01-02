#if DEBUG
using Microsoft.Web.Infrastructure.DynamicModuleHelper;
using System;
using System.Linq;
using System.Web;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.Common;
using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation;
using TUFramework.Logging;

#if DEBUG_TEST_VIRTUALSERVICES
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Terranova.EIP.Model.Common;
#endif
[assembly: PreApplicationStartMethod(typeof(MdmStartupForTest), nameof(MdmStartupForTest.StartForTests))]
namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmWAModule : Terranova.EIP.Model.WebApi.WebApiModule
    {
    }

    public class MdmStartupForTest
    {
        public static void StartForTests()
        {
            try
            {
                StartWebApi();
                StartVirtualServices();
                DynamicModuleUtility.RegisterModule(typeof(MdmWAModule));
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private static void StartWebApi()
        {
            //Model.WebApi.WebApiModule.HostName = "192.168.1.100";
            //Model.WebApi.WebApiModule.HostName = "TWS-GBONDI";
            Model.WebApi.WebApiModule.Port = 8080;
            Model.WebApi.WebApiModule.UseSignalR = true;
            Model.WebApi.WebApiModule.SwaggerOption = new Model.Swagger.SwaggerOptions
            {
                Title = "TAMM API",
                Assemblies = new MdmEipMarkers().Swagger().ToList().Select(c => c.Assembly).Distinct().ToList(),
                Version = $"{typeof(MdmStartupForTest).Assembly.GetName().Version}",
                Contact = new Model.Swagger.SwaggerContact()
                {
                    Name = "Terranova Srl",
                    Url = "https://www.terranovasoftware.eu/eu/tamm_mdm",
                    Email = "helpdesk.retiamm@terranovasoftware.eu"
                },
                Description = "TAMM MDM Web Api",
            };
        }

        private static void StartVirtualServices()
        {

#if DEBUG_TEST_VIRTUALSERVICES

            DIGlobal.Register(typeof(DependencyResolverV1).Assembly);

            var ecDataProvider = new ECDataProvider();
            var logger = LoggerManager.GetInstance();

            var svcAtlanticaReadings1 = new VirtualServices.DC.Atlantica.AtlanticaQueueDC1Service(ecDataProvider, logger);
            svcAtlanticaReadings1.Start();

            var svcSender1 = new SwMassiveOperationVirtualService(ecDataProvider, logger);
            svcSender1.Start();

            //var svcSender2 = new EnelTwoBeatQueuesSender1Service(ecDataProvider, logger);
            //svcSender2.Start();

            //var svcDefaultReceiver1 = new EnelTwoBeatQueuesDefaultReceiver1Service(ecDataProvider, logger);
            //svcDefaultReceiver1.Start();

            //var svcDefaultReceiver2 = new EnelTwoBeatQueuesDefaultReceiver2Service(ecDataProvider, logger);
            //svcDefaultReceiver2.Start();

            //var svcLPR1 = new EnelTwoBeatQueueLPR1Service(ecDataProvider, logger);
            //svcLPR1.Start();

            //var svcLPR2 = new EnelTwoBeatQueueLPR2Service(ecDataProvider, logger);
            //svcLPR2.Start();

            //var svcRRO1 = new EnelTwoBeatQueueRRO1Service(ecDataProvider, logger);
            //svcRRO1.Start();

            //var svcRRO2 = new EnelTwoBeatQueueRRO2Service(ecDataProvider, logger);
            //svcRRO2.Start();

            //var svcCOM1 = new EnelTwoBeatQueueCOM1Service(ecDataProvider, logger);
            //svcCOM1.Start();

            //var svcCOM2 = new EnelTwoBeatQueueCOM2Service(ecDataProvider, logger);
            //svcCOM2.Start();

            //var svcDC1 = new EnelTwoBeatQueueDC1Service(ecDataProvider, logger);
            //svcDC1.Start();

            //var svcDC2 = new EnelTwoBeatQueueDC2Service(ecDataProvider, logger);
            //svcDC2.Start();
#endif
        }
    }
}
#endif