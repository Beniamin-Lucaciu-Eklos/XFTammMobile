using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnOperationKind
    {
        [DBValue("E")]
        Export,
        [DBValue("I")]
        Import
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum TrnOperationStatus
    {
        [DBValue("A")]
        Waiting,

        [DBValue("I")]
        Processing,

        [DBValue("E")]
        ProcessedWithError,

        [DBValue("X")]
        ProcessedWithSuccess,

        [DBValue("D")]
        Canceled,
    }
}