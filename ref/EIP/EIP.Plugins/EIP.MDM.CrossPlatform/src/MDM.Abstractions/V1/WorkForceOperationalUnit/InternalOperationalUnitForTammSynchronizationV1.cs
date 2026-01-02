using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit
{
    public class InternalOperationalUnitForTammSynchronizationV1 : ICoreTablesSynchronizationFields
    {
        public string Description { get; set; }

        public WorkForceOperationalUnitKind Kind { get; set; }

        public string ConvertToLiteral()
        {
            return @$"{Description}|{Kind}";
        }
    }
}
