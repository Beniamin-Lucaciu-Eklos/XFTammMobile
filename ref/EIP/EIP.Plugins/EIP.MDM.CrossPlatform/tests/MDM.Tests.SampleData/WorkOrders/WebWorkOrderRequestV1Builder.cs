using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WebWorkOrderRequestV1Builder
    {
        public WebWorkOrderRequestV1Builder(TrnDtoSettings dtoSettings)
            : this(null, null, null, null, null, dtoSettings)
        {
        }

        public WebWorkOrderRequestV1Builder(MdmServiceKind? service, string supplyPointId, string supplyPointCode, string deviceId, string serialNumber, TrnDtoSettings dtoSettings)
        {
            DtoSettings = dtoSettings;
            Value = new WebWorkOrderRequestV1();
            SetupDefaultSampleValue(service, supplyPointId, supplyPointCode, deviceId, serialNumber);
        }

        private void SetupDefaultSampleValue(MdmServiceKind? service, string supplyPointId, string supplyPointCode, string deviceId, string serialNumber)
        {
            Value.RequestId = SampleStorage.SampleGuid1.ToString();
            Value.ExternalId = "ODL - 3424 - E";
            Value.ExternalActivityCode = "LA00001";
            Value.ExecutionMode = MdmWorkOrderExecutionMode.Remote;
            Value.SupplyPointId = supplyPointId;
            Value.SupplyPointCode = supplyPointCode;
            Value.DeviceId = deviceId;
            Value.DeviceSerialNumber = serialNumber;
            Value.ExternalCompanyCode = SampleStorage.Orm.IDN;
            Value.Service = service;
            Value.DueDate = DateTime.Now.AddDays(3);
            Value.OperatorDescription = SampleStorage.Dto.FirstName;
            Value.ErpCode = MdmErpCode.Tamm;
        }

        public WebWorkOrderRequestV1 Value { get; }

        public TrnDtoSettings DtoSettings { get; }

        public static implicit operator WebWorkOrderRequestV1(WebWorkOrderRequestV1Builder builder) => builder.Value;
    }
}