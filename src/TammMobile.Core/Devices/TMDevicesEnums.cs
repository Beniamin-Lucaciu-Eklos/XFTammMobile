using DBEnum;
using System;

namespace TammMobile.Core.Devices
{
    [Flags]
    public enum ProtocolVersion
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

        DLMS_UNITS_IM = 1 << 6,
        DLMS_UNITS_IM_SAMGAS = 1 << 7,
        DLMS_UNITS_IM_METERITALIA = 1 << 8,
        DLMS_UNITS_MG_ZENNER = 1 << 9,
        DLMS_UNITS_IM_TIESSE = 1 << 10,
        DLMS_UNITS_IM_SSM_ICON_250_LTE = 1 << 11,
        DLMS_UNITS_MG_SICONIA = 1 << 12,
        DLMS_UNITS_MG_METERSIT = 1 << 13,
        DLMS_UNITS_MG_WATERTECH = 1 << 14,
        DLMS_LLSCP_ITRON_CORUS = 1 << 15,
        DLMS_LLSCP_ITRON_GALLUS = 1 << 16,
        DLMS_LLSCP_JANZ = 1 << 17,
        DLMS_LLSCP_ISKRA = 1 << 18,
        DLMS_LLSCP_ACTARIS = 1 << 19,
        DLMS_LLSCP_LANDISGYR = 1 << 20,
        DLMS_LLSCP_ITRON_GALLUS_NET = 1 << 21,
        DLMS_UNITS_MG_AEM = 1 << 22,
        DLMS_UNITS_IM_DIGICOM = 1 << 23,

        DLMS_ANY_UNITS = DLMS_UNITS_IM | DLMS_UNITS_IM_SAMGAS | DLMS_UNITS_IM_METERITALIA | DLMS_UNITS_MG_ZENNER | DLMS_UNITS_IM_TIESSE | DLMS_UNITS_IM_SSM_ICON_250_LTE | DLMS_UNITS_MG_SICONIA
                         | DLMS_UNITS_MG_METERSIT | DLMS_UNITS_MG_WATERTECH | DLMS_LLSCP_ITRON_GALLUS_NET | DLMS_UNITS_MG_AEM | DLMS_UNITS_IM_DIGICOM,

        DLMS_ANY = DLMS_UNITS_IM | DLMS_UNITS_IM_SAMGAS | DLMS_UNITS_IM_METERITALIA | DLMS_UNITS_MG_ZENNER | DLMS_UNITS_IM_TIESSE | DLMS_UNITS_IM_SSM_ICON_250_LTE | DLMS_UNITS_MG_SICONIA
                   | DLMS_UNITS_MG_METERSIT | DLMS_UNITS_MG_WATERTECH | DLMS_LLSCP_ITRON_CORUS | DLMS_LLSCP_ITRON_GALLUS | DLMS_LLSCP_JANZ | DLMS_LLSCP_ITRON_GALLUS_NET
                   | DLMS_UNITS_MG_AEM | DLMS_UNITS_IM_DIGICOM,

        DLMS_LLSCP = DLMS_LLSCP_ITRON_GALLUS | DLMS_LLSCP_JANZ | DLMS_LLSCP_ISKRA | DLMS_LLSCP_ACTARIS | DLMS_LLSCP_LANDISGYR,
        DLMS_UNITS_MG = DLMS_UNITS_MG_SICONIA | DLMS_UNITS_MG_METERSIT | DLMS_UNITS_MG_WATERTECH | DLMS_UNITS_MG_ZENNER | DLMS_UNITS_MG_AEM,
        DLMS_SHORT_NAME = DLMS_LLSCP_LANDISGYR,

        IEC21_62056,
        IEC21_METERSIT,
        IEC21_METERSIT_SIMULATOR,
        IEC21_CEWE,
        IEC21_CEWE_SIMULATOR,
        IEC21_SIEMENS,
        IEC21_ELSTER,
        IEC21_LANDISGYR,

        NFC_FIORENTINI
    }

    public enum TMManufacturer
    {
        [DBValue("UNDEFINED")]
        UNDEFINED,
        [DBValue("SAMGAS")]
        SAMGAS,
        [DBValue("TEXNOPARK")]
        TEXNOPARK,
        [DBValue("FIORENTINI")]
        FIORENTINI,
        [DBValue("DIGICOM")]
        DIGICOM,
        [DBValue("AEM")]
        AEM,
        [DBValue("ITRON")]
        ITRON,
        [DBValue("METERITALIA")]
        METERITALIA,
        [DBValue("METERSIT")]
        METERSIT,
        [DBValue("CW")]
        CEWE,
        [DBValue("TIESSE")]
        TIESSE,
        [DBValue("ELGAS")]
        ELGAS,
        [DBValue("LANDISGYR")]
        LANDISGYR,
        [DBValue("CPLCONCORDIA")]
        CPLCONCORDIA,
        [DBValue("TECNOSYSTEM")]
        TECNOSYSTEM,
        [DBValue("MENOWATT")]
        MENOWATT,
        [DBValue("FAST")]
        FAST,
        [DBValue("METRIX")]
        METRIX,
        [DBValue("SACOFGAS")]
        SACOFGAS,
        [DBValue("TERRANOVA")]
        TERRANOVA,
        [DBValue("HPMETER")]
        HPMETER,
        [DBValue("JANZ")]
        JANZ,
        [DBValue("ISKRA")]
        ISKRA,
        [DBValue("ACTARIS")]
        ACTARIS,
        [DBValue("SIEMENS")]
        SIEMENS,
        [DBValue("EMH")]
        EMH,
        [DBValue("ELSTER")]
        ELSTER,
        [DBValue("Smpr")]
        Smpr,
        [DBValue("ZENNER")]
        ZENNER,
        [DBValue("MIT")]
        SICONIA,
        [DBValue("WATERTECH")]
        WATERTECH,
        [DBValue("DED")]
        DED,
    }

    public enum TMDisconnectableSupply
    {
        Allowed,
        NotAllowed
    }
}