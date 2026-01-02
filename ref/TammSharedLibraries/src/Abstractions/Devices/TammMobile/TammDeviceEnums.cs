using DBEnum;

namespace Terranova.Tamm.Abstractions.Devices.TammMobile
{
    public enum TammMobileDeviceProtocolKind
    {
        Undefined = -1,
        EnelSmpr = 0,
        Dlms = 1,
        Ctr = 2,
        Iec = 3,
        Modbus = 4,
        Enigma = 5,
        FiorentiniNfc = 6,
    }

    public enum TammMobileDeviceManufacturerKind
    {
        [DBValue("UNDEFINED")]
        Undefined,
        [DBValue("ENEL")]
        Enel,
        [DBValue("SAMGAS")]
        Samgas,
        [DBValue("TEXNOPARK")]
        Texnopark,
        [DBValue("FIORENTINI")]
        Fiorentini,
        [DBValue("DIGICOM")]
        Digicom,
        [DBValue("AEM")]
        Aem,
        [DBValue("ITRON")]
        Itron,
        [DBValue("METERITALIA")]
        Meteritalia,
        [DBValue("METERSIT")]
        Metersit,
        [DBValue("CW")]
        Cewe,
        [DBValue("TIESSE")]
        Tiesse,
        [DBValue("ELGAS")]
        Elgas,
        [DBValue("LANDISGYR")]
        LandisGyr,
        [DBValue("EMH_LZQJ")]
        EmhLZQJ,
        [DBValue("CPLCONCORDIA")]
        CplConcordia,
        [DBValue("TECNOSYSTEM")]
        Tecnosystem,
        [DBValue("MENOWATT")]
        Menowatt,
        [DBValue("FAST")]
        Fast,
        [DBValue("METRIX")]
        Metrix,
        [DBValue("SACOFGAS")]
        SacofGas,
        [DBValue("TERRANOVA")]
        Terranova,
        [DBValue("HPMETER")]
        HPMeter,
        [DBValue("JANZ")]
        Janz,
        [DBValue("WATERTECH")]
        WaterTech,
    }

    public enum TammMobileDeviceElectricConnectionKind
    {
        Unknown,
        Direct,
        SemiDirect,
    }

    public enum TammMobileStatusWordStringRawContentFormat
    {
        Tamm,
        Enel,
    }

    public enum TammMobileDeviceCommunicationStringRawContentFormat
    {
        Wide,
        Compact,
    }

    public enum TammMobileLoadProfilesRawContentFormat
    {
        Compact,
    }
}
