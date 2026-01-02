using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.Reports;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers
{
    public class CustomerV1ReportContentInfo : TrnReportContentInfo<ITrnConstraints, CustomerV1Filters>
    {
        public override string DataType => MdmOperationDataType.Customers;

        public ICustomerV1Service CustomerService { get; set; }

        public override TrnDtoCollection FetchData()
        {
            var data = CustomerService.SearchForReport(Filters, Settings);
            return data;
        }
    }
}