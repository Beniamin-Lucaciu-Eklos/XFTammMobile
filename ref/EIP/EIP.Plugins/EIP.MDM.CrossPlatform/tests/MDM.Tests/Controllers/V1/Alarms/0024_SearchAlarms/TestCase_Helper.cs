using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.Alarms
{
    public static class TestCaseHelper
    {
        public static T ChangeMemberDataProperties<T>(this T memberData, Action<T> MeberDataProperties) where T : class
        {
            MeberDataProperties(memberData);
            return memberData;
        }
    }

    public class MemberData
    {
        public string description { get; set; }
        public WebAlarmV1Filters filters { get; set; }
        public List<ExpectedOutput> ExpectedOutput { get; set; }
    }

    public class ExpectedOutput
    {
        public string SupplyPointCode { get; set; }
        public MdmAlarmCategory Category { get; set; }
        public string DeviceSerialNumber { get; set; }
        public string HesProtocolCode { get; set; }
        public uint Value { get; set; }
        public MdmPhysicalDeliveryPointsCategory PhysicalDeliveryPointsCategory { get; set; }
        public MdmMeterCategoryForElectricServiceKind ElectricMeterCategory { get; set; }
        public MdmAlarmSource Source { get; set; }
        public MdmAlarmStatus Status { get; set; }
        public MdmAlarmSeverity Severity { get; set; }

        public ExpectedOutput Clone()
        {
            return new ExpectedOutput
            {
                SupplyPointCode = SupplyPointCode,
                Category = Category,
                DeviceSerialNumber = DeviceSerialNumber,
                HesProtocolCode = HesProtocolCode,
                Value = Value,
                PhysicalDeliveryPointsCategory = PhysicalDeliveryPointsCategory,
                Source = Source,
                Status = Status,
                Severity = Severity
            };
        }
    }
}