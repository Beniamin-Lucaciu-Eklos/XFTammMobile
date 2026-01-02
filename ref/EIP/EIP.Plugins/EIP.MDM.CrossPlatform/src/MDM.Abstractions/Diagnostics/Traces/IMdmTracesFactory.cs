using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmTracesFactory : ITrnTracesFactory
    {
        new IMdmTraces Build();
    }
}