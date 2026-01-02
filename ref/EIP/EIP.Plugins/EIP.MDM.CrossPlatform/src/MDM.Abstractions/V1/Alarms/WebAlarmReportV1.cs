using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmReportV1: ITrnDto, IWebAlarmBaseInfoV1
    {
        /// <summary>
        /// id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public WebDeviceReducedV1 Device { get; set; }

        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// SupplyPoint
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public WebSupplyPointReducedV1 SupplyPoint { get; set; }

        /// <summary>
        /// SupplyPointCustomer
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCustomer)]
        public string SupplyPointCustomer { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmAlarmSource> Source { get; set; }

        /// <summary>
        /// Category
        /// </summary>
        [TrnMap(MdmProperty.Category)]
        public TrnEnum<MdmAlarmCategory> Category { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public int Value { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Severity
        /// </summary>
        [TrnMap(MdmProperty.Severity)]
        public TrnEnum<MdmAlarmSeverity> Severity { get; set; }

        /// <summary>
        /// FurtherInfo
        /// </summary>
        [TrnMap(MdmProperty.FurtherInfo)]
        public WebAlarmFurtherInfoV1 FurtherInfo { get; set; }

        /// <summary>
        /// PhysicalDeliveryPointsCategory
        /// </summary>
        [TrnMap(MdmProperty.PhysicalDeliveryPointsCategory)]
        public TrnEnum<MdmPhysicalDeliveryPointsCategory> PhysicalDeliveryPointsCategory { get; set; }

        /// <summary>
        /// StartDate
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// EndDate
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// LastOccurenceDate
        /// </summary>
        [TrnMap(MdmProperty.LastOccurenceDate)]
        public DateTime LastOccurenceDate { get; set; }

        /// <summary>
        /// OccurencesCount
        /// </summary>
        [TrnMap(MdmProperty.OccurencesCount)]
        public int? OccurencesCount { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmAlarmStatus> Status { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }
      
    }
}