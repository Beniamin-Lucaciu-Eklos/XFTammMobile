using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class InternalErpNotificationV1 : ErpNotificationMainInfoV1
    {
        public MdmErpNotificationStatus Status { get; set; }

        public string CompanyId { get; set; }

        public string SupplyPointMeterId { get; set; }

        public string DeviceId { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime? SendDate { get; set; }

        public string Raw { get; set; }

        public string OutcomeReceived { get; set; }

        public string ProcessingMarker { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Raw), Raw)
                .Add(nameof(SupplyPointMeterId), SupplyPointMeterId)
                .Add(nameof(DeviceId), DeviceId)
                .Add(nameof(CreationDate), CreationDate)
                .AddIf(() => nameof(SendDate), SendDate);
        }
    }
}