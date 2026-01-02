using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Supply status
    /// </summary>
    public enum MdmSupplyStatus
    {
        Activated,
        Disconnected
    }

    /// <summary>
    /// Device display message mode
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceDisplayMessageMode
    {
        [DBValue("V")]
        Visualization,
        [DBValue("C")]
        Configuration,
    }

    /// <summary>
    /// Device Language
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum MdmDeviceLanguage
    {
        en_US,
        it_IT,
        en_UK,
        de_DE,
        es_ES,
        ca_ES,
    }
}