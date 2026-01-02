using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders
{
    public class MassiveWorkForceDataReadingOrderV1ContentInfo: TrnReportContentInfo<TrnConstraints, MassiveWorkForceDataReadingOrderV1Filters>
    {
        public override string DataType => MdmOperationDataType.WorkForceDataReading;

        public IMassiveWorkForceDataReadingOrderV1Service WorkForceDataReadingOrderV1Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = WorkForceDataReadingOrderV1Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}
