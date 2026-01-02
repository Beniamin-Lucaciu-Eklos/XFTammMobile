using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    /// <summary>
    /// To be sincronized with xsd files
    /// </summary>
    public enum DeviceActivityCauses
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
        [DBValue("ID")]
        [DBDescription("Invio Dati")]
        PushData,
        [DBValue("DD")]
        [DBDescription("Diagnostica dispositivo")]
        ReadDiagnostics,
        [DBValue("RD")]
        [DBDescription("Reset diagnostica")]
        ResetCurrentDiagnostics,
        [DBValue("GV")]
        [DBDescription("Gestione valvola")]
        ValveConfiguration,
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
        ModemDiagnosticsRealTime
    }
}
