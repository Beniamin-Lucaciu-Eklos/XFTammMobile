using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WfmWorkOrderRequestV1Builder
    {
        public WfmWorkOrderRequestV1Builder(TrnDtoSettings dtoSettings)
            : this(null, null, null, null, dtoSettings)
        {
        }

        public WfmWorkOrderRequestV1Builder(MdmServiceKind? service, string supplyPointCode, string serialNumber, string externalCompanyCode, TrnDtoSettings dtoSettings)
        {
            DtoSettings = dtoSettings;
            Value = new WfmWorkOrderRequestV1();
            SetupDefaultSampleValue(service, supplyPointCode, serialNumber, externalCompanyCode);
        }

        private void SetupDefaultSampleValue(MdmServiceKind? service, string supplyPointCode, string serialNumber, string externalCompanyCode)
        {
            Value.RequestId = SampleStorage.SampleGuid1.ToString();
            Value.SupplyPointCode = supplyPointCode;
            Value.DeviceSerialNumber = serialNumber;
            Value.ExternalCompanyCode = externalCompanyCode;
            Value.Service = service;
            Value.OperatorDescription = SampleStorage.Dto.FirstName;
        }

        public WfmWorkOrderRequestV1 Value { get; }

        public TrnDtoSettings DtoSettings { get; }

        public static implicit operator WfmWorkOrderRequestV1(WfmWorkOrderRequestV1Builder builder) => builder.Value;
    }
}