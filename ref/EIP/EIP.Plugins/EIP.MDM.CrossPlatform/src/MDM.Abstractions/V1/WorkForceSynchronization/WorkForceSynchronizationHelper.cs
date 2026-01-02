using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization
{
    public static class WorkForceSynchronizationHelper
    {
        public static MdmOperationalUnitKind? MapOperationalUnitKind(WorkForceOperationalUnitKind uoKind)
        {
            MdmOperationalUnitKind? result = null;

            switch (uoKind)
            {
                case WorkForceOperationalUnitKind.Internal:
                    result = MdmOperationalUnitKind.Internal;
                    break;
                case WorkForceOperationalUnitKind.External:
                    result = MdmOperationalUnitKind.External;
                    break;
            }

            return result;
        }
    }
}
