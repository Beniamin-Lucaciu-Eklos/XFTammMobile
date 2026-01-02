using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core
{
    public static class TMStageExtensions
    {
        public static TammMobileHandHeldRequestSource ToRequestSource(this TMStage stage)
        {
            switch (stage.Kind)
            {
                case TMStageKind.GasStandalone:
                case TMStageKind.ElectricBTStandalone:
                case TMStageKind.GMEStandalone:
                case TMStageKind.WaterWalkByStandalone:
                case TMStageKind.WaterConfigurator:
                    return TammMobileHandHeldRequestSource.StandAlone;
                case TMStageKind.WaterWalkByBackOffice:
                case TMStageKind.ElectricBTBackOffice:
                    return TammMobileHandHeldRequestSource.WorkForceOrder;
                default:
                    return TammMobileHandHeldRequestSource.WorkOrder;
            }
        }
    }
}