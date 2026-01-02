using System.Collections.Generic;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public class WorkOrderReadingsDataResult
    {
        public bool WorkOrderResult { get; private set; }
        public List<ReadingData> ReadingsData { get; private set; }

        public WorkOrderReadingsDataResult(bool workOrderResult, List<ReadingData> readingsData)
        {
            WorkOrderResult = workOrderResult;
            ReadingsData = readingsData;
        }
    }
}
