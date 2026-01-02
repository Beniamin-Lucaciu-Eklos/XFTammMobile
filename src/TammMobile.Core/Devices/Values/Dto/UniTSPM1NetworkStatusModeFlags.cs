using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum DLMSPM1NetworkStatusMode
    {
        RFMode,
        TransmissioneMassimaPotenza,
        TransmissioneMinimaPotenza,
        Orfano,
        InAffilazione,
        Riservato1,
        Riservato2,
        Riservato3,
    }

    public enum DLMSPM1OrphanNetworkStatusMode
    {
        Active,
        Inactive
    }

    public class UniTSPM1NetworkStatusModeFlags : TrnEnumFlagsDictionary<DLMSPM1NetworkStatusMode>
    {
        public UniTSPM1NetworkStatusModeFlags() { }

        public UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode mode, bool val)
        {
            SetFlag(mode, val);
        }
    }
}
