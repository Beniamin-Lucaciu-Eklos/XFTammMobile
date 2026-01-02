using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public enum WorkForceActivityOrigin
    {
        [DBValue("A2A")]
        AppToApp,
        [DBValue("MDM")]
        Mdm,
        [DBValue("APP")]
        App
    }

    public enum WorkForceActivityStatus
    {
        [DBValue("Hidden")]
        Hidden,
        [DBValue("New")]
        New,
        [DBValue("Completed")]
        Completed,
        [DBValue("Failed")]
        Failed,
        [DBValue("WithDrawal")]
        WithDrawal
    }

    public class DbWorkForceActivity : ITrnSelectService
    {
        public string Id { get; set; }

        public string ExternalId { get; set; }

        public string Code { get; set; }

        public WorkForceActivityOrigin Origin { get; set; }

        public string SupplyPointCode { get; set; }

        public string DeviceSerialNumber { get; set; }

        public string OperatorId { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime CreationDate { get; set; }

        private string _workOrderData;
        public string WorkOrderData
        {
            get { return _workOrderData; }
            set
            {
                _workOrderData = value;
                WorkOrder = _workOrderData.TryDeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default, null);
            }
        }

        [Load(false)]
        public TammMobileWorkOrderV1 WorkOrder { get; private set; }

        [Load(false)]
        public string WorkOrderDescription { get; set; }

        private string _outcomeData;
        public string OutcomeData
        {
            get { return _outcomeData; }
            set
            {
                _outcomeData = value;
                OutcomeActivities = _outcomeData.TryDeserializeJson<List<TammMobileActivityOutcomeV1>>(TrnJsonSettings.Default, null);
            }
        }

        [Load(false)]
        public List<TammMobileActivityOutcomeV1> OutcomeActivities { get; private set; }

        public WorkForceActivityStatus Status { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? SentDate { get; set; }

        public string LinkedExternalId { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DueDate { get; set; }

        public string NotesForOperator { get; set; }

        public string OperatorNotes { get; set; }

        [Load(false)]
        public bool IsSelected { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(ExternalId), ExternalId)
                        .Add(nameof(LinkedExternalId), LinkedExternalId)
                        .Add(nameof(SupplyPointCode), SupplyPointCode)
                        .Add(nameof(Code), Code)
                        .Add(nameof(DeviceSerialNumber), DeviceSerialNumber)
                        .Add(nameof(Status), Status);
        }
    }
}