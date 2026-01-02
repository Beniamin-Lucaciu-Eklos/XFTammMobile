using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator
{
    public class InternalOperatorForTammSynchronizationV1 : ICoreTablesSynchronizationFields
    {
        public string Description { get; set; }

        public List<WorkForceOperationalUnitMainInfoV1> OperationalUnits { get; set; }

        public string Email { get; set; }

        public string ConvertToLiteral()
        {
            var opUnitIds = string.Empty;
            if (!OperationalUnits.IsNullOrEmpty())
            {
                opUnitIds = OperationalUnits.Select(item => item.Id).SafeJoin(",");
            }
            return @$"{Description}|{opUnitIds}|{Email}";
        }
    }
}
