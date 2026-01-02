using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Firmware.Hes
{
    public static class FirmwareV1HesResolver
    {
        public static IFirmwareV1HesProxy LoadFirmwareV1HexProxy(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow)
        {
            if (plugin != null)
            {
                switch (plugin.Kind)
                {
                    case MdmHesPluginKind.Terranova:
                        return new FirmwareV1TerranovaHesProxy(plugin, uow);
                    default:
                        break;
                }
            }
            return new FirmwareV1TerranovaHesProxy(plugin, uow);
        }
    }
}
