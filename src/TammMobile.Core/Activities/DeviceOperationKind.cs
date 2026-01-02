using DBEnum;

namespace TammMobile.Core.Activities
{
    public enum DeviceOperationKind
    {
        ///<summary>
        ///DUMMY_G Operation Type
        ///</summary>
        [DBValue("DUMMY_G")]
        DUMMY_G,
        /// <summary>
        /// For tests
        /// </summary>
        [DBValue("DBG_A")]
        DBG_A,
        /// <summary>
        /// For tests
        /// </summary>
        [DBValue("DBG_G")]
        DBG_G,
        /// <summary>
        /// For tests
        /// </summary>
        [DBValue("DBG_S")]
        DBG_S,
        /// <summary>
        /// For tests
        /// </summary>
        [DBValue("DBG_R")]
        DBG_R,
        ///<summary>
        ///DUMMY_S Operation Type
        ///</summary>
        [DBValue("DUMMY_S")]
        DUMMY_S,
        ///<summary>
        ///DUMMY_S Operation Type
        ///</summary>
        [DBValue("DUMMY_A")]
        DUMMY_A,
        /// <summary>
        /// Informazioni generali dispositivo
        /// </summary>
        [DBValue("GDI_G")]
        GDI_G,
        /// <summary>
        /// Classe dispositivo
        /// </summary>
        [DBValue("CLA_G")]
        CLA_G,
        /// <summary>
        /// Architecture device scheme identification
        /// </summary>
        [DBValue("SCI_G")]
        SCI_G,

        /******************************************** START SIM settings */
        ///<summary>
        ///Scrittura PIN
        ///</summary>
        [DBValue("PIN_S")]
        PIN_S,
        ///<summary>
        ///Lettura PIN
        ///</summary>
        [DBValue("PIN_G")]
        PIN_G,
        /// <summary>
        /// Lettura riferimenti telefonici interni
        /// </summary>
        [DBValue("TEL_G")]
        TEL_G,
        /// <summary>
        /// Scrittura riferimenti telefonici interni
        /// </summary>
        [DBValue("TEL_S")]
        TEL_S,
        /******************************************** END SIM settings */

        /// <summary>
        /// Lettura riferimenti client remoto
        /// </summary>
        [DBValue("RCR_G")]
        RCR_G,
        /// <summary>
        /// Scrittura riferimenti client remoto
        /// </summary>
        [DBValue("RCR_S")]
        RCR_S,
        /// <summary>
        /// Download trace temperatura orario
        /// </summary>
        [DBValue("DTH_G")]
        DTH_G,
        /// <summary>
        /// Download trace portata non convertita (misurata)
        /// </summary>
        [DBValue("DQM_G")]
        DQM_G,
        /// <summary>
        /// Download trace portata convertita 
        /// </summary>
        [DBValue("DQB_G")]
        DQB_G,
        /// <summary>
        /// Download trace pressione orario
        /// </summary>
        [DBValue("DPH_G")]
        DPH_G,
        /// <summary>
        /// Lettura portata misurata istantanea
        /// </summary>
        [DBValue("QMI_G")]
        QMI_G,
        /// <summary>
        /// Lettura portata misurata media oraria
        /// </summary>
        [DBValue("QMH_G")]
        QMH_G,
        /// <summary>
        /// Lettura portata convertita istantanea
        /// </summary>
        [DBValue("QBI_G")]
        QBI_G,
        /// <summary>
        /// Lettura portata convertita media oraria
        /// </summary>
        [DBValue("QBH_G")]
        QBH_G,
        /// <summary>
        /// Lettura pressione istantanea
        /// </summary>
        [DBValue("PRI_G")]
        PRI_G,
        /// <summary>
        /// Lettura soglie di pressione
        /// </summary>
        [DBValue("PRT_G")]
        PRT_G,
        /// <summary>
        /// Scrittura soglie di pressione
        /// </summary>
        [DBValue("PRT_S")]
        PRT_S,
        /// <summary>
        /// Lettura soglie di portata
        /// </summary>
        [DBValue("FRT_G")]
        FRT_G,
        /// <summary>
        /// Lettura pressione media oraria
        /// </summary>
        [DBValue("PRH_G")]
        PRH_G,
        /// <summary>
        /// Lettura temperatura istantanea
        /// </summary>
        [DBValue("TEI_G")]
        TEI_G,
        /// <summary>
        /// Lettura temperatura media oraria
        /// </summary>
        [DBValue("TEH_G")]
        TEH_G,

        ///<summary>
        ///Lettura serial number
        ///</summary>
        [DBValue("SRN_G")]
        SRN_G,
        ///<summary>
        ///Scrittura serial number
        ///</summary>
        [DBValue("SRC_G")]
        SRC_G,
        ///<summary>
        ///Scrittura serial number
        ///</summary>
        [DBValue("SRC_S")]
        SRC_S,
        ///<summary>
        ///Lettura Installer/Maitainer Setup
        ///</summary>
        [DBValue("IMS_G")]
        IMS_G,
        ///<summary>
        ///Scrittura Installer/Maitainer Setup
        ///</summary>
        [DBValue("IMS_S")]
        IMS_S,
        ///<summary>
        ///Scrittura APN
        ///</summary>
        [DBValue("APN_S")]
        APN_S,
        ///<summary>
        ///Lettura APN
        ///</summary>
        [DBValue("APN_G")]
        APN_G,
        ///<summary>
        ///Avvio attivazione profilo GSM
        ///</summary>
        [DBValue("APG_A")]
        APG_A,
        ///<summary>
        ///Lettura parametri PhysicalChannelInformationPlan
        ///</summary>
        [DBValue("CHP_G")]
        CHP_G,
        ///<summary>
        ///Scrittura parametri PhysicalChannelInformationPlan
        ///</summary>
        [DBValue("CHP_S")]
        CHP_S,
        ///<summary>
        ///Lettura Batteria residua
        ///</summary>
        [DBValue("BTR_G")]
        BTR_G,
        /// <summary>
        /// Lettura autorizzazioni cambio batteria
        /// </summary>
        [DBValue("BTA_G")]
        BTA_G,
        /// <summary>
        /// Scrittura autorizzazioni cambio batteria
        /// </summary>
        [DBValue("BTA_S")]
        BTA_S,
        ///<summary>
        ///Avvio cambio batteria
        ///</summary>
        [DBValue("BTC_A")]
        BTC_A,
        ///<summary>
        ///Avvio cambio batteria
        ///</summary>
        [DBValue("BC0_A")]
        BC0_A,
        ///<summary>
        ///Avvio cambio batteria
        ///</summary>
        [DBValue("BC1_A")]
        BC1_A,
        ///<summary>
        ///Scrittura capacità iniziale batteria principale
        ///</summary>
        [DBValue("BI0_S")]
        BI0_S,
        ///<summary>
        ///Scrittura capacità iniziale batteria aggiuntiva
        ///</summary>
        [DBValue("BI1_S")]
        BI1_S,
        ///<summary>
        ///Avvio procedura termine cambio batteria
        ///</summary>
        [DBValue("BCR_A")]
        BCR_A,
        ///<summary>
        ///Esito cambio batteria
        ///</summary>
        [DBValue("BTC_G")]
        BTC_G,
        ///<summary>
        ///Scrittura Orario di risveglio
        ///</summary>
        [DBValue("CAL_S")]
        CAL_S,
        ///<summary>
        ///Lettura Orario di risveglio
        ///</summary>
        [DBValue("CAL_G")]
        CAL_G,
        ///<summary>
        ///Scrittura Orario Scheduler
        ///</summary>
        [DBValue("PS1_S")]
        PS1_S,
        ///<summary>
        ///Lettura Orario Scheduler
        ///</summary>
        [DBValue("PS1_G")]
        PS1_G,
        ///<summary>
        ///Scrittura data e Ora
        ///</summary>
        [DBValue("CLO_S")]
        CLO_S,
        ///<summary>
        ///Scrittura data e Ora (CTR)
        ///</summary>
        [DBValue("CLO_A")]
        CLO_A,
        /// <summary>
        /// Lettura PLMN
        /// </summary>
        [DBValue("PLM_G")]
        PLM_G,
        /// <summary>
        /// Scrittura PLMN
        /// </summary>
        [DBValue("PLM_S")]
        PLM_S,
        ///<summary>
        ///Lettura data e Ora
        ///</summary>
        [DBValue("CLO_G")]
        CLO_G,
        ///<summary>
        ///Lettura del risultato del test di comunicazione con il SAC
        ///</summary>
        [DBValue("COM_G")]
        COM_G,
        ///<summary>
        ///Lettura della diagnostica del test di comunicazione con il SAC
        ///</summary>
        [DBValue("COD_G")]
        COD_G,
        ///<summary>
        ///Comunicazione remota
        ///</summary>
        [DBValue("CMR_G")]
        CMR_G,
        ///<summary>
        ///Comunicazione remota
        ///</summary>
        [DBValue("CMR_S")]
        CMR_S,
        ///<summary>
        ///Lettura modalità comunicazione NBIoT
        ///</summary>
        [DBValue("NBM_G")]
        NBM_G,
        ///<summary>
        ///Scrittura modalità comunicazione NBIoT
        ///</summary>
        [DBValue("NBM_S")]
        NBM_S,
        ///<summary>
        ///Lettura modalità pairing di comunicazione
        ///</summary>
        [DBValue("PCM_G")]
        PCM_G,
        ///<summary>
        ///Scrittura modalità pairing di comunicazione
        ///</summary>
        [DBValue("PCM_S")]
        PCM_S,
        ///<summary>
        ///Lettura stato della rete
        ///</summary>
        [DBValue("NTW_G")]
        NTW_G,
        ///<summary>
        ///Lettura dello stato del modem
        ///</summary>
        [DBValue("SMO_G")]
        SMO_G,
        ///<summary>
        ///Scrittura dello stato del modem
        ///</summary>
        [DBValue("SMO_S")]
        SMO_S,
        ///<summary>
        ///Lettura Diagnostica Corrente
        ///</summary>
        [DBValue("DCO_G")]
        DCO_G,
        ///<summary>
        ///Scrittura DISCO
        ///</summary>
        [DBValue("DIS_S")]
        DIS_S,
        ///<summary>
        ///Lettura DISCO
        ///</summary>
        [DBValue("DIS_G")]
        DIS_G,
        ///<summary>
        ///Scrittura Plant code
        ///</summary>
        [DBValue("PTC_S")]
        PTC_S,
        ///<summary>
        ///Lettura Plant code
        ///</summary>
        [DBValue("PTC_G")]
        PTC_G,
        ///<summary>
        ///Scrittura parametri per il calcolo dell'ora legale
        ///</summary>
        [DBValue("DST_S")]
        DST_S,
        ///<summary>
        ///Scrittura parametri per il calcolo dell'ora legale (begin - end separato)
        ///</summary>
        [DBValue("DSS_S")]
        DSS_S,
        ///<summary>
        ///Scrittura parametri per il calcolo della deviazione del clock
        ///</summary>
        [DBValue("DSD_S")]
        DSD_S,
        ///<summary>
        ///Lettura parametri per il calcolo dell'ora legale
        ///</summary>
        [DBValue("DST_G")]
        DST_G,
        ///<summary>
        ///Lettura Frame Counter
        ///</summary>
        [DBValue("FRC_G")]
        FRC_G,
        ///<summary>
        ///Modifica chiave di Managment (MG)
        ///</summary>
        [DBValue("CMK_A")]
        CMK_A,
        ///<summary>
        ///Modifica chiave di Installer/Maintainer (IM)
        ///</summary>
        [DBValue("CIK_A")]
        CIK_A,
        ///<summary>
        ///Lettura Versione Firmware
        ///</summary>
        [DBValue("FWV_G")]
        FWV_G,
        ///<summary>
        ///Lettura Versione Firmware H
        ///</summary>
        [DBValue("FWH_G")]
        FWH_G,
        ///<summary>
        ///Lettura Versione Firmware L
        ///</summary>
        [DBValue("FWL_G")]
        FWL_G,
        ///<summary>
        ///Scrittura abilitazione trasferimento immagine Firmware 
        ///</summary>
        [DBValue("FAT_S")]
        FAT_S,
        ///<summary>
        ///Lettura abilitazione trasferimento immagine Firmware 
        ///</summary>
        [DBValue("FAT_G")]
        FAT_G,
        ///<summary>
        ///Avvio inizializzazione trasferimento immagine Firmware 
        ///</summary>
        [DBValue("FIT_A")]
        FIT_A,
        ///<summary>
        ///Avvio trasferimento immagine Firmware 
        ///</summary>
        [DBValue("FBT_T")]
        FBT_T,
        ///<summary>
        ///Avvio attivazione immagine Firmware 
        ///</summary>
        [DBValue("FAI_A")]
        FAI_A,
        ///<summary>
        ///Avvio verifica immagine Firmware 
        ///</summary>
        [DBValue("FVI_A")]
        FVI_A,
        ///<summary>
        ///Lettura stato trasferimento immagine Firmware 
        ///</summary>
        [DBValue("FST_G")]
        FST_G,
        ///<summary>
        ///Scrittura Ora giorno gas
        ///</summary>
        [DBValue("GAS_S")]
        GAS_S,
        ///<summary>
        ///Lettura Ora giorno gas
        ///</summary>
        [DBValue("GAS_G")]
        GAS_G,
        ///<summary>
        ///Lettura del segnale GSM
        ///</summary>
        [DBValue("GSM_G")]
        GSM_G,
        ///<summary>
        ///Lettura del segnale GSM
        ///</summary>
        [DBValue("CPT_G")]
        CPT_G,
        ///<summary>
        ///Lettura Ora segnale
        ///</summary>
        [DBValue("TXP_G")]
        TXP_G,
        /// <summary>
        /// Lettura numero elementi del log metrologico
        /// </summary>
        LBM_G,
        ///<summary>
        ///Lettura Contatore Eventi Metrologici       
        ///</summary>
        [DBValue("LMC_G")]
        LMC_G,
        ///<summary>
        ///Download Logbook Metrologici
        ///</summary>
        [DBValue("DLM_R")]
        DLM_R,
        ///<summary>
        ///Download Logbook Metrologici (CTR)
        ///</summary>
        [DBValue("DLM_G")]
        DLM_G,
        ///<summary>
        ///Lettura Numero Logbook eventi 
        ///</summary>
        [DBValue("LBE_G")]
        LBE_G,
        ///<summary>
        ///Lettura Numero Logbook Allarmi 
        ///</summary>
        [DBValue("LBA_G")]
        LBA_G,
        ///<summary>
        ///Lettura Contatore Eventi
        ///</summary>
        [DBValue("LEC_G")]
        LEC_G,
        ///<summary>
        ///Lettura Contatore Allarmi
        ///</summary>
        [DBValue("LAC_G")]
        LAC_G,
        ///<summary>
        ///Download Logbook Eventi
        ///</summary>
        [DBValue("DLE_R")]
        DLE_R,
        ///<summary>
        ///Download Logbook Allarmi
        ///</summary>
        [DBValue("DAL_R")]
        DAL_R,
        ///<summary>
        ///Lettura Maschera configurazione allarmi
        ///</summary>
        [DBValue("AMC_G")]
        AMC_G,
        ///<summary>
        ///Scrittura Maschera configurazione allarmi
        ///</summary>
        [DBValue("AMC_S")]
        AMC_S,
        ///<summary>
        ///Lettura Numero Consumi giornalieri
        ///</summary>
        [DBValue("DLP_G")]
        DLP_G,
        ///<summary>
        ///Download Consumi giornalieri  
        ///</summary>
        [DBValue("DLP_R")]
        DLP_R,
        /// <summary>
        /// Lettura Numero Consumi Orari
        /// </summary>
        [DBValue("HLP_G")]
        HLP_G,
        /// <summary>
        /// Download Comsumi Orari
        /// </summary>
        [DBValue("HLP_R")]
        HLP_R,
        ///<summary>
        ///Termine procedura di Affiliazione PM1
        ///</summary>
        [DBValue("MAE_A")]
        MAE_A,
        ///<summary>
        ///Verifica esito affiliazione PM1
        ///</summary>
        [DBValue("MAR_G")]
        MAR_G,
        ///<summary>
        ///Lettura Parametri Affiliazione PM1
        ///</summary>
        [DBValue("MAP_G")]
        MAP_G,
        ///<summary>
        ///Impostazione Parametri Affiliazione PM1
        ///</summary>
        [DBValue("MAP_S")]
        MAP_S,
        ///<summary>
        ///Avvio procedura di Affiliazione PM1
        ///</summary>
        [DBValue("MAS_A")]
        MAS_A,
        ///<summary>
        ///Lettura Mappa con Obis code
        ///</summary>
        [DBValue("MOB_G")]
        MOC_G,
        //<summary>
        ///Lettura Numero Logbook PM1
        ///</summary>
        [DBValue("LB1_G")]
        LB1_G,
        //<summary>
        ///Lettura Logbook PM1
        ///</summary>
        [DBValue("DL1_G")]
        DL1_G,
        //<summary>
        ///Lettura Logbook PM1
        ///</summary>
        [DBValue("DL1_R")]
        DL1_R,
        ///<summary>
        ///Lettura modalità RF
        ///</summary>
        [DBValue("MRF_G")]
        MRF_G,
        ///<summary>
        ///Avvio commutazione Modulo Radio
        ///</summary>
        [DBValue("MRF_A")]
        MRF_A,
        ///<summary>
        ///Avvio commutazione Stato Orfano
        ///</summary>
        [DBValue("MCO_A")]
        MCO_A,
        ///<summary>
        ///Scrittura PDR
        ///</summary>
        [DBValue("PDR_S")]
        PDR_S,
        ///<summary>
        ///Lettura PDR
        ///</summary>
        [DBValue("PDR_G")]
        PDR_G,
        ///<summary>
        ///Scrittura Username e Password dell'APN
        ///</summary>
        [DBValue("PPP_S")]
        PPP_S,
        ///<summary>
        ///Lettura Username e Password dell'APN
        ///</summary>
        [DBValue("PPP_G")]
        PPP_G,
        ///<summary>
        ///Avvio procedura reset diagnostica
        ///</summary>
        [DBValue("RSD_A")]
        RSD_A,
        ///<summary>
        ///Avvio procedura reset log metrologico
        ///</summary>
        [DBValue("RLM_A")]
        RLM_A,
        ///<summary>
        ///Avvio procedura reset log eventi
        ///</summary>
        [DBValue("RLE_A")]
        RLE_A,
        ///<summary> 
        ///Avvio procedura reset PM1 Logbook 
        ///</summary>
        [DBValue("RPL_A")]
        RPL_A,
        ///<summary>
        ///Scrittura Riferimenti SAC
        ///</summary>
        [DBValue("SAC_S")]
        SAC_S,
        ///<summary>
        ///Lettura Riferimenti SAC
        ///</summary>
        [DBValue("SAC_G")]
        SAC_G,
        ///<summary>
        ///Scrittura Destinatari chiamata
        ///</summary>
        [DBValue("DES_S")]
        DES_S,
        ///<summary>
        ///Lettura Destinatari chiamata
        ///</summary>
        [DBValue("DES_G")]
        DES_G,
        ///<summary>
        ///Scrittura Abilitazione chiamata spontanea
        ///</summary>
        [DBValue("CAS_S")]
        CAS_S,
        ///<summary>
        ///Lettura Abilitazione chiamata spontanea
        ///</summary>
        [DBValue("CAS_G")]
        CAS_G,
        ///<summary>
        ///Scrittura priorità CAT-M/NB-IoT
        ///</summary>
        [DBValue("PCN_S")]
        PCN_S,
        ///<summary>
        ///Lettura priorità CAT-M/NB-IoT
        ///</summary>
        [DBValue("PCN_G")]
        PCN_G,
        ///<summary>
        ///Scrittura configurazione bande di comunicazione CAT-M/NB-IoT
        ///</summary>
        [DBValue("CBS_S")]
        CBS_S,
        ///<summary>
        ///Lettura configurazione bande di comunicazione CAT-M/NB-IoT
        ///</summary>
        [DBValue("CBS_G")]
        CBS_G,
        ///<summary>
        ///Lettura data attivazione comunicazione remota​
        ///</summary>
        [DBValue("ACD_G")]
        ACD_G,
        ///<summary>
        ///Commutazione Stato (operazione generica)
        ///</summary>
        [DBValue("CST_A")]
        CST_A,
        ///<summary>
        ///Commutazione Stato da NON CONFIGURATO a NORMALE
        ///</summary>
        [DBValue("SCN_A")]
        SCN_A,
        ///<summary>
        ///Commutazione Stato da MANUTENZIONE a NORMALE
        ///</summary>
        [DBValue("SMN_A")]
        SMN_A,
        ///<summary>
        ///Commutazione Stato da NORMALE a NON CONFIGURATO
        ///</summary>
        [DBValue("SNN_A")]
        SNN_A,
        ///<summary>
        ///Commutazione Stato da NORMALE a MANUTENZIONE
        ///</summary>
        [DBValue("SNM_A")]
        SNM_A,
        ///<summary>
        ///Commutazione Stato da NORMALE a NON CONFIGURATO
        ///</summary>
        [DBValue("SNC_A")]
        SNC_A,
        ///<summary>
        ///Commutazione Stato da MANUTENZIONE a NON CONFIGURATO
        ///</summary>
        [DBValue("SMC_A")]
        SMC_A,
        ///<summary>
        ///Commutazione Stato da NON CONFIGURATO a MANUTENZIONE
        ///</summary>
        [DBValue("SCM_A")]
        SCM_A,
        ///<summary>
        ///Lettura Stato del dispositivo
        ///</summary>
        [DBValue("STA_G")]
        STA_G,
        ///<summary>
        ///Configurazione parametri test di comunicazione con il SAC
        ///</summary>
        [DBValue("TCO_S")]
        TCO_S,
        ///<summary>
        ///Avvio test di comunicazione con il SAC
        ///</summary>
        [DBValue("TCO_A")]
        TCO_A,
        ///<summary>
        ///Lettura Totalizzatori Volumi in Anomalia
        ///</summary>
        [DBValue("TVA_G")]
        TVA_G,
        ///<summary>
        ///Lettura Totalizzatori Volumi Corretti
        ///</summary>
        [DBValue("TVB_G")]
        TVB_G,
        ///<summary>
        ///Lettura Totalizzatori Volumi Misurati
        ///</summary>
        [DBValue("TVM_G")]
        TVM_G,
        ///<summary>
        ///Scrittura Totalizzatori Volumi Misurati
        ///</summary>
        [DBValue("TVM_S")]
        TVM_S,
        ///<summary>
        ///Scrittura Totalizzatori Volumi Convertiti
        ///</summary>
        [DBValue("TVB_S")]
        TVB_S,
        /// <summary>
        /// Totalizzatore corrente volumi Vme
        /// </summary>
        [DBValue("VME_S")]
        VME_S,
        ///<summary>
        ///Scrittura del Fuso orario
        ///</summary>
        [DBValue("TZO_S")]
        TZO_S,
        ///<summary>
        ///Lettura del Fuso orario
        ///</summary>
        [DBValue("TZO_G")]
        TZO_G,
        ///<summary>
        ///Avvio Push forzato PM1
        ///</summary>
        [DBValue("PSH_A")]
        PSH_A,
        ///<summary>
        ///Scrittura Configurazione valvola
        ///</summary>
        [DBValue("PGV_S")]
        PGV_S,
        ///<summary>
        ///Lettura Configurazione valvola
        ///</summary>
        [DBValue("PGV_G")]
        PGV_G,
        ///<summary>
        ///Scrittura Soglia per il numero di giorni senza Comunicazione
        ///</summary>
        [DBValue("SGC_S")]
        SGC_S,
        ///<summary>
        ///Lettura Soglia per il numero di giorni senza Comunicazione
        ///</summary>
        [DBValue("SGC_G")]
        SGC_G,
        ///<summary>
        ///Soglia per i tentativi di frode
        ///</summary>
        [DBValue("TAT_G")]
        TAT_G,
        ///<summary>
        ///Scrittura Soglia per i tentativi di frode
        ///</summary>
        [DBValue("TAT_S")]
        TAT_S,
        ///<summary>
        ///Scrittura Password per l'abilitazione della valvola
        ///</summary>
        [DBValue("VEP_S")]
        VEP_S,
        ///<summary>
        ///Lettura Password per l'abilitazione della valvola
        ///</summary>
        [DBValue("VEP_G")]
        VEP_G,
        ///<summary>
        ///Lettura Stato ouput valvola
        ///</summary>
        [DBValue("SVL_G")]
        SVL_G,
        ///<summary>
        ///Lettura Stato controllo valvola
        ///</summary>
        [DBValue("CVL_G")]
        CVL_G,
        ///<summary>
        ///Lettura Causa di chiusura della valvola
        ///</summary>
        [DBValue("VCC_G")]
        VCC_G,
        ///<summary>
        ///Lettura parametri test di tenuta
        ///</summary>
        [DBValue("LTP_G")]
        LTP_G,
        ///<summary>
        ///Scrittura parametri test di tenuta
        ///</summary>
        [DBValue("LTP_S")]
        LTP_S,
        ///<summary>
        ///Lettura configurazione Prover Pulse
        ///</summary>
        [DBValue("PPC_G")]
        PPC_G,
        ///<summary>
        ///Scrittura Prover Pulses Number
        ///</summary>
        [DBValue("PPN_S")]
        PPN_S,
        ///<summary>
        ///Scrittura Prover Pulse Duration
        ///</summary>
        [DBValue("PPD_S")]
        PPD_S,
        ///<summary>
        ///Lettura Sensor 1 type
        ///</summary>
        [DBValue("S1T_G")]
        S1T_G,
        ///<summary>
        ///Lettura Sensor 1 current value
        ///</summary>
        [DBValue("S1V_G")]
        S1V_G,
        ///<summary>
        ///Lettura Sensor 1 alarm status
        ///</summary>
        [DBValue("S1S_G")]
        S1S_G,
        ///<summary>
        ///Lettura Sensor 2 type
        ///</summary>
        [DBValue("S2T_G")]
        S2T_G,
        ///<summary>
        ///Lettura Sensor 2 current value
        ///</summary>
        [DBValue("S2V_G")]
        S2V_G,
        ///<summary>
        ///Lettura Sensor 2 alarm status
        ///</summary>
        [DBValue("S2S_G")]
        S2S_G,
        ///<summary>
        ///Lettura log status
        ///</summary>
        [DBValue("LGS_G")]
        LGS_G,
        ///<summary>
        ///Lettura Batteria EVCD
        ///</summary>
        [DBValue("BRE_G")]
        BRE_G,
        ///<summary>
        ///Lettura Batteria Modem
        ///</summary>
        [DBValue("BRM_G")]
        BRM_G,
        ///<summary>
        ///Scrittura Soglie di allarme per DataLogger
        ///</summary>
        [DBValue("AL1_S")]
        AL1_S,
        ///<summary>
        ///Lettura Soglie di allarme per DataLogger
        ///</summary>
        [DBValue("AL1_G")]
        AL1_G,
        ///<summary>
        ///Scrittura Soglie di allarme per DataLogger
        ///</summary>
        [DBValue("AL2_S")]
        AL2_S,
        ///<summary>
        ///Lettura Soglie di allarme per DataLogger
        ///</summary>
        [DBValue("AL2_G")]
        AL2_G,
        ///<summary>
        ///Lettura Periodic calling retries strategy
        ///</summary>
        [DBValue("RCS_G")]
        RCS_G,
        ///<summary>
        ///Scrittura Periodic calling retries strategy
        ///</summary>
        [DBValue("RCS_S")]
        RCS_S,
        ///<summary>
        ///Scrittura Soglia bassa sensore 1
        ///</summary>
        [DBValue("LT1_S")]
        LT1_S,
        ///<summary>
        ///Lettura Soglia bassa sensore 1
        ///</summary>
        [DBValue("LT1_G")]
        LT1_G,
        ///<summary>
        ///Scrittura Soglia alta sensore 1
        ///</summary>
        [DBValue("UT1_S")]
        UT1_S,
        ///<summary>
        ///Lettura Soglia alta sensore 1
        ///</summary>
        [DBValue("UT1_G")]
        UT1_G,
        ///<summary>
        ///Scrittura Soglia bassa sensore 2
        ///</summary>
        [DBValue("LT2_S")]
        LT2_S,
        ///<summary>
        ///Lettura Soglia bassa sensore 2
        ///</summary>
        [DBValue("LT2_G")]
        LT2_G,
        ///<summary>
        ///Scrittura Soglia alta sensore 2
        ///</summary>
        [DBValue("UT2_S")]
        UT2_S,
        ///<summary>
        ///Lettura Soglia alta sensore 2
        ///</summary>
        [DBValue("UT2_G")]
        UT2_G,
        ///<summary>
        ///MiniDL Custom Operation 1 Start
        ///</summary>
        [DBValue("C1S_S")]
        C1S_S,
        ///<summary>
        ///MiniDL Command Execution Result
        ///</summary>
        [DBValue("C1E_G")]
        C1E_G,
        ///<summary>
        ///MiniDL Start Logging
        ///</summary>
        [DBValue("C1E_S")]
        C1E_S,
        ///<summary>
        ///Impostazione ICCID della SIM
        ///</summary>
        [DBValue("ICC_S")]
        ICC_S,
        ///<summary>
        ///Lettura ICCID della SIM
        ///</summary>
        [DBValue("ICC_G")]
        ICC_G,
        ///<summary>
        ///Avvio procedura di abilitazione alla riconnessione della valvola
        ///</summary>
        [DBValue("CVL_A")]
        CVL_A,
        ///<summary>
        ///Commutazione della valvola
        ///</summary>
        [DBValue("CSV_A")]
        CSV_A,
        ///<summary>
        ///Commutazione della valvola
        ///</summary>
        [DBValue("CSV_S")]
        CSV_S,
        ///<summary>
        ///Avvio procedura di chiusura valvola
        ///</summary>
        [DBValue("SVL_A")]
        SVL_A,
        ///<summary>
        ///Lettura Numero meter rilevati non arruolati 
        ///</summary>
        [DBValue("NED_G")]
        NED_G,
        ///<summary>
        ///Download meter rilevati non arruolati 
        ///</summary>
        [DBValue("NED_R")]
        NED_R,
        ///<summary>
        ///Avvio procedura reset meter rilevati non arruolati
        ///</summary>
        [DBValue("RNE_A")]
        RNE_A,
        ///<summary>
        ///Lettura numero dispositivi rilevati arruolati
        ///</summary>
        [DBValue("EDL_G")]
        EDL_G,
        ///<summary>
        ///Download dispositivi rilevati arruolati
        ///</summary>
        [DBValue("EDL_R")]
        EDL_R,
        ///<summary>
        ///Avvio procedura reset dispositivi rilevati arruolati
        ///</summary>
        [DBValue("RED_A")]
        RED_A,
        /// <summary>
        /// Download White List
        /// </summary>
        [DBValue("WHL_R")]
        WHL_R,
        ///<summary>
        ///Lettura numero White list
        ///</summary>
        [DBValue("WHL_G")]
        WHL_G,
        ///<summary>
        ///Avvio procedura reset White list
        ///</summary>
        [DBValue("RWH_A")]
        RWH_A,
        ///<summary>
        ///Lettura numero Black List
        ///</summary>
        [DBValue("BLL_G")]
        BLL_G,
        ///<summary>
        ///Download Black List
        ///</summary>
        [DBValue("BLL_R")]
        BLL_R,
        ///<summary>
        ///Avvio procedura reset Black List
        ///</summary>
        [DBValue("RBL_A")]
        RBL_A,
        ///<summary>
        ///Lettura Digital Input Value
        ///</summary>
        [DBValue("DIV_G")]
        DIV_G,
        ///<summary>
        ///Download log slave 3
        ///</summary>
        [DBValue("LS3_R")]
        LS3_R,
        ///<summary>
        ///Download log slave 4
        ///</summary>
        [DBValue("LS4_R")]
        LS4_R,
        ///<summary>
        ///Download log slave 5
        ///</summary>
        [DBValue("LS5_R")]
        LS5_R,
        ///<summary>
        ///Download Alarm database 
        ///</summary>
        [DBValue("ADB_R")]
        ADB_R,
        ///<summary>
        ///Download Event database 
        ///</summary>
        [DBValue("EDB_R")]
        EDB_R,
        ///<summary>
        /// Operazione custom hm per attivazione stato sostituzione */
        ///</summary>
        [DBValue("HMS_A")]
        HMS_A,
        ///<summary>
        ///Logging settings
        ///</summary>
        [DBValue("LGI_G")]
        LGI_G,
        ///<summary>
        ///Logging settings
        ///</summary>
        [DBValue("LGI_S")]
        LGI_S,
        ///<summary>
        ///MiniDL Stop-Erase Log
        ///</summary>
        [DBValue("LOE_S")]
        LOE_S,
        ///<summary>
        ///MiniDL Start Log
        ///</summary>
        [DBValue("LOS_S")]
        LOS_S,
        ///<summary>
        ///Lettura MiniDL Impostazioni Calibrazione
        ///</summary>
        [DBValue("CLV_G")]
        CLV_G,
        ///<summary>
        ///MiniDL Avvio Calibrazione
        ///</summary>
        [DBValue("CLB_A")]
        CLB_A,
        ///<summary>
        ///MiniDL Inserimento Primo Punto Calibrazione
        ///</summary>
        [DBValue("CLF_A")]
        CLF_A,
        ///<summary>
        ///MiniDL Inserimento Secondo Punto Calibrazione
        ///</summary>
        [DBValue("CLS_A")]
        CLS_A,
        ///<summary>
        ///MiniDL Salvataggio Calibrazione
        ///</summary>
        [DBValue("CLE_A")]
        CLE_A,
        ///<summary>
        ///MiniDL Annullamento Calibrazione
        ///</summary>
        [DBValue("CLC_A")]
        CLC_A,
        /// <summary>
        /// Reading MiniDL Digital Inputs Alarms
        /// </summary>
        [DBValue("DIA_G")]
        DIA_G,
        /// <summary>
        /// Writing MiniDL Digital Inputs Alarms
        /// </summary>
        [DBValue("DIA_S")]
        DIA_S,
        /// <summary>
        /// Reading Digital Output 1 settings
        /// </summary>
        [DBValue("DO1_G")]
        DO1_G,
        /// <summary>
        /// Writing Digital Output 1 settings
        /// </summary>
        [DBValue("DO1_S")]
        DO1_S,
        /// <summary>
        /// Reading Digital Output 2 settings
        /// </summary>
        [DBValue("DO2_G")]
        DO2_G,
        /// <summary>
        /// Writing Digital Output 2 settings
        /// </summary>
        [DBValue("DO2_S")]
        DO2_S,
        /// <summary>
        /// Reading analysis data
        /// </summary>
        [DBValue("DAN_G")]
        DAN_G,
        /// <summary>
        /// Writing analysis data
        /// </summary>
        [DBValue("DAN_S")]
        DAN_S,
        /// <summary>
        /// Immediate Clock Alignment
        /// </summary>
        [DBValue("CLX_A")]
        CLX_A,
        /// <summary>
        /// Clear VB
        /// </summary>
        [DBValue("RVB_A")]
        RVB_A,
        /// <summary>
        /// Clear VE and VBE
        /// </summary>
        [DBValue("RVE_A")]
        RVE_A,
        /// <summary>
        /// Reading Unit Measures
        /// </summary>
        [DBValue("UMS_G")]
        UMS_G,
        /// <summary>
        /// Writing Unit Measures
        /// </summary>
        [DBValue("UMS_S")]
        UMS_S,
        //Custom protocollo Tecnosystem Drone
        ///<summary>
        ///0x96 Scrittura Modo funzionamento e modo alimentazione
        ///</summary>
        [DBValue("K96_S")]
        K96_S,
        ///<summary>
        ///0x96 Lettura Modo funzionamento e modo alimentazione
        ///</summary>
        [DBValue("K96_G")]
        K96_G,
        ///<summary>
        ///0x21 Modifica dello stato del dispositivo
        ///</summary>
        [DBValue("K21_A")]
        K21_A,
        ///<summary>
        ///0x26 Invio di un SMS cartolina
        ///</summary>
        [DBValue("K26_A")]
        K26_A,
        ///<summary>
        ///0x60 Scrittura Anagrafica dispositivo
        ///</summary>
        [DBValue("K60_S")]
        K60_S,
        ///<summary>
        ///0x60 Lettura Anagrafica dispositivo
        ///</summary>
        [DBValue("K60_G")]
        K60_G,
        ///<summary>
        ///0x61 Lettura Diagnostica dispositivo
        ///</summary>
        [DBValue("K61_G")]
        K61_G,
        ///<summary>
        ///0x62 Lettura Stato dispositivo
        ///</summary>
        [DBValue("K62_G")]
        K62_G,
        ///<summary>
        ///0x63 Scrittura configurazione canale 1
        ///</summary>
        [DBValue("K63_S")]
        K63_S,
        ///<summary>
        ///0x63 Lettura configurazione canale 1
        ///</summary>
        [DBValue("K63_G")]
        K63_G,
        ///<summary>
        ///0x64 Scrittura configurazione canale 2
        ///</summary>
        [DBValue("K64_S")]
        K64_S,
        ///<summary>
        ///0x64 Lettura configurazione canale 2
        ///</summary>
        [DBValue("K64_G")]
        K64_G,
        ///<summary>
        ///0x65 Scrittura configurazione canale 3
        ///</summary>
        [DBValue("K65_S")]
        K65_S,
        ///<summary>
        ///0x65 Lettura configurazione canale 3
        ///</summary>
        [DBValue("K65_G")]
        K65_G,
        ///<summary>
        ///0x66 Scrittura configurazione canale 4
        ///</summary>
        [DBValue("K66_S")]
        K66_S,
        ///<summary>
        ///0x66 Lettura configurazione canale 4
        ///</summary>
        [DBValue("K66_G")]
        K66_G,
        ///<summary>
        ///0x67 Scrittura configurazione canale 5
        ///</summary>
        [DBValue("K67_S")]
        K67_S,
        ///<summary>
        ///0x67 Lettura configurazione canale 5
        ///</summary>
        [DBValue("K67_G")]
        K67_G,
        ///<summary>
        ///0x68 Scrittura configurazione canale 6
        ///</summary>
        [DBValue("K68_S")]
        K68_S,
        ///<summary>
        ///0x68 Lettura configurazione canale 6
        ///</summary>
        [DBValue("K68_G")]
        K68_G,
        ///<summary>
        ///0x69 Scrittura configurazione canale 7
        ///</summary>
        [DBValue("K69_S")]
        K69_S,
        ///<summary>
        ///0x69 Lettura configurazione canale 7
        ///</summary>
        [DBValue("K69_G")]
        K69_G,
        ///<summary>
        ///0x6A Scrittura configurazione canale 8
        ///</summary>
        [DBValue("K6A_S")]
        K6A_S,
        ///<summary>
        ///0x6A Lettura configurazione canale 8
        ///</summary>
        [DBValue("K6A_G")]
        K6A_G,
        ///<summary>
        ///0x6B Scrittura configurazione canale 9
        ///</summary>
        [DBValue("K6B_S")]
        K6B_S,
        ///<summary>
        ///0x6B Lettura configurazione canale 9
        ///</summary>
        [DBValue("K6B_G")]
        K6B_G,
        ///<summary>
        ///0x6C Scrittura configurazione canale 10
        ///</summary>
        [DBValue("K6C_S")]
        K6C_S,
        ///<summary>
        ///0x6C Lettura configurazione canale 10
        ///</summary>
        [DBValue("K6C_G")]
        K6C_G,
        ///<summary>
        ///0x6D Scrittura configurazione canale 11
        ///</summary>
        [DBValue("K6D_S")]
        K6D_S,
        ///<summary>
        ///0x6D Lettura configurazione canale 11
        ///</summary>
        [DBValue("K6D_G")]
        K6D_G,
        ///<summary>
        ///0x6E Scrittura configurazione canale 12
        ///</summary>
        [DBValue("K6E_S")]
        K6E_S,
        ///<summary>
        ///0x6E Lettura configurazione canale 12
        ///</summary>
        [DBValue("K6E_G")]
        K6E_G,
        ///<summary>
        ///0x75 Scrittura configurazione GPRS
        ///</summary>
        [DBValue("K75_S")]
        K75_S,
        ///<summary>
        ///0x75 Lettura configurazione GPRS
        ///</summary>
        [DBValue("K75_G")]
        K75_G,
        ///<summary>
        ///0x76 Scrittura numeri di telefono dati e sms
        ///</summary>
        [DBValue("K76_S")]
        K76_S,
        ///<summary>
        ///0x76 Lettura numeri di telefono dati e sms
        ///</summary>
        [DBValue("K76_G")]
        K76_G,
        ///<summary>
        ///0x77 Scrittura modem e strategia accensione
        ///</summary>
        [DBValue("K77_S")]
        K77_S,
        ///<summary>
        ///0x77 Lettura modem e strategia accensione
        ///</summary>
        [DBValue("K77_G")]
        K77_G,
        ///<summary>
        ///Lettura stato ultimo upload firmware
        ///</summary>
        [DBValue("FWS_A")]
        FWS_A,
        ///<summary>
        ///Reset upload firmware procedures
        ///</summary>
        [DBValue("FWR_A")]
        FWR_A,
        ///<summary>
        ///Restore previous firmware version
        ///</summary>
        [DBValue("FWP_A")]
        FWP_A,
        /// <summary>
        /// Reading pulse weight VMA 
        /// </summary>
        [DBValue("PIV_G")]
        PIV_G,
        /// <summary>
        /// Writing pulse weight VMA 
        /// </summary>
        [DBValue("PIV_S")]
        PIV_S,
        ///<summary>
        ///Scrittura Metering Point Identifier
        ///</summary>
        [DBValue("MPI_S")]
        MPI_S,
        ///<summary>
        ///Lettura Metering Point Identifier
        ///</summary>
        [DBValue("MPI_G")]
        MPI_G,
        ///<summary>
        ///Lettura Scaler
        ///</summary>
        [DBValue("SCL_G")]
        SCL_G,
        ///<summary>
        ///Lettura Valori Istantanei
        ///</summary>
        [DBValue("TEN_G")]
        TEN_G,
        ///<summary>
        ///Lettura valori istantanei generici      
        ///</summary>
        [DBValue("VGI_G")]
        VGI_G,
        ///<summary>
        ///Lettura Stato fornitura
        ///</summary>
        [DBValue("SPS_G")]
        SPS_G,
        ///<summary>
        ///Chiusura fornitura
        ///</summary>
        [DBValue("CSP_A")]
        CSP_A,
        ///<summary>
        ///Apertura fornitura
        ///</summary>
        [DBValue("OSP_A")]
        OSP_A,
        ///<summary>
        ///Commutazione stato fornitura
        ///</summary>
        [DBValue("SPC_S")]
        SPC_S,
        ///<summary>
        ///Scrittura modalità RF
        ///</summary>
        [DBValue("MRF_S")]
        MRF_S,
        ///<summary>
        ///Scrittura impostazioni profilo di consumo
        ///</summary>
        [DBValue("LPS_S")]
        LPS_S,
        ///<summary>
        ///Lettura impostazioni profilo di consumo
        ///</summary>
        [DBValue("LPS_G")]
        LPS_G,

        ///<summary>
        ///Download Standard Event
        ///</summary>
        [DBValue("DSE_R")]
        DSE_R,
        ///<summary>
        ///Download Power Contract Event
        ///</summary>
        [DBValue("DPC_R")]
        DPC_R,
        ///<summary>
        ///Download Firmware Event
        ///</summary>
        [DBValue("DFE_R")]
        DFE_R,
        ///<summary>
        ///Download Synchronization Event
        ///</summary>
        [DBValue("DSY_R")]
        DSY_R,
        ///<summary>
        ///Download Configuration Event
        ///</summary>
        [DBValue("DCO_R")]
        DCO_R,
        ///<summary>
        ///Download Disconnect Control Event
        ///</summary>
        [DBValue("DDC_R")]
        DDC_R,
        ///<summary>
        ///Download Power Quality Event
        ///</summary>
        [DBValue("DPQ_R")]
        DPQ_R,
        ///<summary>
        ///Download Finished Quality Event
        ///</summary>
        [DBValue("DFQ_R")]
        DFQ_R,
        ///<summary>
        ///Download Fraud Detection Event
        ///</summary>
        [DBValue("DFD_R")]
        DFD_R,
        ///<summary>
        ///Download Demand Management Event
        ///</summary>
        [DBValue("DDM_R")]
        DDM_R,
        ///<summary>
        ///Download Common Event
        ///</summary>
        [DBValue("DCM_R")]
        DCM_R,
        ///<summary>
        ///Download Consumi Totali mensili  
        ///</summary>
        [DBValue("DML_R")]
        DML_R,
        ///<summary>
        ///Download Curve di carico  
        ///</summary>
        [DBValue("DTL_R")]
        DTL_R,
        /// <summary>
        /// Lettura riferimenti server (interni)
        /// </summary>
        [DBValue("INR_G")]
        INR_G,
        /// <summary>
        /// Scrittura riferimenti server (interni)
        /// </summary>
        [DBValue("INR_S")]
        INR_S,
        ///<summary>
        ///Scrittura configurazione Load Profile Elster
        ///</summary>
        [DBValue("ELP_S")]
        ELP_A,
        ///<summary>
        ///Lettura configurazione Load Profile Elster
        ///</summary>
        [DBValue("ELP_G")]
        ELP_G,
        ///<summary>
        ///Lettura Range and Q3
        ///</summary>
        [DBValue("ELP_G")]
        Q3_G,
        /// <summary>
        /// Lettura Visualizzazione dati display
        /// </summary>
        [DBValue("DV_G")]
        DV_G,
        /// <summary>
        /// Scrittura Visualizzazione dati display
        /// </summary>
        [DBValue("DV_S")]
        DV_S,
        /// <summary>
        /// Scrittura soglie acqua
        /// </summary>
        [DBValue("WT_S")]
        WT_S,
        /// <summary>
        /// Lettura impostazioni comunicazione Lora
        /// </summary>
        [DBValue("LCO_G")]
        LCO_G,
        /// <summary>
        /// Scrittura impostazioni comunicazione Lora
        /// </summary>
        [DBValue("LCO_S")]
        LCO_S,
        /// <summary>
        /// Lettura impostazioni comunicazione WMBus
        /// </summary>
        [DBValue("WCO_G")]
        WCO_G,
        /// <summary>
        /// Scrittura impostazioni comunicazione WMBus
        /// </summary>
        [DBValue("WCO_S")]
        WCO_S,
        /// <summary>
        /// Scrittura abilitazione modulo WMBUS
        /// </summary>
        [DBValue("WBE_S")]
        WBE_S,
        /// <summary>
        /// Scrittura disabilitazione modulo WMBUS
        /// </summary>
        [DBValue("WBD_S")]
        WBD_S,
        /// <summary>
        /// Avvio test di comunicazione modulo LoRa
        /// </summary>
        [DBValue("WLT_S")]
        WLT_S,
        /// <summary>
        /// Avvio test di comunicazione modulo WMBUS
        /// </summary>
        [DBValue("WBT_S")]
        WBT_S,
        /// <summary>
        /// Avvio test di comunicazione NBIoT
        /// </summary>
        [DBValue("NBT_S")]
        NBT_S,
        /// <summary>
        /// Lettura soglie acqua
        /// </summary>
        [DBValue("WT_G")]
        WT_G,
        /// <summary>
        /// Lettura diagnostica perdite
        /// </summary>
        [DBValue("LEE_G")]
        LEE_G,
        /// <summary>
        /// Lettura diagnostica scoppio
        /// </summary>
        [DBValue("BRS_G")]
        BRS_G,
        /// <summary>
        /// Lettura diagnostica overflow
        /// </summary>
        [DBValue("OVE_G")]
        OVE_G,
        /// <summary>
        /// Lettura diagnostica flusso inverso
        /// </summary>
        [DBValue("IFE_G")]
        IFE_G,
        /// <summary>
        /// Lettura diagnostica batteria
        /// </summary>
        [DBValue("BTE_G")]
        BTE_G,
        /// <summary>
        /// Lettura diagnostica tampering
        /// </summary>
        [DBValue("TAE_G")]
        TAE_G,
        /// <summary>
        /// Lettura diagnostica congelamento
        /// </summary>
        [DBValue("ICE_G")]
        ICE_G,
        /// <summary>
        /// Lettura diagnostica consumo nullo
        /// </summary>
        [DBValue("ZCE_G")]
        ZCE_G,
        /// <summary>
        /// Lettura diagnostica installazione inversa
        /// </summary>
        [DBValue("RIE_G")]
        RIE_G,
        /// <summary>
        /// Lettura setup consumo notturno
        /// </summary>
        [DBValue("NCS_G")]
        NCS_G,
        /// <summary>
        /// Scrittura setup consumo notturno
        /// </summary>
        [DBValue("NCS_S")]
        NCS_S,
        /// <summary>
        /// Lettura setup consumo
        /// </summary>
        [DBValue("WCS_G")]
        WCS_G,
        /// <summary>
        /// Scrittura setup consumo
        /// </summary>
        [DBValue("WCS_S")]
        WCS_S,
        /// <summary>
        /// Lettura NBIoT Config
        /// </summary>
        [DBValue("NBC_G")]
        NBC_G,
        /// <summary>
        /// Scrittura NBIoT Config
        /// </summary>
        [DBValue("NBC_S")]
        NBC_S,
        /// <summary>
        /// Lettura monitor test comunicazione
        /// </summary>
        [DBValue("NBT_G")]
        NBT_G,
        /// <summary>
        /// Force Radio On
        /// </summary>
        [DBValue("FRO_A")]
        FRO_A,
        /// <summary>
        /// Force Lora Re-Join
        /// </summary>
        [DBValue("FLJ_A")]
        FLJ_A,
        /// <summary>
        /// Lettura modulo radio Lora
        /// </summary>
        [DBValue("RMI_G")]
        RMI_G,
        /// <summary>
        /// Lettura Totalizzatore primo del mese per 269
        /// </summary>
        [DBValue("T69_G")]
        T69_G,
        /// <summary>
        /// Lettura registro per ping (keep alive)
        /// </summary>
        [DBValue("PNG_G")]
        PNG_G,
        /// <summary>
        /// Lettura per attivazione profilo Metersit
        /// </summary>
        [DBValue("APM_G")]
        APM_G,
        /// <summary>
        /// Operazione custom ecor4 di sblocco sigillo per set vm
        ///</summary>
        [DBValue("E41_A")]
        E41_A,
        /// <summary>
        /// Operazione custom ecor4 di blocco sigillo per set vm
        ///</summary>
        [DBValue("E41_A")]
        E42_A,
        /// <summary>
        /// Operazione di sblocco sigillo per pgv_s
        ///</summary>
        [DBValue("PGS_A")]
        PGS_A,
        /// <summary>
        /// Operazione di blocco sigillo per pgv_s
        ///</summary>
        [DBValue("PGB_A")]
        PGB_A,
    }
}