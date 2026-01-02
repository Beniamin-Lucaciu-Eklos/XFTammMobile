using DBEnum;

namespace SharedDataStore
{
    public enum ServiceType
    {
        [DBValue("E")]
        [DBDescription("Electric")]
        Electric,
        [DBValue("G")]
        [DBDescription("Gas")]
        Gas,
        [DBValue("L")]
        [DBDescription("Gpl")]
        Gpl,
        [DBValue("H")]
        [DBDescription("Water")]
        Water,
        [DBValue("P")]
        [DBDescription("Cathodic")]
        Cathodic,
        [DBValue("T")]
        [DBDescription("DistrictHeating")]
        DistrictHeating,
        [DBValue("F")]
        [DBDescription("Drainage")]
        Drainage,
        [DBValue("R")]
        [DBDescription("Noise")]
        Noise,
        [DBValue("M")]
        [DBDescription("Fine Particles")]
        FineParticles,
        [DBValue("U")]
        [DBDescription("Radiation")]
        Radiation,
        [DBValue("V")]
        [DBDescription("Air Quality")]
        AirQuality,
        [DBValue("Z")]
        [DBDescription("MHz_169")]
        MHz_169,
        [DBValue("Y")]
        [DBDescription("Power_Line")]
        Power_Line,
        [DBValue("X")]
        [DBDescription("PointToPoint")]
        PointToPoint,
        [DBValue("A")]
        [DBDescription("All")]
        All
    }

    public enum CommandName
    {
        [DBValue("G")]
        GetValue,
        [DBValue("S")]
        SetValue,
        [DBValue("E")]
        ExecuteFunction,
        [DBValue("D")]
        Download,
        [DBValue("P")]
        PreDownload,
        [DBValue("O")]
        PostDownload,
        [DBValue("R")]
        Raw,
        [DBValue("A")]
        Execute
    }

    //public enum TipoTable
    //{
    //    TableDE0,
    //    TableDEC,
    //    TableDECF,
    //    TableDECF1,
    //    TableDECF2,
    //    TableDatiFatt,
    //    TableDatiFattMassMarket,
    //    TableDatiFattElettrico
    //}

    public enum OutboundPolicyMode
    {
        [DBValue("A")]
        GSMPrimary,
        [DBValue("B")]
        GSMBackup,
        [DBValue("C")]
        GSMPrimary_SMSBackup,
        [DBValue("D")]
        GSMBackup_SMSBackup,
        [DBValue("E")]
        SMSPrimary,
        [DBValue("F")]
        SMSBackup,
        [DBValue("G")]
        NoOutbound,
        [DBValue("P")]
        GPRSPrimary,
        [DBValue("Q")]
        GPRSPrimary_GSMBackup,
        [DBValue("H")]
        ADADirect,
        [DBValue("I")]
        ADABytel,
        [DBValue("S")]
        ASPrimary,
    }

    public enum CommunicationMode
    {
        [DBValue("0")]
        BUG_NOT_USE = 0,    //La deserializzazione della strategyResult fallisce per il valore 0 dell'enumerato (ritorna Asynchronous perché valore di default della StrategyResult)
        [DBValue("P")]
        Primary,
        [DBValue("B")]
        Backup,
        [DBValue("R")]
        DataRequest,
        [DBValue("A")]
        Asynchronous,
        [DBValue("S")]
        RealTime,
        [DBValue("I")]
        Alarm,
    }

    public enum MeterCommunicationResult
    {
        [DBValue("O")]
        OK_OK,
        [DBValue("W")]
        OK_WarningUserCode,
        [DBValue("T")]
        NOK_HostNotResponding,
        [DBValue("F")]
        NOK_HostDisconnected,
        [DBValue("A")]
        NOK_MalformedPacket,
        [DBValue("B")]
        NOK_SecurityError,
        [DBValue("C")]
        NOK_InternalError,
        [DBValue("D")]
        NOK_RejectedRequest,
        [DBValue("E")]
        KO_HostNotResponding,
        [DBValue("G")]
        KO_HostDisconnected,
        [DBValue("H")]
        KO_MalformedPacket,
        [DBValue("K")]
        KO_SecurityError,
        [DBValue("S")]
        KO_InternalError,
        [DBValue("L")]
        KO_RejectedRequest,
        [DBValue("N")]
        KO_NoAnswer,
        [DBValue("M")]
        KO_SecurityMissing,
        [DBValue("P")]
        KO_UnknownDevice,
        [DBValue("I")]
        KO_AmbiguousID
    }

    public enum BookMarks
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
        [DBDescription("Lista Dati dei meter: Push e risposte ai Comandi")]
        NetDevices_Read,
        [DBValue("W")]
        [DBDescription("Invio Comandi dei meter")]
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

    public enum BusinessCardCommMode
    {
        [DBValue("G")]
        GPRS,
        [DBValue("S")]
        SMS
    }


    public enum MeterDiag
    {
        [DBValue("B")]
        Low_battery,
        [DBValue("R")]
        Registro_eventi_90,
        [DBValue("G")]
        Allarme_generico,
        [DBValue("I")]
        No_connessione_convertitore,
        [DBValue("E")]
        Registro_eventi_pieno,
        [DBValue("D")]
        Disallineamento_clock,
        [DBValue("C")]
        Allarme_hardware,
        [DBValue("T")]
        Temperatura_fuori_range,
        [DBValue("P")]
        Pressione_fuori_range,      //Downstream
        [DBValue("U")]
        Pressione_upstream_fuori_range,
        [DBValue("L")]
        Portata_contatore_fuori_limite,
        [DBValue("V")]
        Errore_valvola_in_chiusura,
        [DBValue("O")]
        Errore_valvola_in_apertura,
        [DBValue("S")]
        Errore_valvola_bloccata,
        [DBValue("K")]
        Stato_non_previsto,
        [DBValue("N")]
        Allarme_non_gestito,
        [DBValue("A")]
        Errore_attuazione,
        [DBValue("F")]
        Flusso_inverso,
        [DBValue("X")]
        Perdita_rilevata,
        [DBValue("M")]
        Errore_comunicazione,
        [DBValue("Z")]
        Guasto_alimentazione,
        [DBValue("Y")]
        Algoritmo_in_errore,
        [DBValue("0")]
        Allarme_Canale_OFF,
        [DBValue("1")]
        Allarme_Canale_1_DC,
        [DBValue("2")]
        Allarme_Canale_2_DC,
        [DBValue("3")]
        Allarme_Canale_3_DC,
        [DBValue("4")]
        Allarme_Canale_4_DC,
        [DBValue("5")]
        Allarme_Canale_1_AC,
        [DBValue("6")]
        Allarme_Canale_2_AC,
        [DBValue("7")]
        Allarme_Canale_3_AC,
        [DBValue("8")]
        Allarme_Canale_4_AC,
        [DBValue("9")]
        Allarme_Canale_FREQ,
        [DBValue("J")]
        Allarme_Diagnostics,
        [DBValue("H")]
        Allarme_hardware_SD,
        [DBValue("Q")]
        Disallineamento_calib,
        [DBValue("W")]
        Tampering,

        [DBValue("#")]
        HighConsumption,
        [DBValue("$")]
        LowConsumption,
        [DBValue("@")]
        NightTimeVolume,
        [DBValue("/")]
        OFGMismatch,
        //OverflowIs,
        //MeterReversedIs,
        //NoConsumptionIs,
        [DBValue("AA")]
        EmptyPipeAlarm,

        //Diag Diehl OMS
        //--------------
        //Perdita_precedente,
        [DBValue("AB")]
        Sotto_Flusso,
        [DBValue("AC")]
        Misuratore_Bloccato,
        //Tampering_Currently,
        //Tampering_Previously,
        //Mecanical_Tampering_Currently,
        //Mecanical_Tampering_Previously,
        //--------------
        [DBValue("AD")]
        Permanent_Error,
        [DBValue("AE")]
        Temporary_Error,

        [DBValue("AF")]
        Custom1,
        [DBValue("AG")]
        Custom2,
        [DBValue("AH")]
        Custom3,
        [DBValue("AI")]
        No_Water,
        [DBValue(";")]
        Orfano,
        [DBValue("AL")]
        Burst,
        [DBValue("AM")]
        Asciuto,
        [DBValue("AN")]
        Temperatua_Acqua_Bassa,
        [DBValue("AO")]
        Errore_Sincronizzazione,
        [DBValue("AP")]
        Allarme_Software,
        [DBValue("AQ")]
        Ora_Legale_Attiva,
        [DBValue("AR")]
        Errore_Memoria,
        [DBValue("AS")]
        Allarme_Network,
        [DBValue("AT")]
        Variazione_Configurazione,
        [DBValue("AU")]
        Reset,
        [DBValue("AV")]
        Batteria_Metrologica_Bassa,
        [DBValue("AZ")]
        Lettura_Invalida,
        [DBValue("BA")]
        No_Consumption,
        [DBValue("BB")]
        Temperatura_aria_bassa,
        [DBValue("BC")]
        Temperatura_aria_alta,
        [DBValue("BD")]
        Temperatua_Acqua_Alta,
        [DBValue("BE")]
        Autenticazione_Fallita,
        [DBValue("BF")]
        MID_crc_error,
        [DBValue("BG")]
        Riavvio_Indesiderato,
        [DBValue("BH")]
        Stack_Overflow,
        [DBValue("BI")]
        Livello_batteria_Critico,
        [DBValue("BL")]
        Aria_Rilevata,
        [DBValue("BM")]
        Reverse_Installation,
        [DBValue("BN")]
        Errore_Scheda,
        [DBValue("BO")]
        Anomalia_Lancia_Impulsi,
        [DBValue("BP")]
        Errore_bit_UNITS,
        [DBValue("BQ")]
        Sincronizzazione_In_Corso, // Bit 13 della Uni-TS - 12
        [DBValue("BR")]
        Valvola_Chiusa_Con_Perdite, // Bit 14 della Uni-TS - 12
        [DBValue("BS")]
        Portata_Max_Min_Non_Valide,
        [DBValue("BT")]
        Portata_Media_Non_Valida,
        [DBValue("BU")]
        NFC_Corrotta,
        [DBValue("BV")]
        Frode_Meccanica,
        [DBValue("BW")]
        Frode_Magnetica,
        [DBValue("BX")]
        Batteria_Scarica_Sensore,
        [DBValue("BY")]
        Evento_Terremoto, //Bit 15 FIORENTINI_SSM_ICON250_LTE
        [DBValue("BZ")]
        wB_Bus_credit_Alarm,
        [DBValue("CA")]
        Removal_Alarm,
        [DBValue("CB")]
        Non_Legally_Code_Corrupt,
        [DBValue("CC")]
        Legally_Param_Corrupt,
        [DBValue("CD")]
        Legally_Code_Corrupt,
        [DBValue("CE")]
        Low_Signal_Alarm,
        [DBValue("CF")]
        Periodo_Di_Sigillatura_Scaduta,
        [DBValue("CG")]
        Sensore_Rimosso,
        [DBValue("CH")]
        Local_Communication_Success,
        [DBValue("CL")]
        Tentativo_di_accesso_non_autorizzato,
        [DBValue("CM")]
        Passaggio_a_modalita_classe_B_fallito,
        [DBValue("CN")]
        Temperatura_abiente_bassa,
        [DBValue("CO")]
        Temperatura_abiente_alta,
        [DBValue("CP")]
        Overflow,
        [DBValue("CQ")]
        Night_Consumption_Active,
        [DBValue("CR")]
        Night_Consumption_Alarm,
        [DBValue("CT")]
        Consumo_Orario_in_Errore,
        [DBValue("CU")]
        Sensor_Failure,
        [DBValue("CV")]
        USS_alarm,
        [DBValue("CZ")]
        Errore_configurazione,
    }

    public enum LogMode
    {
        [DBValue("C")]
        Continuous,
        [DBValue("S")]
        Statistic,
        [DBValue("O")]
        ExternalOff,
    }

    public enum OutType
    {
        None,
        // Portata alle condizioni di misura
        /// <summary>
        /// Instantaneous value of measured flow rate
        /// </summary>
        [DBValue("QMI")]
        [DBDescription("Portata Istantanea Misurata")]
        Qm,

        /// <summary>
        /// Flow rate measured during 15 minutes
        /// </summary>
        [DBValue("QMQ")]
        [DBDescription("Portata 15 Misurata")]
        Qm_15,

        /// <summary>
        /// Flow rate measured during 1 hour
        /// </summary>
        [DBValue("QMH")]
        [DBDescription("Portata Oraria Misurata")]
        Qm_1h,

        Qmc,

        // Volume alle condizioni di misura
        /// <summary>
        /// Measured volume sampled every 1 day
        /// </summary>
        [DBValue("VGM")]
        [DBDescription("Volume_Giorno_Misurato")]
        Vm_g,

        Vm_m,
        Vm_1y,

        [DBValue("VMQ")]
        [DBDescription("Volume_15_Misurato")]
        Vm_15,      // UNUSED

        /// <summary>
        /// Instantaneous value of measured volume
        /// </summary>
        [DBValue("VMI")]
        [DBDescription("Volume Istantanea Misurato")]
        Vm,         //Aggiunto per CTV: il periodo di riferimento si desume dalla CTV stessa

        // Portata alle condizioni termodinamiche di riferimento
        /// <summary>
        /// Instantaneous value of converted flow rate
        /// </summary>
        [DBValue("QBI")]
        [DBDescription("Portata Istantanea Corretta")]
        Qb,

        /// <summary>
        /// Converted flow rate calculated during 15 minutes
        /// </summary>
        [DBValue("QBQ")]
        [DBDescription("Portata 15 Corretta")]
        Qb_15,

        /// <summary>
        /// Converted flow rate calculated during 1 hour
        /// </summary>
        [DBValue("QBH")]
        [DBDescription("Portata Oraria Corretta")]
        Qb_h,

        Qbc,

        // Volume alle condizioni termodinamiche di riferimento
        /// <summary>
        /// Converted volume sampled every 1 day
        /// </summary>
        [DBValue("VGR")]
        [DBDescription("Volume_Giorno_Corretto")]
        Vb_g,

        Vb_m,
        Vb_y,

        [DBValue("VBQ")]
        [DBDescription("Volume_15_Corretto")]
        Vb_15,      // UNUSED

        /// <summary>
        /// Instantaneous value of converted volume
        /// </summary>
        [DBValue("VBI")]
        [DBDescription("Volume Istantanea Corretto")]
        Vb,         //Aggiunto per CTV il periodo di riferimento si desume dalla CTV stessa

        // Consumi in errore: usato per il FIO

        /// <summary>
        /// Instantaneous value of volume in error condition
        /// </summary>
        [DBValue("VEI")]
        [DBDescription("Volume Istantanea in errore")]
        Ve,         //Aggiunto per CTV: il periodo di riferimento si desume dalla CTV stessa

        Ve_g,

        Ve_m,   // UNUSED

        /// <summary>
        /// Maximum value of converted flow rate
        /// </summary>
        // Portata convenzionale alle condizioni termodinamiche di riferimento massima
        [DBValue("PCI")]
        [DBDescription("Portata massima Corretta istantanea")]
        Qbc_max,         //Aggiunto per CTV: il periodo di riferimento si desume dalla CTV stessa

        Qbc_max_15,
        Qbc_max_h,

        /// <summary>
        /// Maximum value of converted flow rate calculated during 1 day
        /// </summary>
        [DBValue("PCM")]
        [DBDescription("Portata Massima Corretta Giornaliera")]
        Qbc_max_g,

        Qbc_max_m,
        Qbc_max_pf,
        Qbc_max_pfpre,
        Qmax_time,

        /// <summary>
        /// Minimum value of converted flow rate calculated during 1 day
        /// </summary>
        [DBValue("PC0")]
        [DBDescription("Portata Minima Corretta Giornaliera")]
        Qbc_min_g,

        Qbc_min_m,      // UNUSED

        Qbc_min_pf,     // UNUSED

        Qbc_min_pfpre,  // UNUSED

        // Totalizzatore volumi alle condizioni di misura
        /// <summary>
        /// Total measured volume
        /// </summary>
        [DBValue("VAM")]
        [DBDescription("Volume_Assoluto_Misurato")]
        Tot_Vm,

        Tot_Vm_15,

        /// <summary>
        /// Total measured volume sampled every 1 hour
        /// </summary>
        [DBValue("VMH")]
        [DBDescription("Volumi Orari Misurata")]
        Tot_Vm_h,

        /// <summary>
        /// Total measured volume sampled every 1 day
        /// </summary>
        [DBValue("VTM")]
        [DBDescription("Totalizzatore_Giorno_Misurato")]
        Tot_Vm_g,

        Tot_Vm_m,
        Tot_Vm_y,
        [DBValue("VPM")]
        [DBDescription("Totalizzatore misurato di fine periodo")]
        Tot_Vm_pf,

        Tot_Vme_15,             // UNUSED

        Tot_Vme_h,              // UNUSED

        /// <summary>
        /// Total measured volume in error condition sampled every 1 day
        /// </summary>
        [DBValue("VTE")]
        [DBDescription("Totalizzatore_Giorno_Misurato_Errore")]
        Tot_Vme_g,

        Tot_VmeF1_g,
        Tot_VmeF2_g,
        Tot_VmeF3_g,
        Tot_Vme_pf,
        // Totalizzatore volumi alle condizioni di misura in errore

        /// <summary>
        /// Total measured volume in error condition
        /// </summary>
        //[DBValue("VAE")]
        //[DBDescription("Volume_Assoluto_Errore")]
        Tot_Vme,

        // Totalizzatore Volumi alle condizioni termodinamiche di riferimento
        /// <summary>
        /// Total converted volume
        /// </summary>
        [DBValue("VAC")]
        [DBDescription("Volume_Assoluto_Corretto")]
        Tot_Vb,

        Tot_Vb_15,

        /// <summary>
        /// Total converted volume sampled every 1 hour
        /// </summary>
        [DBValue("VBH")]
        [DBDescription("Volumi Corretti Misurata")]
        Tot_Vb_h,

        /// <summary>
        /// Total converted volume sampled every 1 day
        /// </summary>
        [DBValue("VTR")]
        [DBDescription("Totalizzatore_Giorno_Corretto")]
        Tot_Vb_g,

        Tot_Vb_m,
        Tot_Vb_y,
        Tot_Vb_pf,
        //Tot_Vbe_g,  //Ha senso? UNI-TS lo prevede per i domestici -> Per ora usiamo Tot_Vme_g


        // Totalizzatore volumi alle condizioni termodinamiche di riferimento di fascia
        Tot_Vcor_f1,
        Tot_Vcor_f2,
        Tot_Vcor_f3,
        Tot_Vpre_f1,
        Tot_Vpre_f2,
        Tot_Vpre_f3,
        Tot_Ve_f1,
        Tot_Ve_f2,
        Tot_Ve_f3,
        Tot_Vep_f1,
        Tot_Vep_f2,
        Tot_Vep_f3,

        PressMisIstant,             // UNUSED

        PressUMisIstant,            //Pressione upstream istantanea per i riduttori di pressione                // UNUSED

        /// <summary>
        /// Instantaneous percentage value of valve opening for pressure reducer
        /// </summary>
        [DBValue("API")]
        [DBDescription("Apertura percentuale istantanea")]
        Apertura,                    //Apertura percentuale istantanea della valvola per i riduttori di pressione

        VolGiornRif,    //unused
        VolGiornMis,    //unused

        /// <summary>
        /// Downstream high pressure
        /// </summary>
        [DBValue("PMM")]
        [DBDescription("Pressione_Downstream_H")]
        P_h,                        //Pressione downstream

        /// <summary>
        /// Upstream high pressure
        /// </summary>
        [DBValue("PUM")]
        [DBDescription("Pressione_Upstream_H")]
        Pu_h,                       //Pressione upstream per i riduttori di pressione

        /// <summary>
        /// Downstream pressure sampled every 15 minutes
        /// </summary>
        [DBValue("PDQ")]
        [DBDescription("Pressione_Downstream_15")]
        P_15,                       //Pressione downstream

        /// <summary>
        /// Upstream pressure sampled every 15 minutes
        /// </summary>
        [DBValue("PUQ")]
        [DBDescription("Pressione_Upstream_15")]
        Pu_15,                      //Pressione upstream per i riduttori di pressione        

        /// <summary>
        /// Instantaneous value of downstream pressure 
        /// </summary>
        [DBValue("PDI")]
        [DBDescription("Pressione_Downstream_Istantanea")]
        P,

        P_min,
        P_mean,
        P_max,

        /// <summary>
        /// Instantaneous value of upstream pressure
        /// </summary>
        [DBValue("PUI")]
        [DBDescription("Pressione Istantanea Upstream")]
        Pu,

        Pu_min,
        Pu_mean,
        Pu_max,
        PressRifAll,
        PressRifVol,
        PressRifPCS,
        PressRifMassVol,
        PressRifRiserva,
        PressRifPreset,

        /// <summary>
        /// Percentage value of valve opening for pressure reducer sampled every 15 minutes
        /// </summary>
        [DBValue("AVQ")]
        [DBDescription("Apertura_%_Valvola_15")]
        Apertura_15,

        Apertura_h, //UNUSED

        /// <summary>
        /// Temperature sampled every 1 hour
        /// </summary>
        [DBValue("TOM")]
        [DBDescription("Temperatura_Oraria")]
        T_h,

        /// <summary>
        /// Temperature sampled every 15 minutes
        /// </summary>
        [DBValue("T15")]
        [DBDescription("Temperatura_15")]
        T_15,

        /// <summary>
        /// Instantaneous value for temperature
        /// </summary>
        [DBValue("TIS")]
        [DBDescription("Temperatura_Istantanea")]
        T,
        TempRifAll,
        TempRifVol,
        TempRifPCS,
        TempRifCombPCS,
        TempRifMassVol,
        TempRifRiserva,
        TempRifPreset,

        //FAST GLOG
        T_min,
        T_mean,
        T_max,

        //Mini DL
        TimeOverMaxP,
        TimeOverMaxPu,
        TimeUnderMinP,
        TimeUnderMinPu,

        //Webdyn.WaveTherm
        TempMisMedia,   //UNUSED

        Z_i,
        RELDENSITY,
        AIRDENSITY,
        GASDENSITY,

        H2C,
        COC,
        CH4C,
        N2C,
        CO2C,
        Zb_i,
        PCS,

        Pdr,     //UNUSED

        Parametri,
        Clock,
        ShiftClock,
        DayLightSaving,
        ALL_PA,

        Eventi,
        EventiA,
        EventiT,

        WakeUp,
        TOSes_0,
        GSM1,
        PeriodoFatturaz,
        Indirizzo,

        StatoSigilli,
        StatoDispositivo,
        Diagnostica,

        PesoImpulsi_Vm,
        PesoImpulsi_Vbs,

        //Elettrico
        // Potenza media nel quarto d'ora in W VAR
        /// <summary>
        /// Active energy import (+A) sampled every 15 minutes
        /// </summary>
        [DBValue("APQ")]
        [DBDescription("PotenzaAttiva_Prelievo_15")]
        EP_15,

        /// <summary>
        /// Active energy export (-A) sampled every 15 minutes
        /// </summary>
        [DBValue("ASQ")]
        [DBDescription("PotenzaAttiva_Scambio_15")]
        EPexp_15,

        /// <summary>
        /// Reactive energy QI (+Ri) (Inductive import) sampled every 15 minutes
        /// </summary>
        [DBValue("IPQ")]
        [DBDescription("ReattivaInduttiva_Prelievo_15")]
        EQInd_15,

        /// <summary>
        /// Reactive energy QIV (-Rc) (Capacitive export) sampled every 15 minutes
        /// </summary>
        [DBValue("CPQ")]
        [DBDescription("ReattivaCapacitiva_Scambio_15")]
        EQexpCap_15,

        /// <summary>
        /// Reactive energy QIII (-Ri) (Inductive export) sampled every 15 minutes
        /// </summary>
        [DBValue("ISQ")]
        [DBDescription("ReattivaInduttiva_Scambio_15")]
        EQexpInd_15,

        /// <summary>
        /// Reactive energy QII (+Rc) (Capacitive import) sampled every 15 minutes
        /// </summary>
        [DBValue("CSQ")]
        [DBDescription("ReattivaCapacitiva_Prelievo_15")]
        EQCap_15,

        // TOTALIZZATORI in Wh e varh
        /// <summary>
        /// Total value of active energy import (+A)
        /// </summary>
        [DBValue("APT")]
        [DBDescription("PotenzaAttiva_Prelievo_Totalizzatore")]
        Tot_EP,

        Tot_EP_Curr,    //UNUSED
        Tot_EP_g,

        /// <summary>
        /// Total value of active energy import (+A) in current tariff period
        /// </summary>
        [DBValue("APM")] //Usato solo nella tabella LKV
        Tot_EP_pf,

        /// <summary>
        /// Total value of active energy export (-A)
        /// </summary>
        [DBValue("AST")]
        [DBDescription("PotenzaAttiva_Scambio_Totalizzatore")]
        Tot_EPexp,

        Tot_EPexp_Curr, //UNUSED
        Tot_EPexp_g,
        Tot_EPexp_pf,

        /// <summary>
        /// Total value of reactive energy QI (+Ri) (Inductive import)
        /// </summary>
        [DBValue("IPT")]
        [DBDescription("ReattivaInduttiva_Prelievo_Totalizzatore")]
        Tot_EQInd,

        Tot_EQInd_Curr, //UNUSED
        Tot_EQInd_g,
        Tot_EQInd_pf,

        /// <summary>
        /// Total value of reactive energy QII (+Rc) (Capacitive import)
        /// </summary>
        [DBValue("CPT")]
        [DBDescription("ReattivaCapacitiva_Prelievo_Totalizzatore")]
        Tot_EQCap,

        Tot_EQCap_Curr,     //UNUSED
        Tot_EQCap_g,
        Tot_EQCap_pf,

        /// <summary>
        /// Total value of reactive energy QIII (-Ri) (Inductive export)
        /// </summary>
        [DBValue("IST")]
        [DBDescription("ReattivaInduttiva_Scambio_Totalizzatore")]
        Tot_EQexpInd,

        Tot_EQexpInd_Curr,  //UNUSED
        Tot_EQexpInd_g,
        Tot_EQexpInd_pf,

        /// <summary>
        /// Total value of reactive energy QIV (-Rc) (Capacitive export)
        /// </summary>
        [DBValue("CST")]
        [DBDescription("ReattivaCapacitiva_Scambio_Totalizzatore")]
        Tot_EQexpCap,

        Tot_EQexpCap_Curr,  //UNUSED
        Tot_EQexpCap_g,
        Tot_EQexpCap_pf,

        /// <summary>
        /// Maximum value of active power
        /// </summary>
        [DBValue("PPA")]
        [DBDescription("PiccoPotenza_Attiva")]
        PiccoPotAtt,                    //valore istantaneo? NON è un max?

        PiccoPotAtt_Curr,               //UNUSED
        PiccoPotAtt_pf,                 //Sotto sono elencate le stesse misure per fascia

        /// <summary>
        /// Maximum value of export power
        /// </summary>
        [DBValue("PPQ")]
        [DBDescription("PiccoPotenza_Scambio")]
        PiccoPotAttExp,                 //valore istantaneo? NON è un max?

        PiccoPotAttExp_Curr,            //UNUSED
        PiccoPotAttExp_pf,              //Sotto sono elencate le stesse misure per fascia

        // MISURE POTENZE ISTANTANEE 
        /// <summary>
        /// Active energy import (+A)
        /// </summary>
        [DBValue("EPP")]
        [DBDescription("Energia_Prelievo")]
        EP,

        /// <summary>
        /// Active energy export (-A)
        /// </summary>
        [DBValue("EPE")]
        [DBDescription("Energia_Attiva_Export")]
        EPexp,

        /// <summary>
        /// Reactive energy QI (+Ri) (Inductive import)
        /// </summary>
        [DBValue("EQI")]
        [DBDescription("Energia_Reattiva_Induttiva_Prelievo")]
        EQInd,

        /// <summary>
        /// Reactive energy QII (+Rc) (Capacitive import)
        /// </summary>
        [DBValue("EQC")]
        [DBDescription("Energia_Reattiva_Capacitiva_Prelievo")]
        EQCap,

        /// <summary>
        /// Reactive energy QIV (-Rc) (Capacitive export)
        /// </summary>
        [DBValue("EXC")]
        [DBDescription("Energia_Reattiva_Capacitiva_Export")]
        EQexpCap,

        /// <summary>
        /// Reactive energy QIII (-Ri) (Inductive export
        /// </summary>
        [DBValue("EXI")]
        [DBDescription("Energia_Reattiva_Induttiva_Export")]
        EQexpInd,

        // MISURE FATTURAZIONE MENSILE 
        // Totale energia attiva prelevata (importata) in F* per il periodo di fatturazione corrente
        EEA_m,                         //Nuova
        EEA_F1_m, //UNUSED
        EEA_F2_m, //UNUSED
        EEA_F3_m, //UNUSED
        EEA_F4_m, //UNUSED
        // Energia reattiva Q1 (induttiva prelevata) in F* nel periodo di fatturazione corrente
        EERInd_m,                      //Nuova
        EERInd_F1_m, //UNUSED
        EERInd_F2_m, //UNUSED
        EERInd_F3_m, //UNUSED
        EERInd_F4_m, //UNUSED
        // Energia reattiva Q4 (capacitiva prelevata) in F* nel periodo di fatturazione corrente
        EERCap_m,                      //Nuova
        EERCap_F1_m, //UNUSED
        EERCap_F2_m, //UNUSED
        EERCap_F3_m, //UNUSED
        EERCap_F4_m, //UNUSED
        // Totale energia attiva ceduta (esportata) in F* nel periodo di fatturazione corrente
        EEAexp_m,                      //Nuova
        EEAexp_F1_m, //UNUSED
        EEAexp_F2_m, //UNUSED
        EEAexp_F3_m, //UNUSED
        EEAexp_F4_m, //UNUSED
        // Energia reattiva Q2 (capacitiva ceduta) in F* nel periodo di fatturazione corrente
        EERexpCap_m,                   //Nuova
        EERexpCap_F1_m, //UNUSED
        EERexpCap_F2_m, //UNUSED
        EERexpCap_F3_m, //UNUSED
        EERexpCap_F4_m, //UNUSED
        // Energia reattiva Q3 (induttiva ceduta) in F* nel periodo di fatturazione corrente
        EERexpInd_m,                   //Nuova
        EERexpInd_F1_m, //UNUSED
        EERexpInd_F2_m, //UNUSED
        EERexpInd_F3_m, //UNUSED
        EERexpInd_F4_m, //UNUSED

        EMaxP_m,
        EMaxP_F1_m, //UNUSED
        EMaxP_F2_m, //UNUSED
        EMaxP_F3_m, //UNUSED
        EMaxP_F4_m, //UNUSED
        ETimeStampMaxP_m,
        ETimeStampMaxP_F1_m,
        ETimeStampMaxP_F2_m,
        ETimeStampMaxP_F3_m,
        ETimeStampMaxP_F4_m,

        EMaxPexp_m,
        EMaxPexp_F1_m, //UNUSED
        EMaxPexp_F2_m, //UNUSED
        EMaxPexp_F3_m, //UNUSED
        EMaxPexp_F4_m, //UNUSED
        ETimeStampMaxPexp_m,
        ETimeStampMaxPexp_F1_m,
        ETimeStampMaxPexp_F2_m,
        ETimeStampMaxPexp_F3_m,
        ETimeStampMaxPexp_F4_m,

        DFA,    //DatiFatturazione

        //Canali generici (usati nella protezione catodica)
        /// <summary>
        /// Value from channel 1
        /// </summary>
        [DBValue("C01")]
        Canale1,

        /// <summary>
        /// Value from channel 2
        /// </summary>
        [DBValue("C02")]
        Canale2,

        /// <summary>
        /// Value from channel 3
        /// </summary>
        [DBValue("C03")]
        Canale3,

        /// <summary>
        /// Value from channel 4
        /// </summary>
        [DBValue("C04")]
        Canale4,

        /// <summary>
        /// Value from channel 5
        /// </summary>
        [DBValue("C05")]
        Canale5,

        /// <summary>
        /// Value from channel 6
        /// </summary>
        [DBValue("C06")]
        Canale6,

        /// <summary>
        /// Value from channel 7
        /// </summary>
        [DBValue("C07")]
        Canale7,

        /// <summary>
        /// Value from channel 8
        /// </summary>
        [DBValue("C08")]
        Canale8,

        /// <summary>
        /// Value from channel 9
        /// </summary>
        [DBValue("C09")]
        Canale9,

        /// <summary>
        /// Value from channel 10
        /// </summary>
        [DBValue("C10")]
        Canale10,

        /// <summary>
        /// Value from channel 11
        /// </summary>
        [DBValue("C11")]
        Canale11,

        /// <summary>
        /// Value from channel 12
        /// </summary>
        [DBValue("C12")]
        Canale12,

        /// <summary>
        /// Value from channel 1 sampled every 1 day
        /// </summary>
        [DBValue("G01")]
        Canale1_g,      //UNUSED

        /// <summary>
        /// Value from channel 2 sampled every 1 day
        /// </summary>
        [DBValue("G02")]
        Canale2_g,      //UNUSED

        /// <summary>
        /// Value from channel 3 sampled every 1 day
        /// </summary>
        [DBValue("G03")]
        Canale3_g,      //UNUSED

        /// <summary>
        /// Value from channel 4 sampled every 1 day
        /// </summary>
        [DBValue("G04")]
        Canale4_g,      //UNUSED

        /// <summary>
        /// Value from channel 5 sampled every 1 day
        /// </summary>
        [DBValue("G05")]
        Canale5_g,      //UNUSED

        /// <summary>
        /// Value from channel 6 sampled every 1 day
        /// </summary>
        [DBValue("G06")]
        Canale6_g,      //UNUSED

        /// <summary>
        /// Value from channel 7 sampled every 1 day
        /// </summary>
        [DBValue("G07")]
        Canale7_g,      //UNUSED

        /// <summary>
        /// Value from channel 8 sampled every 1 day
        /// </summary>
        [DBValue("G08")]
        Canale8_g,      //UNUSED

        /// <summary>
        /// Value from channel 9 sampled every 1 day
        /// </summary>
        [DBValue("G09")]
        Canale9_g,      //UNUSED

        /// <summary>
        /// Value from channel 10 sampled every 1 day
        /// </summary>
        [DBValue("G10")]
        Canale10_g,      //UNUSED

        /// <summary>
        /// Value from channel 12 sampled every 1 day
        /// </summary>
        [DBValue("G11")]
        Canale11_g,      //UNUSED

        /// <summary>
        /// Value from channel 12 sampled every 1 day
        /// </summary>
        [DBValue("G12")]
        Canale12_g,      //UNUSED

        //introdotto per Tlog => supero soglia

        /// <summary>
        /// Number of minutes in an hour when the value has gone over the threshold
        /// </summary>
        [DBValue("TRH")]
        Threshold_h,

        /// <summary>
        /// Number of minutes in an day when the value has gone over the threshold
        /// </summary>
        [DBValue("TRG")]
        Tot_Threshold_g,

        //INIZIO Smart Lighting Menowatt
        /// <summary>
        /// Instantaneous value of current
        /// </summary>
        [DBValue("CRS")]
        [DBDescription("Corrente Istantanea (A)")]
        Current,

        /// <summary>
        /// Instantaneous value of voltage
        /// </summary>
        [DBValue("TES")]
        [DBDescription("Tensione Istantanea (V)")]
        Voltage,

        /// <summary>
        /// Power Factor
        /// </summary>
        [DBValue("PWF")]
        [DBDescription("Power Factor")]
        PowerFactor,

        /// <summary>
        /// Noise measure (Db) sampled every hour
        /// </summary>
        [DBValue("NOH")]
        [DBDescription("Misura Rumore Oraria (Db)")]
        Noise_h,
        //FINE Smart Lighting Menowatt

        /// <summary>
        /// Total number of events in event log 0 
        /// </summary>
        [DBValue("EV0")]
        Evento0,

        /// <summary>
        /// Total number of events in event log 1 
        /// </summary>
        [DBValue("EV1")]
        Evento1,     //UNUSED

        /// <summary>
        /// Total number of events in event log 2 
        /// </summary>
        [DBValue("EV2")]
        Evento2,     //UNUSED

        /// <summary>
        /// Total number of events in event log 3 
        /// </summary>
        [DBValue("EV3")]
        Evento3,    //UNUSED

        /// <summary>
        /// Total number of events in event log 4 
        /// </summary>
        [DBValue("EV4")]
        Evento4,     //UNUSED

        /// <summary>
        /// Total number of events in event log 5 
        /// </summary>
        [DBValue("EV5")]
        Evento5,    //UNUSED

        /// <summary>
        /// Total number of events in event log 6 
        /// </summary>
        [DBValue("EV6")]
        Evento6,     //UNUSED

        /// <summary>
        /// Total number of events in event log 7 
        /// </summary>
        [DBValue("EV7")]
        Evento7,     //UNUSED

        /// <summary>
        /// Total number of events in event log 8 
        /// </summary>
        [DBValue("EV8")]
        Evento8,     //UNUSED

        /// <summary>
        /// Total number of events in event log 9 
        /// </summary>
        [DBValue("EV9")]
        Evento9,     //UNUSED

        /// <summary>
        /// Total number of events in event log 10 
        /// </summary>
        [DBValue("EVA")]
        Evento10,    //UNUSED

        /// <summary>
        /// Total number of events in event log 11 
        /// </summary>
        [DBValue("EVB")]
        Evento11,    //UNUSED

        /// <summary>
        /// Total number of events in event log 12 
        /// </summary>
        [DBValue("EVC")]
        Evento12,    //UNUSED

        /// <summary>
        /// Total number of events in event log 13 
        /// </summary>
        [DBValue("EVD")]
        Evento13,    //UNUSED

        // digitali 

        /// <summary>
        /// Value from digital input 1
        /// </summary>
        [DBValue("D01")]
        Digitale1,       //UNUSED

        /// <summary>
        /// Value from digital input 2
        /// </summary>
        [DBValue("D02")]
        Digitale2,       //UNUSED

        /// <summary>
        /// Value from digital input 3
        /// </summary>
        [DBValue("D03")]
        Digitale3,       //UNUSED

        /// <summary>
        /// Value from digital input 4
        /// </summary>
        [DBValue("D04")]
        Digitale4,       //UNUSED

        /// <summary>
        /// Value from digital input 5
        /// </summary>
        [DBValue("D05")]
        Digitale5,       //UNUSED

        /// <summary>
        /// Value from digital input 6
        /// </summary>
        [DBValue("D06")]
        Digitale6,       //UNUSED

        /// <summary>
        /// Value from digital input 7
        /// </summary>
        [DBValue("D07")]
        Digitale7,       //UNUSED

        /// <summary>
        /// Value from digital input 8
        /// </summary>
        [DBValue("D08")]
        Digitale8,       //UNUSED

        /// <summary>
        /// Value from digital input 9
        /// </summary>
        [DBValue("D09")]
        Digitale9,       //UNUSED

        /// <summary>
        /// Value from digital input 10
        /// </summary>
        [DBValue("D10")]
        Digitale10,      //UNUSED

        /// <summary>
        /// Value from digital input 11
        /// </summary>
        [DBValue("D11")]
        Digitale11,  //UNUSED

        /// <summary>
        /// Value from digital input 12
        /// </summary>
        [DBValue("D12")]
        Digitale12,  //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 0
        /// </summary>
        [DBValue("ET0")]
        Evento0Time,

        /// <summary>
        /// Timestamp of last event in event log 1
        /// </summary>
        [DBValue("ET1")]
        Evento1Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 2
        /// </summary>
        [DBValue("ET2")]
        Evento2Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 3
        /// </summary>
        [DBValue("ET3")]
        Evento3Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 4
        /// </summary>
        [DBValue("ET4")]
        Evento4Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 5
        /// </summary>
        [DBValue("ET5")]
        Evento5Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 6
        /// </summary>
        [DBValue("ET6")]
        Evento6Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 7
        /// </summary>
        [DBValue("ET7")]
        Evento7Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 8
        /// </summary>
        [DBValue("ET8")]
        Evento8Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 9
        /// </summary>
        [DBValue("ET9")]
        Evento9Time,           //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 10
        /// </summary>
        [DBValue("ETA")]
        Evento10Time,          //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 11
        /// </summary>
        [DBValue("ETB")]
        Evento11Time,          //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 12
        /// </summary>
        [DBValue("ETC")]
        Evento12Time,          //UNUSED

        /// <summary>
        /// Timestamp of last event in event log 13
        /// </summary>
        [DBValue("ETD")]
        Evento13Time,          //UNUSED

        //[DBValue("VMR")]
        //[DBDescription("Volume Inverso Misurato Giornaliero")]
        //Vm_rev_g,       //Dalle 00:00 del giorno precedente - Aggiunto per H2O Wartertech

        [DBValue("VMN")]
        [DBDescription("Volume Notturno Misurato")]
        Vm_night_g,     //Dalle 02:00 alle 05:00 - Aggiunto per H2O Wartertech

        //Aggiunte del 26/11/18
        /// <summary>
        /// Instantaneous value of upstream pressure (line 2)
        /// </summary>
        [DBValue("PUS")]
        [DBDescription("Pressione Istantanea Upstream (seconda linea)")]
        Pu2,

        /// <summary>
        /// Tank pressure
        /// </summary>
        [DBValue("PTK")]
        [DBDescription("Pressione Tank")]
        Ptank,

        /// <summary>
        /// Instantaneous value of environment pressure
        /// </summary>
        [DBValue("PEN")]
        [DBDescription("Pressione ambiente istantanea")]
        Penv,

        /// <summary>
        /// Instantaneous value of environment temperature
        /// </summary>
        [DBValue("TEN")]
        [DBDescription("Temperatura ambiente istantanea")]
        Tenv,

        /// <summary>
        /// Total measured volume on line 1
        /// </summary>
        [DBValue("WM1")]
        [DBDescription("Volume Assoluto Misurato (prima linea)")]
        Tot_Vm1,

        /// <summary>
        /// Total measured volume on line 2
        /// </summary>
        [DBValue("WM2")]
        [DBDescription("Volume Assoluto Misurato (seconda linea)")]
        Tot_Vm2,

        /// <summary>
        /// Total converted volume on line 1
        /// </summary>
        [DBValue("WB1")]
        [DBDescription("Volume Assoluto Corretto (prima linea)")]
        Tot_Vb1,

        /// <summary>
        /// Total converted volume on line 2
        /// </summary>
        [DBValue("WB2")]
        [DBDescription("Volume Assoluto Corretto (seconda linea)")]
        Tot_Vb2,

        /// <summary>
        /// Total measured volume in error condition on line 1
        /// </summary>
        [DBValue("WE1")]
        [DBDescription("Volume Assoluto Errore (prima linea)")]
        Tot_Vme1,

        /// <summary>
        /// Total measured volume in error condition on line 2
        /// </summary>
        [DBValue("WE2")]
        [DBDescription("Volume Assoluto Errore (seconda linea)")]
        Tot_Vme2,

        /// <summary>
        /// Instantaneous measured flow rate on line 1
        /// </summary>
        [DBValue("QM1")]
        [DBDescription("Portata Istantanea Misurata (prima linea)")]
        Qm1,

        /// <summary>
        /// Instantaneous measured flow rate on line 2
        /// </summary>
        [DBValue("QM2")]
        [DBDescription("Portata Istantanea Misurata (seconda linea)")]
        Qm2,

        /// <summary>
        /// Instantaneous converted flow rate on line 1
        /// </summary>
        [DBValue("QB1")]
        [DBDescription("Portata Istantanea Corretta (prima linea)")]
        Qb1,

        /// <summary>
        /// Instantaneous converted flow rate on line 2
        /// </summary>
        [DBValue("QB2")]
        [DBDescription("Portata Istantanea Corretta (seconda linea)")]
        Qb2,

        /// <summary>
        /// Instantaneous measured volume on line 1
        /// </summary>
        [DBValue("VM1")]
        [DBDescription("Consumo Istantaneo Misurato nel periodo (prima linea)")]
        Vm1,

        /// <summary>
        /// Instantaneous measured volume on line 2
        /// </summary>
        [DBValue("VM2")]
        [DBDescription("Consumo Istantaneo Misurato nel periodo (seconda linea)")]
        Vm2,

        /// <summary>
        /// Instantaneous converted volume on line 1
        /// </summary>
        [DBValue("VB1")]
        [DBDescription("Consumo Istantaneo Corretto nel periodo (prima linea)")]
        Vb1,

        /// <summary>
        /// Instantaneous converted volume on line 2
        /// </summary>
        [DBValue("VB2")]
        [DBDescription("Consumo Istantaneo Corretto nel periodo (seconda linea)")]
        Vb2,

        /// <summary>
        /// Instantaneous volume in error condition on line 1
        /// </summary>
        [DBValue("VE1")]
        [DBDescription("Consumo Istantaneo in errore nel periodo (prima linea)")]
        Ve1,

        /// <summary>
        /// Instantaneous volume in error condition on line 2
        /// </summary>
        [DBValue("VE2")]
        [DBDescription("Consumo Istantaneo in errore nel periodo (seconda linea)")]
        Ve2,

        /// <summary>
        /// Gas speed on line 1
        /// </summary>
        [DBValue("GV1")]
        [DBDescription("Velocità del gas (prima linea)")]
        GasSpeed1,

        /// <summary>
        /// Gas speed on line 2
        /// </summary>
        [DBValue("GV2")]
        [DBDescription("Velocità del gas (seconda linea)")]
        GasSpeed2,

        /// <summary>
        /// Percentage value of valve opening on line 2
        /// </summary>
        [DBValue("AP2")]
        [DBDescription("Apertura percentuale istantanea (seconda linea)")]
        Apertura2,

        //Aggiunte per il servizio idrico del 26/01/2022
        [DBValue("QNX")]
        [DBDescription("Portata minima misurata")]
        Qm_min_g,
        Qm_min_pf, //Portata minima misurata (mensile)         //UNUSED

        [DBValue("QMX")]
        [DBDescription("Portata massima misurata")]
        Qm_max_g,

        [DBValue("QMP")]
        [DBDescription("Portata massima mensile")]
        Qm_max_pf, //Portata massima misurata (mensile)

        [DBValue("VBX")]
        [DBDescription("Totalizzatore misurato di backflow")]
        Tot_Vmr_g,
        Tot_Vmr,
        Tot_Vmr_pf,

        [DBValue("VNM")]
        [DBDescription("Volume misurato notturno")]
        Vmn_g,         //UNUSED

        [DBValue("VNX")]
        [DBDescription("Totalizzatore misurato di consumo notturno")]
        Tot_Vmn,           //UNUSED
        Tot_Vmn_g,         //UNUSED

        [DBValue("TMX")]
        [DBDescription("Temperatura minima giornaliera")]
        T_min_g,

        DailyStatistics,

        [DBValue("PAV")]
        [DBDescription("Pressione media giornaliera")]
        P_avg_g,

        [DBValue("PST")]
        [DBDescription("Pressione deviazione standard giornaliera")]
        P_std_g,

        [DBValue("PMA")]
        [DBDescription("Pressione massima giornaliera")]
        P_max_g,

        [DBValue("PMI")]
        [DBDescription("Pressione minima giornaliera")]
        P_min_g,

        [DBValue("TAV")]
        [DBDescription("Temperatura media giornaliera")]
        T_avg_g,

        [DBValue("TST")]
        [DBDescription("Temperatura deviazione standard giornaliera")]
        T_std_g,

        [DBValue("TMM")]
        [DBDescription("Temperatura massima giornaliera")]
        T_max_g,

        [DBValue("PGA")]
        [DBDescription("Portata media giornaliera")]
        Qbc_avg_g,

        [DBValue("PGS")]
        [DBDescription("Portata deviazione standard giornaliera")]
        Qbc_std_g,

        [DBValue("GUA")]
        [DBDescription("Gain Up medio giornaliero")]
        GU_avg_g,

        [DBValue("GUS")]
        [DBDescription("Gain Up deviazione standard giornaliera")]
        GU_std_g,

        [DBValue("GUX")]
        [DBDescription("Gain Up massimo giornaliero")]
        GU_max_g,

        [DBValue("GUM")]
        [DBDescription("Gain Up minimo giornaliero")]
        GU_min_g,

        [DBValue("GDA")]
        [DBDescription("Gain Down medio giornaliero")]
        GD_avg_g,

        [DBValue("GDS")]
        [DBDescription("Gain Down deviazione standard giornaliera")]
        GD_std_g,

        [DBValue("GDX")]
        [DBDescription("Gain Down massimo giornaliero")]
        GD_max_g,

        [DBValue("GDM")]
        [DBDescription("Gain Down minimo giornaliero")]
        GD_min_g,

        [DBValue("SAV")]
        [DBDescription("Velocità del suono media giornaliera")]
        SS_avg_g,

        [DBValue("STD")]
        [DBDescription("Velocità del suono deviazione standard giornaliera")]
        SS_std_g,

        [DBValue("SMA")]
        [DBDescription("Velocità del suono massima giornaliera")]
        SS_max_g,

        [DBValue("SMI")]
        [DBDescription("Velocità del suono minima giornaliera")]
        SS_min_g,

        [DBValue("UER")]
        [DBDescription("EMU error")]
        Umu_error_g,

        /// <summary>
        /// Heat Energy, attenzione è un totalizzatore
        /// </summary>
        [DBValue("EHT")]
        [DBDescription("Energia_Termica ")]
        EHeat,

        /// <summary>
        /// Instantaneous value for inlet temperature
        /// </summary>
        [DBValue("TII")]
        [DBDescription("Temperatura_Istantanea_di_mandata")]
        T_In,

        /// <summary>
        /// Instantaneous value for outlet temperature
        /// </summary>
        [DBValue("TIO")]
        [DBDescription("Temperatura_Istantanea_di_ritorno")]
        T_Ou,

        /// <summary>
        /// Min value of environment temperature
        /// </summary>
        [DBValue("TMN")]
        [DBDescription("Temperatura ambiente min")]
        Tenv_min_g,

        /// <summary>
        /// Max value of environment temperature
        /// </summary>
        [DBValue("TMA")]
        [DBDescription("Temperatura ambiente max")]
        Tenv_max_g,

        /// <summary>
        /// Power Actual
        /// </summary>
        [DBValue("PZA")]
        [DBDescription("Potenza_Attuale")]
        P_Att,

    }

    public enum EventStartEnd
    {
        Inizio,
        Fine,
        NonDefinito,
        //Questa per gestire i casi di valori non previsti dal protocollo. (Capitano con Elster)
        Errore
    }

    public enum Classe
    {
        [DBValue("A")]
        [DBDescription("A")]
        A,
        [DBValue("B")]
        [DBDescription("B")]
        B,
        [DBValue("C")]
        [DBDescription("C")]
        C,
        [DBValue("D")]
        [DBDescription("D")]
        A1,
        [DBValue("E")]
        [DBDescription("E")]
        A2,
        [DBValue("G")]
        [DBDescription("G")]
        Gateway,     //Concentratore, Gateway
        [DBValue("R")]
        [DBDescription("R")]
        Cabina,      //Cabina Remi, Interconnessione, Riduttore
    }

    public enum DSTValue
    {
        [DBValue("D")]
        Disabled,
        [DBValue("E")]
        Europe,        //Regola EU di ftp://ftp.iana.org/tz/data/europe
    }

    public enum StatoComando
    {
        [DBValue("K")]
        Ko,
        [DBValue("O")]
        Ok,
        [DBValue("P")]
        Pending,
        [DBValue("A")]
        Canceled,
        [DBValue("T")]
        Timeout,
        [DBValue("I")]
        InProgress,
        [DBValue("W")]
        Waiting         //Un terzo attore lo ha preso in carico (NM per SAC, CONC per NM)
    }

    public enum TipoComando
    {
        [DBValue("C")]
        ConfigurazionePDR,          //Standard del PP
        [DBValue("R")]
        ConfigurazioneRealTime,
        [DBValue("X")]
        PreProtetto,                //Standard del MP
        [DBValue("B")]
        Broadcast,                  //Solo ggiornamento FW (?)
        [DBValue("U")]
        Unsolicited,                //Comandi nati nel SAC (CMD presente nel SAC ma non su MDM)
        [DBValue("N")]
        UnsolicitedNotify,          //Comandi nati per esigenze improvvise (chiusura valvola prepagato) che non hanno CMD nel SAC
        [DBValue("L")]
        Local
    }

    public enum ValidityCheck
    {
        [DBValue("0")]
        Ok,
        [DBValue("1")]
        Invalid,
        //[DBValue("2")]
        //OutOfRange,
        [DBValue("3")]
        Null,
        [DBValue("4")]      /*N.B. NON USare mai per salvarla dentro la LET nel DB*/
        SkipSavingForBug,
        [DBValue("9")]      /*N.B. NON lasciare che finisca in StrategyResult */
        Service
    }

    public enum InboundCommunicationMode
    {
        [DBValue("P")]
        PuntoPunto, // conc-meter
        [DBValue("M")]
        MultiPunto,
        [DBValue("N")]
        NBIoT
    }

    public enum FSAType
    {
        [DBValue("E")]
        Enrolled,
        [DBValue("V")]
        Visible,
        [DBValue("B")]
        BlackListed
    }

    public enum NTForcingType
    {
        [DBValue("X")]
        [DBDescription("Dismiss")]
        Dismiss,
        [DBValue("E")]
        [DBDescription("Enroll")]
        Enroll,
        [DBValue("L")]
        [DBDescription("LaidOff")]
        LaidOff,
        [DBValue("Y")]
        [DBDescription("Orphan")]
        Orphan,
    }

    public enum BUSINESS_CARD_ANSWER
    {
        [DBValue("A")]
        ACK,
        [DBValue("N")]
        NACK
    }

    public enum TerminalServicesAction
    {
        Start,
        Stop,
        Restart
    }

    public enum LogSource   //A questi elementi corrispondono degli indici di alcuni vettori, non creare 'buchi'! (Class Codeves)
    {
        standard = 0,
        metrological,
        metrological_alarm,
        communication,
        commparameter,
        extra,
        Source6,
        Source7,
        Source8,
        Source9,
        Source10,
    }

    public enum DinPhysicalStatus
    {
        None,
        Open,
        Closed,
    }

    public enum DinLogicalStatus
    {
        None,
        Normal,
        Active,
    }

    public enum DinInfoType
    {
        StatusChange,
        StatusReading
    }

    public enum DirectiveStatus
    {
        running,
        completed,
        failed
    }

    public enum DinStatusType
    {
        Unknown,
        Physical,
        Logical
    }

    #region Solo per la libreria esterna

    public enum ParamCategory
    {
        /// <summary>
        /// Configurazioni dispositivo (stato, apn, …)
        /// </summary>
        DeviceConfiguration,//Parameters that may be changed by the operator.
        /// <summary>
        /// Configurazioni misura (quali grandezze gestisce,…)
        /// </summary>
        MeasureConfiguration,//Configuration parameters related to measure.
        /// <summary>
        /// Diagnostica dispositivo (tampering, malfunzionamento, …)
        /// </summary>
        DeviceDiagnostics,//Data related to device diagnostic.
        /// <summary>
        /// Diagnostica misura (es out of range, errore metrologico,…)
        /// </summary>
        MeasureDiagnostics,//Data related to measure diagnostic.
        /// <summary>
        /// Dati dispositivo (livello batterie, vs firmware, …)
        /// </summary>
        DeviceInfo,//Parameters that can't be change by the operator.
        /// <summary>
        /// Dati comunicazione (livello segnale, iccid, …)
        /// </summary>
        CommunicationInfo, //Data related to communication.
    }

    public enum ParamStorageKind
    {
        /// <summary>
        /// Storico: utilizzato per storicizzare tutti i valori del tipo di dato
        /// </summary>
        History,  //Save the value every time the parameter is get
        /// <summary>
        /// Cambiamenti: utilizzato per archiviare solo i cambiamenti di valore del dato 
        /// </summary>
        Changes   //Save tne new value every time it changes
    }

    #endregion Solo per la libreria esterna

}
