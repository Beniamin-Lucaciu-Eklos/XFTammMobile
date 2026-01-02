using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    public enum ElectricInterruptionStatistics
    {
        TransientVoltageInterruptionsSecs,
        ShortVoltageInterruptionsSecs,     
        LongVoltageInterruptionsSecs,
        TransientVoltageInterruptionsCount,
        ShortVoltageInterruptionsCount,
        LongVoltageInterruptionsCount
    }
}