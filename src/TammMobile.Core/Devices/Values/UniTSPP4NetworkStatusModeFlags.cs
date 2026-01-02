using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum UniTSPP4NetworkStatusMode
    {
        None = 0x0,
        RfMode = 0x1,
        NetworkAttachError = 0x2,
        SacConnection = 0x4,
        Orphan = 0x8,
        StrategyBit4 = 0x10,
        StrategyBit5 = 0x20,
        LocalCommunication = 0x40,
        CommunicationTimeout = 0x80
    }

    public enum UniTSPP4NetworkStrategy
    {
        Normal,
        Disconnected,
        Orphan,
        Unknown
    }

    public class UniTSPP4NetworkStatusModeFlags : TrnEnumFlagsDictionary<UniTSPP4NetworkStatusMode>
    {
        public UniTSPP4NetworkStatusModeFlags() { }

        public UniTSPP4NetworkStatusModeFlags(UniTSPP4NetworkStatusMode mode, bool val)
        {
            SetFlag(mode, val);
        }

        public UniTSPP4NetworkStrategy GetUniTSPP4NetworkStrategy(bool strategyBit4, bool strategyBit5)
        {
            if (IsStrategyS00(strategyBit4, strategyBit5))
                return UniTSPP4NetworkStrategy.Normal;

            if (IsStrategyS01(strategyBit4, strategyBit5))
                return UniTSPP4NetworkStrategy.Disconnected;

            if (IsStrategyS02(strategyBit4, strategyBit5))
                return UniTSPP4NetworkStrategy.Orphan;

            return UniTSPP4NetworkStrategy.Unknown;
        }

        private bool IsStrategyS00(bool strategyBit4, bool strategyBit5)
        {
            return !strategyBit4 && !strategyBit5;
        }

        private bool IsStrategyS01(bool strategyBit4, bool strategyBit5)
        {
            //bit4 = 1 && bit5 = 0
            return strategyBit4 && !strategyBit5;
        }

        private bool IsStrategyS02(bool strategyBit4, bool strategyBit5)
        {
            //bit4 = 0 && bit5 = 1
            return !strategyBit4 && strategyBit5;
        }
    }
}
