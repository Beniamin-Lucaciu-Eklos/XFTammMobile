using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class CustomerManagementOrderRequestCreateSampleData
    {
        public static readonly string DefaultCompanyCode = "00D4";
        public static readonly string DefaultSupplyPointCode = "IT005E00053283";
        public static readonly string DefaultMeterSerialNumber = "08T9M5C2416604029";
        public static readonly string DefaultTariffCode = "TARCODDEF";
        public static readonly string DefaultDeviceDisplayCode = "DISPCODE1";

        public static readonly DateTime DefaultWorkOrderStartDate = new DateTime(2019, 11, 1, 0, 0, 0);
        public static readonly DateTime DefaultWorkOrderDueDate = new DateTime(2019, 12, 1, 0, 0, 0);

        public string TestName { get; set; }
        public string CompanyInternalId { get; set; }
        public string SupplyPointCode { get; set; }
        public string MeterSerialNumber { get; set; }
        public string WorkOrderCode { get; set; }
        public string CommandCode { get; set; }
        public DateTime? WorkOrderStartDate { get; set; }
        public DateTime WorkOrderDueDate { get; set; }
        public uint? PrimaryElementRatioTransformer { get; set; }
        public uint? SecondaryElementRatioTransformer { get; set; }
        public uint? EngagedPowerT1 { get; set; }
        public uint? EngagedPowerT2 { get; set; }
        public uint? EngagedPowerT3 { get; set; }
        public uint? EngagedPowerT4 { get; set; }
        public uint? EngagedPowerT5 { get; set; }
        public uint? EngagedPowerT6 { get; set; }
        public uint? AvailablePowerT1 { get; set; }
        public uint? AvailablePowerT2 { get; set; }
        public uint? AvailablePowerT3 { get; set; }
        public uint? AvailablePowerT4 { get; set; }
        public uint? AvailablePowerT5 { get; set; }
        public uint? AvailablePowerT6 { get; set; }
        public uint? MaximumProducedPower { get; set; }
        public bool? DisconnectableSupply { get; set; }
        public string TariffCode { get; set; }
        public uint? LoadProfileSamplingFrequency { get; set; }
        public string CalendarCode { get; set; }
        public uint? ReadingDay { get; set; }
        public uint? ReadingMonth { get; set; }
        public uint? ReadingRecurrence { get; set; }
        public bool? BidirectionalSupply { get; set; }
        public uint? ReductionFactor { get; set; }
        public MdmSupplyStatus? SupplyStatus { get; set; }
        public uint? NumberOfTokenValidityDays { get; set; }
        public MdmDeviceLanguage? DeviceDisplayLanguage { get; set; }
        public string DeviceDisplayCode { get; set; }
        public Type ExpectedType { get; set; }
        public string CompanyCode { get; set; }
        public MdmWorkOrderExecutionMode? WorkOrderExecutionMode { get; set; }
        public MdmWorkOrderExecutionModeStrategy? WorkOrderExecutionModeStrategy { get; set; }
        public string SupplyPointGroup { get; set; }
        public WorkForceOrderInfoV1 WorkForceInfo { get; set; }

        public override string ToString()
        {
            return $"TestName:{TestName} - WorkOrderCode:{WorkOrderCode} - ExpectedType:{ExpectedType}";
        }
    }
}
