using DBEnum;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class)]
    public enum AbbyAlarmKind
    {
        [DBValue("B")]
        BatteryLevel1,

        [DBValue("2")]
        BatteryLevel2,

        [DBValue("G")]
        Signal,

        [DBValue("C")]
        CommunicationError,

        [DBValue("N")]
        CommunicationProblem,

        [DBValue("M")]
        NeverCommunicating,

        [DBValue("S")]
        Event,

        [DBValue("P")]
        AbnormalConsumption,

        [DBValue("I")]
        ConsumptionDisconnectedUser,

        [DBValue("U")]
        UserWithoutConsumption,
    }
}