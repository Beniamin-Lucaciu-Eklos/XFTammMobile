using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public class InternalWorkforceOperatorConfigurationTriggerInfo
    {
        public string Id { get; set; }
        public string ExternalId { get; set; }
    }

    public class InternalWorkforceOperatorCreateTriggerInfo : InternalWorkforceOperatorConfigurationTriggerInfo
    {
        public string Description { get; set; }

        public string Email { get; set; }

        public List<WorkForceOperationalUnitMainInfoV1> OperationalUnits { get; set; }
    }

    public class InternalWorkforceOperatorDeleteTriggerInfo : InternalWorkforceOperatorConfigurationTriggerInfo
    {
        public string OldDescription { get; set; }
        public List<WorkForceOperationalUnitMainInfoV1> OldOperationalUnits { get; set; }
        public string OldEmail { get; set; }
    }

    public class InternalWorkforceOperatorUpdateTriggerInfo : InternalWorkforceOperatorConfigurationTriggerInfo
    {
        public string OldDescription { get; set; }
        public string Description { get; set; }

        public List<WorkForceOperationalUnitMainInfoV1> OldOperationalUnits { get; set; }
        public List<WorkForceOperationalUnitMainInfoV1> OperationalUnits { get; set; }

        public string OldEmail { get; set; }
        public string Email { get; set; }
    }
}
