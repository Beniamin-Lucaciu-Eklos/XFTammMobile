using DBEnum;

namespace JmsClient
{
    public enum WorkOrderType
    {
        [DBValue("ATT")]
        ATT,
        [DBValue("DIS")]
        DIS,
        [DBValue("VDC")]
        VDC,
        [DBValue("VOL")]
        VOL,
        [DBValue("RIP")]
        RIP,
        [DBValue("LCC")]
        LCC,
        [DBValue("LPC")]
        LPC,
        [DBValue("LPP")]
        LPP,
        [DBValue("RPM")]
        RPM,
        [DBValue("DPM")]
        DPM,
        [DBValue("APM")]
        APM,
        [DBValue("INS")]
        INS,
        [DBValue("RIM")]
        RIM,
        [DBValue("SPO")]
        SPO,
        [DBValue("Cancel a Request")]
        Cancel,
    }

    public enum TariffCode
    {
        [DBTags("edyna")]
        [DBValue("EDYM3FM")]
        EDYM3FM,
        [DBTags("edyna")]
        [DBValue("EDYB3FM")]
        EDYB3FM,
    }
}
