using System;
using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{

    public enum MassiveWorkForceDataReadingOrderStatus
    {
        [DBValue("Hidden")]
        Hidden,
        [DBValue("New")]
        New,
        [DBValue("Cancelled")]
        Cancelled,
        [DBValue("Partial")]
        Partial,
        [DBValue("Failed")]
        Failed,
        [DBValue("Completed")]
        Completed,
    }

    public class DbMassiveWorkForceDataReadingOrder
    {
        [Load(true)]
        [IdentityColumn()]
        public string Id { get; set; }

        [Load(true)]
        public string ExternalId { get; set; }

        [Load(true)]
        public string ExternalCode { get; set; }

        [Load(true)]
        public MdmServiceKind Service { get; set; }

        [Load(true)]
        public MdmMassiveWorkForceDataReadingOrderExecutionMode ExecutionMode { get; set; }

        [Load(true)]
        public string OperatorId { get; set; }

        private string _workOrderData;

        [Load(true)]
        public string WorkOrderData
        {
            get { return _workOrderData; }
            set
            {
                _workOrderData = value;
                WorkOrder = _workOrderData.TryDeserializeJson<WfmMassiveWorkForceDataReadingOrderV1>(TrnJsonSettings.Default, null);
            }
        }

        [Load(false)]
        public WfmMassiveWorkForceDataReadingOrderV1 WorkOrder { get; private set; }


        [Load(true)]
        public MassiveWorkForceDataReadingOrderStatus Status { get; set; }

        [Load(true)]
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? SentDate { get; set; }

        [Load(true)]
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DueDate { get; set; }

        [Load(true)]
        public string NotesForOperator { get; set; }

        [Load(true)]
        public string OperatorNotes { get; set; }

        [Load(true)]
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime CreationDate { get; set; }

        [Load(true)]
        public double PercentageCompletionThreshold { get; set; }

        [Load(false)]
        public bool IsSelected { get; set; }
    }
}
