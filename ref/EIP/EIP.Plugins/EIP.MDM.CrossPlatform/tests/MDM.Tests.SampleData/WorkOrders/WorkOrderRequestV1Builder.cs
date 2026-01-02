using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.WorkOrders
{
    public partial class WorkOrderRequestV1Builder
    {
        public WorkOrderRequestV1Builder(TrnDtoSettings dtoSettings)
            : this(null, null, null, dtoSettings)
        {
        }

        public WorkOrderRequestV1Builder(MdmServiceKind? service, string supplyPointCode, string serialNumber, TrnDtoSettings dtoSettings)
        {
            DtoSettings = dtoSettings;
            Value = new WorkOrderRequestV1();
            SetupDefaultSampleValue(service, supplyPointCode, serialNumber);
        }

        private void SetupDefaultSampleValue(MdmServiceKind? service, string supplyPointCode, string serialNumber)
        {
            Value.RequestId = SampleStorage.SampleGuid1.ToString();
            Value.ExternalId = "ODL - 3424 - E";
            Value.ExternalActivityCode = "LA00001";
            Value.ExecutionMode = MdmWorkOrderExecutionMode.Remote;
            Value.SupplyPointCode = supplyPointCode;
            Value.DeviceSerialNumber = serialNumber;
            Value.ExternalCompanyCode = SampleStorage.Orm.IDN;
            Value.Service = service;
            Value.DueDate = DateTime.Now.AddDays(3);
            Value.OperatorDescription = SampleStorage.Dto.FirstName;
            Value.ErpCode = MdmErpCode.TerranovaWorkForce;
        }

        public WorkOrderRequestV1 Value { get; }

        public TrnDtoSettings DtoSettings { get; }

        public static implicit operator WorkOrderRequestV1(WorkOrderRequestV1Builder builder) => builder.Value;
    }
}