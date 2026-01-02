using DBEnum;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{

    public enum MdmDeviceCommunicationResult
    {
        [DBValue("O")]
        Success,
        [DBValue("N")]
        PartialSuccess,
        [DBValue("K")]
        Failed,
    }

    public enum HesStrategyStepKind
    {
        [DBValue("I")]
        Identification,
        [DBValue("L")]
        Login,
        [DBValue("C")]
        Clock,
        [DBValue("F")]
        Configuration,
        [DBValue("P")]
        [DBDescription("DTUPP, DTUPD")]
        Periodics,
        [DBValue("R")]
        [DBDescription("Totalizzatori, CF17")]
        Readings,
        [DBValue("T")]
        [DBDescription("CTV, CTO, CTQ")]
        Traces,
        [DBValue("K")]
        [DBDescription("Liste visibili e arruolati")]
        Network_Read,
        [DBValue("E")]
        [DBDescription("Arruolamenti")]
        Network_Write,
        [DBValue("D")]
        [DBDescription("Lista Dati dei meter")]
        NetDevices_Read,
        [DBValue("W")]
        [DBDescription("Gestione Comandi dei meter e loro risposte")]
        NetDevices_Write,
        [DBValue("B")]
        [DBDescription("Agg Broadcast")]
        NetDevices_Broad,
        [DBValue("V")]
        Events,
        [DBValue("M")]
        Commands,
        [DBValue("G")]
        Logout
    }


    public enum MdmDeviceCommunicationMode
    {
        [DBValue("P")]
        Primary,

        [DBValue("B")]
        Backup,

        [DBValue("A")]
        Async
    }

    public enum MdmCommunicationLastRequest
    {
        [DBValue("I")]
        Identification,

        [DBValue("L")]
        Login,

        [DBValue("C")]
        Clock,

        [DBValue("F")]
        Configuration,

        [DBValue("P")]
        Periodics,

        [DBValue("R")]
        Readings,

        [DBValue("T")]
        Traces,

        [DBValue("K")]
        Network_Read,

        [DBValue("E")]
        Network_Write,

        [DBValue("D")]
        NetDevices_Read,

        [DBValue("W")]
        NetDevices_Write,

        [DBValue("B")]
        NetDevices_Broad,

        [DBValue("V")]
        Events,

        [DBValue("M")]
        Commands,

        [DBValue("G")]
        Logout
    }

    public enum MdmCommunicationOutcome
    {
        [DBValue("O")]
        Ok,

        [DBValue("N")]
        Partial,

        [DBValue("K")]
        Ko
    }

    public enum MdmDeviceCommunicationFailReason
    {
        [DBValue("F")]
        HostDisconnected,

        [DBValue("T")]
        HostNotResponding,

        [DBValue("S")]
        InternalError,

        [DBValue("A")]
        MalformedPacket,

        [DBValue("N")]
        NoAnswer,

        [DBValue("L")]
        RejectedRequest,

        [DBValue("K")]
        SecurityError,

        [DBValue("M")]
        SecurityMissing,

        [DBValue("P")]
        UnknownDevice,

        [DBValue("W")]
        WarningUserCode,

        [DBValue("C")] 
        ModemNoCarrier,

        [DBValue("R")] 
        ModemNoAnswer,

        [DBValue("B")] 
        ModemBusy,

        [DBValue("E")]
        ModemError,
    }


    public enum MdmDeviceCommunicationTestSource
    {
        [DBValue("T")]
        TammMDM,
        [DBValue("M")]
        Mobile
    }

    public enum MdmDeviceCommunicationTestStatus
    {
        [DBValue("P")]
        Pending,
        [DBValue("O")]
        Completed,
        [DBValue("K")]
        Failed
    }

    public enum MdmDeviceCommunicationStatus
    {
        [DBValue("N")]
        New,
        [DBValue("I")]
        Imported,
        [DBValue("A")]
        ProcessedAlarms,
        [DBValue("F")]
        Final
    }


}
