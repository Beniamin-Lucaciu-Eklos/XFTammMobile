using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore
{
    public enum Profile
    {
        Amministratore,
        Profilo1,
        Profilo2,
        Profilo3,
        Profilo4
    }

    public enum Chiave
    {
        KEY_INSTALLER,
        KEY_GARANTE,
        KEY_MANAGEMENT
    }

    public enum ValType
    {
        //Aggiungere nuovi oggetti in fondo così non modifico la gestione dei precedenti.
        //Per tabella DECF
        TotVb,
        TotVme,
        TotVme_f1,
        TotVme_f2,
        TotVme_f3,
        TotVcor_f1,
        TotVcor_f2,
        TotVcor_f3,
        //Aggiunti per per la tabella DECF1
        TotVbe,
        TotVe_f1,
        TotVe_f2,
        TotVe_f3,
        //Aggiunto per per la tabella DECF2        
        QbcMaxPf,
    }

    public enum StrategyMode
    {
        GPRS_Inbound,
        GSM_Inbound,
        SMS_Inbound,
        GSM_Outbound,
        SMS_Outbound,
        Ftp,
        GPRS_RealTime,
        GSM_RealTime
    }

    public enum StatoPacchetto
    {
        Pacchetto_NACK,
        Pacchetto_atteso,
        Pacchetto_inatteso,
    }

    public enum OutboundPolicyMode
    {
        GSMPrimary,
        GSMBackup,
        GSMPrimary_SMSBackup,
        GSMBackup_SMSBackup,
        SMSPrimary,
        SMSBackup,
        NoOutbound,
        //GPRS,
    }

    public enum Classe
    {
        A,
        B,
        C,
        A1,
        A2,
        Gateway,     //Concentratore, Gateway
        Cabina,      //Cabina Remi, Interconnessione, Riduttore
    }

    //Questi erano in ReceivingService.Enumerations.cs
    public enum Protocolli
    {
        CTRV2,
        CTRV3,
        CTRV8,
        DLMS,
        WEBD,
        Elcon,
        FIOECU,
        IEC62056,
        GASNATURAL,
        GNMODBUS,
        TK102JS19DGPSTracker,
        XexunGPSTracker,
        NetworkManager,
        SNAM
    }

    public enum RifTelSACKind
    {
        SMS = 2,
        GPRS = 3,
        GSM,
        DISAB
    }

    public enum StatoFisicoDispositivo
    {
        DaConfigurare = -1,
        Sconosciuto = 0,
        Normale = 1,
        Manutenzione = 2,
        PrimoAvvio = 3
    }

    public enum ModuloBatterie
    {
        Misura = 0,
        Conversione,
        DataLogger,
        Comunicazione
    }

    public enum ModemRequestMode
    {
        SMS,
        GSM,
        NONE //usato solo per le richieste ai modem derivanti dall'outbound
    }

    public enum ModemRequestType
    {
        Outbound,
        Directive,
        Command,
        RealTime
    }

    public enum TracePeriod
    {
        Period15min = 1,
        Period1h = 2,
        Period1g = 3,
        Period1m = 4,
        Period1y = 5,
    }

    public enum TraceCPeriod
    {
        Period1h = 1,
        Period1g = 2,
        Period1m = 3,
    }

    #region SLA

    public enum FlagSLA
    {
        Disabilitato,
        Giornaliero,
        Settimanale,
        Mensile
    }

    public enum TipoSLA
    {
        Obbligatorio,
        Custom
    }

    #endregion

    public enum StatoPDR
    {
        Attivo,
        Limbo,
        Pendente,
        Rifiutato,
        Sospeso,
        Manutenzione,
        Chiuso
    }

    public enum Protocollo
    {
        CTR3,
        DLMS,
        ELCON,
        WEBD,
        MODBUS,
        IEC62056,
        SNAM,
        TECNOSYSTEM,
    }

    public enum DSTValue
    {
        Disabled,
        Europe,        //Regola EU di ftp://ftp.iana.org/tz/data/europe
    }

    public enum TipoComando
    {
        ConfigurazionePDR,
        ConfigurazioneRealTime,
        PreProtetto,
    }

    public enum TipoDataEvento
    {
        FineEvento,
        InizioEvento,
        DataSecca
    }

    public enum Soggetto
    {
        SAC,
        NM
    }

    public enum ShiftOrario
    {
        ShiftAttivo,
        NessunoShift
    }

    public enum InvioComando
    {
        Inviato,
        NonInviato
    }
	
    public enum TipoLettura
    {
        ChiusuraMese,
        Iniziale,
        Finale,
        Istantanea,
        Giornaliera
    }
	
    public enum StatoOra
    {
        OraLegale,
        OraSolare
    }

    public enum CodiceRDB
    {
        Comunicazione,
        //WarningPDR,        
        //PDRIgnored,
        //TELIgnored,        
        Ignored,
        //Timeout,
        Spam,
        Altro
    }
	
    public enum GravitaRDB
    {
        Evento,     //OK
        Warning,
        Allarme
    }
	
    public enum ProcessoRDB
    {
        Sincronizzazione,
        Diagnostica,
        Configurazione,
        Altro
    }
	
    public enum Apparato
    {
        GdM,
        SAC,
        Concentratore,
        Remi
    }
	
    public enum StatoRDB
    {
        PDRErrato,
        SIMTelErrata,
        Timeout,
        Config_Errata,
        NONE
    }

    public enum MdmCommand
    {
        //Generici
        RAW,
        RIFTEL10,
        RIFTEL20,
        WAKEUP1,
        AUTOCONNECT,
        PDR,
        DSTHANDLING,
        //DLMS
        DISCONNECT_CONTROL,
        CO2C,
        GASDENSITY,
        H2C,
        N2C,
        PCS,
        CH4C,
        RELDENSITY,
        COC,
        AIRDENSITY,
        INPUTPULSEWEIGHT,
        DLMS_DSTHANDLING,
        Firmware,
        Download,
        FRMW,
        DownloadReset,
        OFG,
        //PP4
        //REMOTEDISCONNECT,
        //Itron
        GPRSAPN,
        //FIOECU
        FIOECU_MODSTATUS,
        FIOECU_SETPOINT,
        FIOECU_COMPENSATION,
        FIOECU_SETPROFILING,
        FIOECU_FLOWLIMIT,
        FIOECU_COMMON,
        FIOECU_PATROL,
        FIOECU_SMSALARM,
        FIOECU_CUSTOMDISCONNECTION,
        //FIOECU Fase2
        FIOECU_FLOWMEASUREMENT,
        FIOECU_CNTUP,
        FIOECU_CNTDWN,
        FIOECU_CNTCOM,
        //FIOECU Fase3
        FIOECU_DIGITALDEFAULSTATUS,
        FIOECU_ANALOGINPUTS_1,
        FIOECU_ANALOGINPUTS_2,
        FIOECU_ANALOGINPUTS_3,
        FIOECU_ANALOGINPUTS_4,
        FIOECU_ANALOGINPUTS_5,
        FIOECU_ANALOGINPUTS_6,
        //FIO2
        FIO2_FLOWMEASURECONFIG,
        FIO2_FLOWMEASURESETUP,
        FIOECU_CNT,
        //NetworkManager
        CLEARDETECTIONLISTS,
        //GdF
        GDF_BBAIHIPU,    // ALARMINHIGHPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBATHIPU,    // ALARMDELAYINHIGHPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBCDHIPU,    // INTHRESHOLDHIGHPRESSURE,
        GDF_BBAILOPU,    // ALARMINLOWPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBATLOPU,    // ALARMDELAYINLOWPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBCDLOPU,    // INTHRESHOLDLOWPRESSURE,
        GDF_BBAIHIPD,    // ALARMOUTHIGHPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBATHIPD,    // ALARMDELAYOUTHIGHPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBCDHIPD,    // OUTTHRESHOLDHIGHPRESSURE,
        GDF_BBAILOPD,    // ALARMOUTLOWPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBATLOPD,    // ALARMDELAYOUTLOWPRESSUREEXCEEDEDTHRESHOLD,
        GDF_IBCDLOPD,    // OUTTHRESHOLDLOWPRESSURE,
        GDF_IBCDTAPT,    // SAMPLINGINTERVALPRESSUREMEASURES,
        GDF_IBCDTRPT,    // SAMPLINGINTERVALREGISTRATIONPRESSUREMEASURES,
        GDF_IBCDTSPT,    // SAMPLINGINTERVALREGISTRATIONSTATISTICALPRESSUREMEASURES,
        GDF_IBCDHYPU,    // INPRESSUREHYSTERISCOEFFICIENT,
        GDF_IBCDHYPD,    // OUTPRESSUREHYSTERISCOEFFICIENT,
        GDF_IBCDHEPT,    // HISTORYDEPTHPRESSUREMEASUREMENTSEARLIERALARM,
        GDF_IBCDHAPT,    // HISTORYDEPTHPRESSUREMEASUREMENTSAFTERALARM,
        GDF_BBAIDI01,    // ALARMINHIBITIONDIGITALINPUT1,
        GDF_IBATDI01,    // ALARMDELAYDIGITALINPUT1,
        GDF_BBAIDI02,    // ALARMINHIBITIONDIGITALINPUT2,
        GDF_IBATDI02,    // ALARMDELAYDIGITALINPUT2,
        GDF_BBAIDI03,    // ALARMINHIBITIONDIGITALINPUT3,
        GDF_IBATDI03,    // ALARMDELAYDIGITALINPUT3,
        GDF_BBAIDI04,    // ALARMINHIBITIONDIGITALINPUT4,
        GDF_IBATDI04,    // ALARMDELAYDIGITALINPUT4,
        GDF_BBAIDI05,    // ALARMINHIBITIONDIGITALINPUT5,
        GDF_IBATDI05,    // ALARMDELAYDIGITALINPUT5,
        GDF_BBAIDI06,    // ALARMINHIBITIONDIGITALINPUT6,
        GDF_IBATDI06,    // ALARMDELAYDIGITALINPUT6,
        GDF_BBAIDI07,    // ALARMINHIBITIONDIGITALINPUT7,
        GDF_IBATDI07,    // ALARMDELAYDIGITALINPUT7,
        GDF_BBAIDI08,    // ALARMINHIBITIONDIGITALINPUT8,
        GDF_IBATDI08,    // ALARMDELAYDIGITALINPUT8,
        GDF_IBCDTMDI,    // TIMESAMPLINGDIGITAL,
        GDF_SBCDPSWL,    // PASSWORDLOCALCONNECTION,
        GDF_SBCDPRIP,    // IPCOMMUNICATIONDRIVER,
        GDF_SBCDBKIP,    // BACKUPIPCOMMUNICATIONDRIVER,
        GDF_SBCDPRPN,    // DRIVERPORTNUMBER,
        GDF_SBCDBKPN,    // BACKUPDRIVERPORTNUMBER,
        GDF_DRIVERMAXRETRIES,
        GDF_BACKUPDRIVERMAXRETRIES,
        GDF_PRIRETRIESDELAY,
        GDF_SECRETRIESDELAY,
        GDF_SBCDTELN,    // DRIVERPHONENUMBER,
        GDF_IBCDMTUS,    // MTUMAXSIZE,
        GDF_STATIONNAME,
        GDF_BBCDRSTR,    //RESTARTSTATION,
        //UNITS
        BROADCAST_COMMAND_QUEUE,
        MAINTENANCE_WINDOW
    }

    public enum LogSource   //A questi elementi corrispondono degli indici di alcuni vettori, non creare 'buchi'! (DlmsProtocol.StrategyInformation.dtLastLoadedEvent[])
    {
        Standard = 0,
        Metrological,
        MetrologicalAlarm,
        Communication,
        CommParameter,
        Extra
    }

    public enum RTConnectionStatus
    {
        Error = 0,
        Unknown,
        NotConnected,
        Disconnecting,
        Connected,
        Connecting
    }

    public enum InboundCommunicationMode
    {
        PuntoPunto, // conc-meter
        MultiPunto
    }
	
    public enum NTDecisionType
    {
        Commands,
        Decisions
    }
	
    public enum Servizio
    {
        Elettrico,
        Gas,
        Gpl,
        Acqua,
        Catodica,
        Teleriscaldamento,
        Tutti
    }
	
    /*DBTAG
   * G,H,E,L: Servizio specifico
   * S = SmartGrid principal (Cabine, SecondiSalti)
   * C = SmartGrid Component (FIO, FIO2, Odorizzante, etc)
   * P = Catodica 
   */
    public enum RUOValue
    {
        Meter,
        Gateway,
        DataLogger,
        SecondoSalto,
        CabinaRemi,
        Odorizzante,
        FIO,
        FIO2,
        PuntoMisura,
        Alimentatore,
        Drenaggio,
        Giunto,     //GiuntoChiuso,GiuntoAperto
        AttrFerrovia,
        PuntoMisuraAnodo,
        BilanciamentoInterferenza,
        Collegamento,    //CollegamentoChiuso,CollegamentoAperto
    }

    public enum AnagraficheValidateDataMsg
    {
        CostruttoreInvalido,
        DatoMancante,
        DatoMancanteAzienda,
        DatoMancanteCostruttore,
        DatoMancanteInstallazione,
        DatoMancanteNumeroCifrePressione,
        ErrorAzienda,
        ErrorData,
        ErrorDST,
        ErrorNumTelModemDati,
        ErrorNumTelModemVoce,
        ErrorRuolo,
        IDTelelettura,
        ImpossibileScriverePDR,
        PDRFormato,
        ServizioMancante
    }

    public enum AllmTipo
    {
        ProblemiDiComunicazione,
        PDRMaiComunicante
    }
	
    public enum Lingua
    {
        IT,
        EN,
    }
	
    public enum AllmGravita
    {
        Urgente,
        Grave,
        Pianificabile,
        AvvertimentoMisura,
        AvvertimentoTecnico
    }
	
    public enum AllmRisoluzione
    {
        DaRisolvere,
        RisoluzioneInCorso,
        Risolto,
    }
	
    #region enumeration per tool SacTester
	
    public enum TipoSegnalazione
    {
        Fatal,
        Errore,
        Warning
    }
    public enum ClassSegnalazione
    {
        Urgente,
        Bug,
        Miglioria,
        NonClassificato
    }
    public enum StatoRisoluzione
    {
        New,
        InLavorazione,
        Risolto
    }
	
    #endregion

    public enum ConfigurationChange
    {
        ValidaPrimaConfigurazione = 1,  //SD.val 0 -> 1
        DaNormaleAManutenzione = 0x12,  //SD.val 1 -> 2
        DaManutenzioneANormale = 0x21   //SD.val 2 -> 1
    };

}
