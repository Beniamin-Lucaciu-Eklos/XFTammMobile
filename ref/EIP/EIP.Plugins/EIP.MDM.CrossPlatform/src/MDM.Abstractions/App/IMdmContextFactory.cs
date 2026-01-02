using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.App
{
    public interface IMdmContextFactory
    {
        IMdmContext Create(string eipIdn);
    }
}