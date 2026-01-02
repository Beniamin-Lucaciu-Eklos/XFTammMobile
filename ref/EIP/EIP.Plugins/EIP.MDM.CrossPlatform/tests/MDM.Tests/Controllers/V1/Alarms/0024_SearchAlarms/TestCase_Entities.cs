using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.Alarms
{
    public static class DeviceDataOutput
    {
        public static ExpectedOutput DataOutput_1 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19860625",
            Category = MdmAlarmCategory.Communications,
            DeviceSerialNumber = "UIT19860625",
            HesProtocolCode = DeviceHesProtocolCode.EMH,
            PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricProduction,
            ElectricMeterCategory = MdmMeterCategoryForElectricServiceKind.GME,
            Severity = MdmAlarmSeverity.High,
            Source = MdmAlarmSource.Device,
            Value = MdmAlarmValue.FailedDeviceCommunications,
            Status = MdmAlarmStatus.Solved
        };

        public static ExpectedOutput DataOutput_2 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19860726",
            Category = MdmAlarmCategory.Consumption,
            DeviceSerialNumber = "TIT19860726",
            HesProtocolCode = DeviceHesProtocolCode.PAFAL,
            PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
            ElectricMeterCategory = MdmMeterCategoryForElectricServiceKind.GME,
            Severity = MdmAlarmSeverity.Low,
            Source = MdmAlarmSource.Measurement,
            Value = MdmAlarmValue.DaysWithoutConsumption,
            Status = MdmAlarmStatus.ToBeSolved
        };

        public static ExpectedOutput DataOutput_3 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19880214",
            Category = MdmAlarmCategory.Communications,
            DeviceSerialNumber = "NIT19880214",
            HesProtocolCode = DeviceHesProtocolCode.CEWE,
            PhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
            ElectricMeterCategory = MdmMeterCategoryForElectricServiceKind.GME,
            Severity = MdmAlarmSeverity.Low,
            Source = MdmAlarmSource.Device,
            Value = MdmAlarmValue.MissingDeviceCommunications,
            Status = MdmAlarmStatus.OngoingResolution
        };
    }
}