using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Interruptions
{
    internal class InterruptionV1ReportContentInfo : TrnReportContentInfo<InterruptionV1Constraints, ElectricInterruptionV1Filters>
    {
        public override string DataType => MdmOperationDataType.Interruption;

        public IInterruptionV1Service InterruptionV1Service { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = InterruptionV1Service.SearchForReport(Constraints, Filters, Settings);
            return data;
        }
    }
}