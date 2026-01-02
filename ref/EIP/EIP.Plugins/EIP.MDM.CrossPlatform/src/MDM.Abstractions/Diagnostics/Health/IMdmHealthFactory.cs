using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmHealthFactory : ITrnHealthFactory
    {
        new IMdmHealth Build();
    }
}