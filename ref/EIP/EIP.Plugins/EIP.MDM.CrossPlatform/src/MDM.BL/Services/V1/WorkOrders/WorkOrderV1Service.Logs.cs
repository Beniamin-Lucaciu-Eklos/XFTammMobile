using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public InternalWorkOrderLogV1 SafeCreateLogIfAllowed(InternalWorkOrderLogV1 logItem, InternalWorkOrderV1 iwo)
        {
            bool isMassiveWorkOrder = !iwo?.MassiveWorkOrderId.IsNullOrEmpty() ?? false;

            if (isMassiveWorkOrder || iwo?.ErpCode == MdmErpCode.TerranovaReadings) //In attesa di gestire il massivo sui giri di recupero letture locali
                return null;

            return SafeCreateLog(logItem);
        }

        public InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem)
        {
            try
            {
                if (logItem.OperatorDescription.IsNullOrWhiteSpace())
                    logItem.OperatorDescription = MdmConstants.MdmOperatorDescription;


                var createdLog = _repoWorkOrderLog.Create(logItem);
                return createdLog;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to create Work Order Log { logItem }");
                return null;
            }
        }
    }
}
