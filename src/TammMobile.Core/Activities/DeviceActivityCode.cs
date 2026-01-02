using DBEnum;

namespace TammMobile.Core.Activities
{
    /// <summary>
    /// To be sincronized with xsd files
    /// </summary>
    public enum DeviceActivityCode
    {
        [DBValue("IA")]
        [DBDescription("Advanced Settings")]
        AdvancedSettings,
        [DBValue("GC")]
        [DBDescription("Communication Management")]
        CommunicationManagement,
        [DBValue("DI")]
        [DBDescription("Dati Isola")]
        DataReadings,
        [DBValue("AF")]
        [DBDescription("Aggiornamento firmware in campo")]
        FirmwareUpdate,
        [DBValue("NI")]
        [DBDescription("Nuova installazione")]
        Installation,
        [DBValue("REMV")]
        [DBDescription("Removal")]
        Removal,
        [DBValue("SACT")]
        [DBDescription("SupplyActivation")]
        SupplyActivation,
        [DBValue("SAPA")]
        [DBDescription("SupplyActivationPostArrearage")]
        SupplyActivationPostArrearage,
        [DBValue("SRFA")]
        [DBDescription("SupplyReductionForArrearage")]
        SupplyReductionForArrearage,
        [DBValue("SDSC")]
        [DBDescription("SupplyDisconnection")]
        SupplyDisconnection,
        [DBValue("SDFA")]
        [DBDescription("SupplyDisconnectionForArrearage")]
        SupplyDisconnectionForArrearage,
        [DBValue("REPR")]
        [DBDescription("Reprogramming")]
        Reprogramming,
        [DBValue("TREP")]
        [DBDescription("TariffReprogramming")]
        TariffReprogramming,
        [DBValue("DREP")]
        [DBDescription("DisplayReprogramming")]
        DisplayReprogramming,
        [DBValue("LREP")]
        [DBDescription("LanguageReprogramming")]
        LanguageReprogramming,
        [DBValue("CDTV")]
        [DBDescription("ContractDataVariations")]
        ContractDataVariations,
        [DBValue("SHFT")]
        [DBDescription("Shifting")]
        Shifting,
        [DBValue("ATRF")]
        [DBDescription("AccountTransfer")]
        AccountTransfer,
        [DBValue("CS")]
        [DBDescription("Sincronizzazione orologio")]
        ClockSynchronization,
        [DBValue("ID")]
        [DBDescription("Invio Dati")]
        PushData,
        [DBValue("DD")]
        [DBDescription("Diagnostica dispositivo")]
        ReadDiagnostics,
        [DBValue("RD")]
        [DBDescription("Reset diagnostica")]
        DiagnosticsReset,
        [DBValue("GV")]
        [DBDescription("Gestione valvola")]
        ValveManagement,
        [DBValue("TT")]
        [DBDescription("Test di tenuta")]
        LeakageTest,
        [DBValue("GA")]
        [DBDescription("Gestione allarmi")]
        AlarmManagement,
        [DBValue("IV")]
        [DBDescription("Impostazione stato valvola")]
        ValveStateManagement,
        [DBValue("TC")]
        [DBDescription("Test di comunicazione")]
        CommunicationTest,
        [DBValue("AC")]
        [DBDescription("Affiliazione con concentratore")]
        PM1Affiliation,
        [DBValue("CC")]
        [DBDescription("Cross Call")]
        CrossCall,
        [DBValue("CD")]
        [DBDescription("Clonazione Dispositivo")]
        CloneConfiguration,
        [DBValue("AV")]
        [DBDescription("Allineamento Volumi")]
        VolumesAlignment,
        [DBValue("SB")]
        [DBDescription("Sostituzione Batteria")]
        BatteryChange,
        [DBValue("RS")]
        [DBDescription("Reset operazione di sostituzione Batteria")]
        BatteryChangeReset,
        [DBValue("RT")]
        [DBDescription("Real time")]
        RealTime,
        [DBValue("PS")]
        [DBDescription("Postcard SMS")]
        PostcardSMS,
        [DBValue("MDRT")]
        [DBDescription("Modem Diagnostics RealTime")]
        ModemDiagnosticsRealTime,
        [DBValue("FLJ")]
        [DBDescription("Force Lora Join")]
        ForceLoraJoin,
        [DBValue("FRO")]
        [DBDescription("Force Radio On")]
        ForceRadioOn,
        [DBValue("T269")]
        [DBDescription("Totalizer Reading 269")]
        TotalizersReadings,
    }
}