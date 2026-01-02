using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Comm.Layers
{
    public enum ConnectionStatus
    {
        Disconnected = 0,
        Disconnecting,
        Connected,
        Connecting,
    }

    public enum PROTValues
    {
        [DBValue("UNDEFINED")]
        UNDEFINED,
        [DBValue("CTR")]
        CTR,
        [DBValue("DLMS")]
        DLMS,
        [DBValue("MODBUS")]
        MODBUS,
        [DBValue("IEC21")]
        IEC21,
        [DBValue("ENIGMA")]
        ENIGMA,
    }

    [Flags]
    public enum ProtocolVersions
    {
        UNDEFINED = 0x0,

        CTR_V2 = 1,
        CTR_V2_PF = 1 << 1,
        CTR_ANY_V2 = CTR_V2 | CTR_V2_PF,

        CTR_V8 = 1 << 2,
        CTR_V8_PF = 1 << 3,
        CTR_V8_CPL = 1 << 4,
        CTR_V8_TS = 1 << 5,
        CTR_ANY_V8 = CTR_V8 | CTR_V8_PF | CTR_V8_CPL | CTR_V8_TS,

        DLMS_UNITS = 1 << 6,
        DLMS_UNITS_METERITALIA = 1 << 7,
        DLMS_UNITS_TIESSE = 1 << 8,
        DLMS_ITRON_CORUS = 1 << 9,
        DLMS_LLSCP_ITRON_GALLUS = 1 << 10,
        DLMS_LLSCP_JANZ = 1 << 11,
        DLMS_ANY_UNITS = DLMS_UNITS | DLMS_UNITS_METERITALIA | DLMS_UNITS_TIESSE,
        DLMS_ANY = DLMS_UNITS | DLMS_UNITS_METERITALIA | DLMS_UNITS_TIESSE | DLMS_ITRON_CORUS | DLMS_LLSCP_ITRON_GALLUS | DLMS_LLSCP_JANZ,
        DLMS_LLSCP = DLMS_LLSCP_ITRON_GALLUS | DLMS_LLSCP_JANZ,
    }
}
