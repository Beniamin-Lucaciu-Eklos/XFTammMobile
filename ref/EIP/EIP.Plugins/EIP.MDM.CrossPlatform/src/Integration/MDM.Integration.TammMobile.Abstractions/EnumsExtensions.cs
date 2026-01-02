namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile
{
    public static class TammMobileEnumsExtensions
    {
        public static bool IsAnyWorkOrder(this TammMobileHandHeldRequestSource requestSource)
        {
            return requestSource == TammMobileHandHeldRequestSource.WorkOrder
                    || requestSource == TammMobileHandHeldRequestSource.WorkForceOrder;
        }
    }
}
