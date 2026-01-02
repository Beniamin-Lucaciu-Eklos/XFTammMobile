using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication._0001_MonthlyCommunications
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
        public WebDeviceCommunicationPeriodInfoV1Filters filters { get; set; }
        public List<ExpectedOutput> ExpectedDevicesCommunications { get; set; }
    }

    public class ExpectedDayCommunications : List<KeyValuePair<int, string>>
    {
        private int[] expectedMonthlyDaysCommunications { get; set; }

        public ExpectedDayCommunications(string[] communications)
        {
            expectedMonthlyDaysCommunications = new int[] { 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28 };

            int index = 0;

            expectedMonthlyDaysCommunications.Each(x =>
            {
                Add(new KeyValuePair<int, string>(x, communications[index]));
                index++;
            });
        }
    }

    public class ExpectedOutput
    {
        public string SupplyPointCode { get; set; }
        public MdmPhysicalDeliveryPointsCategory? MdmPhysicalDeliveryPointsCategory { get; set; }
        public string DeviceSerialNumber { get; set; }
        public MdmMeterCategoryForElectricServiceKind? MdmMeterCategoryForElectricServiceKind { get; set; }
        public string Protocol { get; set; }
        public List<KeyValuePair<int, string>> ExpectedDayCommunications { get; set; }
        public List<KeyValuePair<int, string>> ActualDayCommunicationsCount { get; set; }

        public ExpectedOutput Clone()
        {
            return new ExpectedOutput
            {
                SupplyPointCode = SupplyPointCode,
                MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory,
                DeviceSerialNumber = DeviceSerialNumber,
                MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind,
                Protocol = Protocol,
                ExpectedDayCommunications = ExpectedDayCommunications,
                ActualDayCommunicationsCount = ActualDayCommunicationsCount,
            };
        }
    }
}