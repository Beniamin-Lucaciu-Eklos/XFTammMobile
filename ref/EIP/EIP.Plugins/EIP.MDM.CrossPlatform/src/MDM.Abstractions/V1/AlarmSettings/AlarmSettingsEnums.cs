using DBEnum;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public enum MdmAlarmSeverity
    {
        [DBValue("L")]
        Low,
        [DBValue("M")]
        Medium,
        [DBValue("H")]
        High
    }

    public enum MdmAlarmStatus
    {
        [DBValue("N")]
        ToBeSolved,
        [DBValue("O")]
        OngoingResolution,
        [DBValue("S")]
        Solved
    }

    public enum MdmAlarmSource
    {
        [DBValue("D")]
        Device,
        [DBValue("M")]
        Measurement,
        [DBValue("E")]
        Event
    }

    public enum MdmAlarmCategory
    {
        [DBValue("PW")]
        [DBTags("E", "G","H")]
        Power,
        
        [DBValue("SK")]
        [DBTags("E", "G")]
        SecurityKeys,
        
        [DBValue("CL")]
        [DBTags("E","G","H")]
        Clock,
       
        [DBValue("CM")]
        [DBTags("E", "G","H")]
        Communications,

        [DBValue("FG")]
        [DBTags("E", "G")]
        Configurations,

        [DBValue("CN")]
        [DBTags("E", "G")]
        Connection,

        [DBValue("PT")]
        [DBTags("E", "H", "G")]
        Consumption,

        [DBValue("DB")]
        [DBTags("G")]
        Database,

        [DBValue("DG")]
        [DBTags("H", "G")]
        Diagnostics,

        [DBValue("ER")]
        [DBTags("E", "G")]
        ErrorsAndFailures,

        [DBValue("FW")]
        [DBTags("E", "G")]
        Firmware,

        [DBValue("TM")]
        [DBTags("E", "G")]
        Tampering,

        [DBValue("MD")]
        [DBTags("E", "G")]
        Modem,

        [DBValue("NW")]
        [DBTags("G")]
        Network,

        [DBValue("FL")]
        [DBTags("H", "G")]
        Flow,

        [DBValue("PR")]
        [DBTags("G")]
        Pressure,

        [DBValue("MP")]
        [DBTags("G")]
        MetrologicalProblem,

        [DBValue("LB")]
        [DBTags("E", "G")]
        Logbook,

        [DBValue("TE")]
        [DBTags("G")]
        Temperature,

        [DBValue("VA")]
        [DBTags("G")]
        Valve,

        [DBValue("VO")]
        [DBTags("E", "G")]
        Voltage,

        [DBValue("OT")]
        [DBTags("E", "G")]
        Others
    }

    public enum MdmAlarmType
    {
        [DBValue("AEI")]
        ActiveEnergyImport,

        [DBValue("AEE")]
        ActiveEnergyExport,

        [DBValue("MOPHD")]
        MonoPhaseDevice,

        [DBValue("THPHD")]
        ThreePhaseDevice,

        [DBValue("GMED")]
        GMEDevice,

        [DBValue("SDD")]
        SemiDirectDevice,

        [DBValue("NBIOTD")]
        NBIoTDevice,

        [DBValue("PPD")]
        PPDevice,

        [DBValue("PMD")]
        PMDevice,

        [DBValue("ND")]
        NotDefined
    }
}

