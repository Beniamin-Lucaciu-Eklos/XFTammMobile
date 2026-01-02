using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XCHANGELOG;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwChangeLogs
{
    public static class SwChangeLogV1MappingHelper
    {
        public static SwChangeLogV1 MapSwChangeLogV1(XCHANGELOG xchangelog, ITrnContext context)
        {
            return new SwChangeLogV1()
            {
                Application = xchangelog.APPN.Wrap(context),
                Date = xchangelog.DTA,
                Version = xchangelog.VER,
                DeploymentDate = xchangelog.DTR,
                Note = xchangelog.NTE,
                RequiredSwModule = null //TODO(Lucio) Passare SwModuleV1
            };
        }
    }
}