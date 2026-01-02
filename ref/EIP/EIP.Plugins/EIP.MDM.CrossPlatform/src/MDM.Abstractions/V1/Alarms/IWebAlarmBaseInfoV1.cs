using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public interface IWebAlarmBaseInfoV1
    {
        string Id { get; set; }
        WebDeviceReducedV1 Device { get; set; }
        CompanyMainInfoV1 Company { get; set; }
        WebSupplyPointReducedV1 SupplyPoint { get; set; }
        string SupplyPointCustomer { get; set; }
        TrnEnum<MdmAlarmSource> Source { get; set; }
        TrnEnum<MdmAlarmCategory> Category { get; set; }
        int Value { get; set; }
        string Description { get; set; }
        TrnEnum<MdmAlarmSeverity> Severity { get; set; }
        WebAlarmFurtherInfoV1 FurtherInfo { get; set; }
        TrnEnum<MdmAlarmStatus> Status { get; set; }
        string Note { get; set; }
        DateTime? EndDate { get; set; }
        DateTime LastOccurenceDate { get; set; }
        TrnEnum<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }
        
    }
}