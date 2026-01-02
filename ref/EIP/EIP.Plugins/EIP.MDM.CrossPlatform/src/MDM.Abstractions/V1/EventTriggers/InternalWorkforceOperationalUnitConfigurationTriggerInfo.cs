using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public class InternalWorkforceOperationalUnitConfigurationTriggerInfo
    {
        public string Id { get; set; }
        public string ExternalId { get; set; }
    }

    public class InternalWorkforceOperationalUnitCreateTriggerInfo : InternalWorkforceOperationalUnitConfigurationTriggerInfo
    {
        public string Description { get; set; }

        public WorkForceOperationalUnitKind Kind { get; set; }
    }

    public class InternalWorkforceOperationalUnitDeleteTriggerInfo : InternalWorkforceOperationalUnitConfigurationTriggerInfo
    {
        public string OldDescription { get; set; }
        public WorkForceOperationalUnitKind OldKind { get; set; }
    }

    public class InternalWorkforceOperationalUnitUpdateTriggerInfo : InternalWorkforceOperationalUnitConfigurationTriggerInfo
    {
        public string Description { get; set; }

        public WorkForceOperationalUnitKind Kind { get; set; }

        public string OldDescription { get; set; }

        public WorkForceOperationalUnitKind OldKind { get; set; }
    }
}
