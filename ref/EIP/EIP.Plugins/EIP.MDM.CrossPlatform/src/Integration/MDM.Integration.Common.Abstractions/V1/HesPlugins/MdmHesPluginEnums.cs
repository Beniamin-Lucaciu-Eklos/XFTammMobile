using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmHesPluginKind
    {
        [DBValue("T")]
        Terranova,
        [DBValue("E")]
        EnelTwoBeat,
        [DBValue("A")]
        Atlantica,
        [DBValue("Z")]
        Zecca,
        [DBValue("I")]
        IBM,
    }
}
