using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.Health;
using Unity;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmAppRegister : DIRegisterServiceContainer
    {
        public override void Register(IUnityContainer container)
        {
            MdmApplication.Ensure(container);

            container.AddHealthCheck<TelemanagementHealthCheck>(new TelemanagementHealthCheck().HealthName, new TelemanagementHealthCheck().TagList);

            container.AddHealthCheck<MeasurementHealthCheck>(new MeasurementHealthCheck().HealthName, new MeasurementHealthCheck().TagList);

            container.AddHealthCheck<RetiEnergiaConnectorHealthCheck>(new RetiEnergiaConnectorHealthCheck().HealthName, new RetiEnergiaConnectorHealthCheck().TagList);

            container.AddHealthCheck<MCDMConnectorHealthCheck>(new MCDMConnectorHealthCheck().HealthName, new MCDMConnectorHealthCheck().TagList);

            container.AddHealthCheck<EnelTBConnectorHealthCheck>(new EnelTBConnectorHealthCheck().HealthName, new EnelTBConnectorHealthCheck().TagList);

            container.AddHealthCheck<AtlanticaConnectorHealthCheck>(new AtlanticaConnectorHealthCheck().HealthName, new AtlanticaConnectorHealthCheck().TagList);

            container.AddHealthCheck<ZeccaConnectorHealthCheck>(new ZeccaConnectorHealthCheck().HealthName, new ZeccaConnectorHealthCheck().TagList);

            container.AddHealthCheck<IBMConnectorHealthCheck>(new IBMConnectorHealthCheck().HealthName, new IBMConnectorHealthCheck().TagList);
        }
    }
}