using DBEnum;

namespace PersistentStore
{
    /*
    public enum Profili
    {
        Amministratore,
        Profilo1,
        Profilo2,
        Profilo3,
        Profilo4
    }

    public enum Chiavi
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
        Qbc_max_pf,
    }
    */
    public enum StrategyMode
    {
        GPRS_Inbound,
        GSM_Inbound,
        SMS_Inbound,
        GSM_Outbound,
        SMS_Outbound,
        Ftp,
        GPRS_RealTime,
        GSM_RealTime,
        GPRS_Outbound,
        NBIoT
    }

    public enum StatoPacchetto
    {
        Pacchetto_NACK,
        Pacchetto_atteso,
        Pacchetto_inatteso,
    }


    //Questi erano in ReceivingService.Enumerations.cs
    /// <summary>
    /// Identifica una strategia interna del SAC, potrebbe essere sostituito dal tipo della classe Protocol ma così dovrebbe (?)
    /// essere più veloce, al costo di doversi ricordare di aggiungere un elmento al momento di creare nuovi protocolli
    /// </summary>
    public enum Protocolli
    {
        UNSUPPORTED,
        CTRV2,                         //CTR3
        CTRV3,                         //CTR3
        CTRV8,                         //CTR3
        DLMS,                          //DLMS
        FIOECU,                        //MODB
        IEC62056,                      //IEC6
        GASNATURAL,                    //MODB
        GNMODBUS,                      //MODB
        TK102JS19DGPSTracker,          //
        XexunGPSTracker,               //
        TerranovaNetworkManager,       //
        SNAM,                          //SNAM
        TECNOSYSTEM,                   //TSGN
        CHINT,                         //CHIN
        MPX,                           //Rimonsso
        E5565,                         //5565
        UNI_13757,                     //MBUS
        CONTAZARA_NBIoT,               //CZBS
        SENSUS_GW,                     //CUST
        FAST_MODBUS,                   //MODB
        DIEHL_GW,                      //CUST Sostituire con IZAR. (Ne parlo con Simone)
        MODBUS,                        //MODBUS
        UNARETI,                       //UNARETI. Controllare Clyde
        APK_CTR,                       //APKC
        DLMS_TNV,                      //DLMS gestito tramite Wrapper
        TerranovaNetworkManagerTnv,    //Gestito con Wrapper
        GM3,                           //GazModem3
        CCMBUS                         //CCMB := Coap + Cbor + MBus usato da Kamstrup e Siemens
    }

    public enum RifTelSACKinds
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

    public enum TipoCall
    {
        GPRS,
        GSM,
        GPRSE,
        SMS_ACTFULL
    }

    public enum CommandSubfolder
    {
        Inbox,
        Running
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
        period15min = 1,
        period1h = 2,
        period1g = 3,
        period1m = 4,
        period1y = 5,
    }

    public enum TraceCPeriod
    {
        period1h = 1,
        period1g = 2,
        period1m = 3,
    }

    #region SLA

    public enum FlagSLA
    {
        [DBValue("D")]
        Disabilitato,
        [DBValue("G")]
        Giornaliero,
        [DBValue("S")]
        Settimanale,
        [DBValue("M")]
        Mensile
    }

    public enum TipoSLA
    {
        [DBValue("M")]
        Obbligatorio,
        [DBValue("C")]
        Custom
    }

    #endregion

    /// <summary>
    /// Protocollo di comunicazione usato dal dispositivo, non è detto che corrisponda al Protocol usato dal SAC (talvolta
    /// ci sono degli sviluppi custom); utile per raggruppare i COST in 'famiglie'
    /// </summary>
    public enum Protocollo
    {
        [DBValue("CTR3")]
        CTR3,
        [DBValue("DLMS")]
        DLMS,
        [DBValue("MODB")]
        MODBUS,
        [DBValue("IEC6")]
        IEC62056,
        [DBValue("SNAM")]
        SNAM,
        [DBValue("TSGN")]
        TECNOSYSTEM,
        [DBValue("CHIN")]
        CHINT,
        [DBValue("CJT1")]
        CJT188,
        [DBValue("5565")]
        E5565,
        [DBValue("MBUS")]
        MBUS,
        [DBValue("CZBS")]
        CZBUS,
        [DBValue("CUST")]
        CUSTOM,
        [DBValue("ACTF")]
        ACTFULL,
        [DBValue("GM03")]
        GM3
    }

    public enum TipoDataEvento
    {
        [DBValue("F")]
        FineEvento,
        [DBValue("I")]
        InizioEvento,
        [DBValue("N")]
        DataSecca
    }

    public enum Soggetto
    {
        SAC,
        NM
    }

    public enum InvioComando
    {
        [DBValue("S")]
        Inviato,
        [DBValue("N")]
        NonInviato
    }

    public enum TipoLettura
    {
        [DBValue("C")]
        ChiusuraMese,
        [DBValue("A")]
        Iniziale,
        [DBValue("Z")]
        Finale,
        [DBValue("I")]
        Istantanea,
        [DBValue("G")]
        Giornaliera
    }

    public enum StatoOra
    {
        [DBValue("L")]
        OraLegale,
        [DBValue("S")]
        OraSolare
    }

    public enum GravitaRDB
    {
        [DBValue("O")]
        OK,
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
        [DBValue("I")]
        AmbiguousPhoneNumber,
    }

    public enum StatoRDB
    {
        [DBValue("O")]
        OK,
        [DBValue("N")]
        NOK,
        [DBValue("K")]
        KO
    }

    public enum MdmCommandCategory
    {
        DeviceConfiguration,
        DeviceCommand,
        SACConfiguration,
        SACCommand
    }

    public enum MdmCommand
    {
        //Generici
        RAW,
        RIFTEL10,
        RIFTEL20,
        RIFTEL30,
        RIFTEL40,
        RIFTEL50,
        RIFTEL60,
        RIFTEL70,
        RIFTEL80,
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
        GDF_SBCDANIP,    // IPALARMPRIMARYDRIVER
        GDF_SBCDASIP,    // IPALARMSECONDARYDRIVER
        GDF_SBCDDANP,    // PORTALARMPRIMARYDRIVER
        GDF_SBCDDASP,    // PORTALARMSECONDARYDRIVER
        GDF_COMMPRIDRIVERMAXRETRIES,
        GDF_COMMSECDRIVERMAXRETRIES,
        GDF_ALARMPRIDRIVERMAXRETRIES,
        GDF_ALARMSECDRIVERMAXRETRIES,
        GDF_COMMPRIDRIVERRETRIESDELAY,
        GDF_COMMSECDRIVERRETRIESDELAY,
        GDF_ALARMPRIDRIVERRETRIESDELAY,
        GDF_ALARMSECDRIVERRETRIESDELAY,
        GDF_SBCDTELN,    // DRIVERPHONENUMBER,
        GDF_IBCDMTUS,    // MTUMAXSIZE,
        GDF_BBCDA23G,    //Network mode: 2G/3G
        GDF_SBCDLITR,    //Labels dello stato normale dei tor
        GDF_SBCDLIAO,    //Labels dello stato alterato dei tor
        GDF_SBCDLIAN,    //Labels degli ingressi analogici (Pu e Pd)
        GDF_SBCDLIBA,    //Labels di allarme soglia bassa (Pu e Pd)
        GDF_SBCDLIAH,    //Labels di allarme soglia alta (Pu e Pd)
        GDF_SBCDFSTA,    //Ftp ip address user name e password
        GDF_STATIONNAME,
        GDF_BBCDRSTR,    //RESTARTSTATION,
        GDF_BBCDREFW,    //Aggiorna il flag di download firmware
        GDF_MDPERTU, //Modifica password di connessione locale
        GDF_END_SESSION, //GRDF end session
        //UNITS
        BROADCAST_COMMAND_QUEUE,
        MAINTENANCE_WINDOW,
        RADIO_CHANNEL,
        //
        PC_CHANNEL,
        PC_LOG,
        PC_LOG_READ,
        RILT,
        RESET_EVE_MET,
        BROAD,
        //METERSIT
        METERSITGPRSAPN,
        RIFTELP,
        PC_OFF,
        GASPARAMS,
        //Enigma
        GPRSCONFIG,
        MODEMCONFIG,
        TARIFF_RATES,
        LOG_STORE_PERIOD,
        SPECIAL_DAYS,
        CHANGE_CONTRACT_PROFILE,
        SEASON_PROFILE_TARIFF_TABLE,
        WEEK_PROFILE_TARIFF_TABLE,
        DAY_PROFILE_TARIFF_TABLE,
        DATA_REQ,
        PUSH_PERIOD,
        // Elettrico
        SET_CLOCK,
        TODAY_LOAD_PROFILE,
        PGV,
        READINGS_SETUP,
        SERVICECONNECT,
        MODEMWINDOWWAKEUP,
        MAINTENANCEWAKEUP,
        PUSH_UNITS12_1,
        PUSH_UNITS12_2,
        PUSH_UNITS12_3,
        PUSH_UNITS12_4,
        PUSH_UNITS12_RF,
        PUSH_UNITS34_RF,
        NBIOT_TIMEOUTS,
        IMSETUP,
        //AUSY
        AUSY_CONFIG_MACCHINA,
        GPRSAPN_AUSY,
        ANALOGINPUTS_AUSY,
        //DED
        ANALOGINPUTS_DED,
        SET_PIN,
        //FIORENTINI_SSM_ICON250_LTE
        PGV_USA,
        ALARMMASK,
        DOUT_WRITE,
        PressureThresholds,
        ResetDiagnostic,
        SNAPSHOT_PERIOD,
        NBIOTBANDS,
        PLMN,
        CATMNBPRIORITY,
        PROVERPULSE,
        NIGHT_CONSUMPTION,
        FLOW_THRESHOLD_SETTINGS,
        ASSOCIATED_PDR,
        AUTOCONNECT_MODUS,
        WATER_CONSUMPTION,
        WATER_FREEZING_GUARD_TEMP,
        BLACKLIST_MGT,
        //Set clock di smartgrid
        SET_CLOCK_TSG,
        NBIOT_SETUP,
        PUSH_UNITS13_1,
        PUSH_UNITS13_2,
        PUSH_UNITS13_3,
        PUSH_UNITS13_4,
        ICCID_READING,
        PGV_SAGEMCOM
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

    public enum RTCommandStatus
    {
        NotConnected = 0,
        Queued,
        Delivered
    }

    public enum NTDecisionType
    {
        [DBValue("C")]
        Commands,
        [DBValue("D")]
        Decisions
    }

    public enum NoOfRecordsToSelect
    {
        OneOrMore = 0,
        MoreThanOne = 1,
        NoOne = 2
    }

    /*DBTAG
   * G,H,E,L: Servizio specifico
   * S = SmartGrid principal (Cabine, SecondiSalti)
   * C = SmartGrid Component (FIO, FIO2, Odorizzante, etc)
   * P = Catodica 
   */
    public enum RUOValue
    {
        [DBValue("M")]
        [DBTags("G,H,E,L")]
        Meter,
        [DBValue("G")]
        [DBTags("G,H,E,L")]
        Gateway,
        [DBValue("D")]
        [DBTags("H,S,C")]
        DataLogger,
        [DBValue("S")]
        [DBTags("S")]
        SecondoSalto,
        [DBValue("C")]
        [DBTags("S")]
        CabinaRemi,
        [DBValue("O")]
        [DBTags("C")]
        Odorizzante,
        [DBValue("F")]
        [DBTags("C")]
        FIO,
        [DBValue("2")]
        [DBTags("C")]
        FIO2,
        [DBValue("P")]
        [DBTags("P")]
        PuntoMisura,
        [DBValue("A")]
        [DBTags("P")]
        Alimentatore,
        [DBValue("E")]
        [DBTags("P")]
        Drenaggio,
        [DBValue("T")]
        [DBTags("P")]
        Giunto,     //GiuntoChiuso,GiuntoAperto
        [DBValue("R")]
        [DBTags("P")]
        AttrFerrovia,
        [DBValue("N")]
        [DBTags("P")]
        PuntoMisuraAnodo,
        [DBValue("I")]
        [DBTags("P")]
        BilanciamentoInterferenza,
        [DBValue("H")]
        [DBTags("P")]
        Collegamento,    //CollegamentoChiuso,CollegamentoAperto
    }

    public enum MultiLineErrorMsg
    {
        MissingData,
        MissingUserCode,
        MissingUserDescription,
        MissingAddress,
        MissingService,
        MissingProtocol,
        MissingInstallationDate,
        MissingLatitude,
        MissingLongitude,
        MissingCompanyName,
        MissingSerialNumber,
        MissingDriverName,
        MissingCompanyIDN,
        MissingIDTLT,
        MissingUserCodeIDTLT,
        MissingProfstr,
        MissingKeyManagement,
        MissingKeyInstaller,
        MissingKeyNetwork,
        MissingKeyGarante,
        MissingKeyBroadcast,
        MissingUsn0str,
        MissingPsw0,
        MissingUsn1str,
        MissingPsw1,
        WrongUserCodeFormat,
        WrongUserCodeLenght,
        WrongZone,
        WrongPlantName,
        WrongCompanyName,
        WrongRole,
        WrongTimeZone,
        WrongDST,
        WrongCathodicSystem,
        WrongUserCode,
        WrongDriverName,
        WrongDateTimeFormat,
        WrongPhoneNumberFormat,
        WrongProfstr,
        WrongUsn0str,
        WrongUsn1str,
        WrongIDTLT,
        WrongService,
        UserCodeNotFound,
        IDTLTNotFound,
        PluginNotFound,
        DiscoNotFound,
        SerialNumberAlreadyExists,
        UserCodeAlreadyExists,
        IDTLTAlreadyExists,
        InternalWriteMISError,
        InternalWriteUTEError,
        InternalWriteCFGError,
        InternalWriteModemError,
        InternalWriteSIMError,
        InternalWriteCombinedError,
        InternalWriteConverterError,
        InternalUpdateMISError,
        InternalUpdateUTEError,
        InternalUpdateCFGError,
        InternalUpdateModemError,
        InternalUpdateSIMError,
        InternalUpdateConverterError,
        InternalUpdateCombinedError,
        InternalSACCreateError,
        InternalSACUpdateError,
        InternalException,
        InternalWriteImage,
        InternalUpdateImage,
        InternalWriteLine,
        InternalUpdateLine,
        InternalSacSaveOrphanKey,
        InternalSacDeleteOrphanKey,
        InternalSacUserCodeAlreadyExists,
        InternalSacPrimaryTelephoneNumberAlreadyExists,
        InternalSacSecondaryTelephoneNumberAlreadyExists,
        InternalSacIDTLTAlreadyExists,
        InternalSacUserCodeNotFound,
        SaveOrphanKey,
        GenericError,
        FatalError,
        AccessDenied,
        Succeded,
    }

    public enum AlarmType
    {
        [DBValue("B")]
        [DBTags("G")]
        [DBDescription("Batteria")]
        Battery,
        [DBValue("G")]
        [DBTags("G")]
        [DBDescription("Segnale")]
        Signal,
        [DBValue("S")]
        [DBTags("G")]
        [DBDescription("Evento")]
        Event,
        [DBValue("N")]
        [DBTags("G")]
        [DBDescription("Problemi di comunicazione")]
        CommunicationProblem,
        [DBValue("P")]
        [DBTags("G")]
        [DBDescription("Consumi Anomali")]
        AbnormalConsumption,
        [DBValue("M")]
        [DBTags("G")]
        [DBDescription("PDR Mai Comunicante")]
        NeverCommunicating,
        [DBValue("I")]
        [DBTags("G")]
        [DBDescription("PDR Inatteso")]
        UnexpectedDevice,
        [DBValue("Q")]
        [DBTags("S")]
        [DBDescription("Portata")]
        FlowRateProblem,
        [DBValue("R")]
        [DBTags("S")]
        [DBDescription("Pressione")]
        PressureProblem,
        [DBValue("D")]
        [DBTags("S")]
        [DBDescription("DiagnosticaBase")]
        BasicDiagnostic,
        [DBValue("A")]
        [DBTags("S")]
        [DBDescription("DiagnosticaAvanzata")]
        AdvancedDiagnostic,
        [DBValue("C")]
        [DBTags("G")]
        [DBDescription("Errori di comunicazione")]
        CommunicationError,
        [DBValue("F")]
        [DBTags("S")]
        [DBDescription("Allarme di campo")]
        FieldAlarm,
    }

    public enum AlarmSeverity
    {
        [DBValue("H")]
        [DBTags("S")]
        [DBDescription("Urgente")]
        Urgent,
        [DBValue("G")]
        [DBTags("S")]
        [DBDescription("Grave")]
        Serious,
        [DBValue("P")]
        [DBTags("")]
        [DBDescription("Pianificabile")]
        Smooth,
        [DBValue("W")]
        [DBTags("")]
        [DBDescription("Avvertimento Misura")]
        MetrologicalWarning,
        [DBValue("T")]
        [DBTags("S")]
        [DBDescription("Avvertimento Tecnico")]
        TechnicalWarning
    }

    public enum AlarmStatus
    {
        [DBValue("D")]
        [DBDescription("Da Risolvere")]
        ToBeSolved,
        [DBValue("C")]
        [DBDescription("Risoluzione In Corso")]
        FixInProgress,
        [DBValue("R")]
        [DBDescription("Risolto")]
        Solved,
    }

    public enum Lingua
    {
        [DBValue("IT")]
        [DBDescription("Italiana")]
        IT,
        [DBValue("EN")]
        [DBDescription("Inglese")]
        EN,
        [DBValue("FR")]
        [DBDescription("Francese")]
        FR,
        [DBValue("CN")]
        [DBDescription("Chinese")]
        CN,
        [DBValue("AR")]
        [DBDescription("Araba")]
        AR,
        [DBValue("ES")]
        [DBDescription("Spagnolo")]
        ES,
        [DBValue("RU")]
        [DBDescription("Russo")]
        RU,
        [DBValue("SR")]
        [DBDescription("Serbian")]
        SR,
        [DBValue("PT")]
        [DBDescription("Portoghese")]
        PT
    }

    public enum OptionFilter
    {
        Like,
        Equal,
    }

    public enum GUIDictionaryType
    {
        Costruttore
    }

    public enum ITRON_Type
    {
        R1,
        R2_CELL
    }

    public enum ItronLoraModel
    {
        Intelis = 1,
        Cyble5 = 2,
    }

    #region enumeration PrePaid

    public enum PrePaymentMode
    {
        [DBValue("E")]
        Enable,
        [DBValue("D")]
        Disable
    }

    #endregion

    #region enumeration per tool SacTester
    public enum TipoSegnalazione
    {
        [DBValue("F")]
        [DBDescription("FATAL")]
        Fatal,
        [DBValue("E")]
        [DBDescription("ERROR")]
        Errore,
        [DBValue("W")]
        [DBDescription("WARNING")]
        Warning
    }

    public enum ClassSegnalazione
    {
        [DBValue("U")]
        [DBDescription("Urgente")]
        Urgente,
        [DBValue("B")]
        [DBDescription("Bug")]
        Bug,
        [DBValue("M")]
        [DBDescription("Miglioria")]
        Miglioria,
        [DBValue("N")]
        [DBDescription("Non Classificato")]
        NonClassificato
    }

    public enum StatoRisoluzione
    {
        [DBValue("N")]
        [DBDescription("New")]
        New,
        [DBValue("L")]
        [DBDescription("In Lavorazione")]
        InLavorazione,
        [DBValue("R")]
        [DBDescription("Risolto")]
        Risolto
    }
    #endregion

    #region enumeration per NMPlugin

    public enum NMPluginType
    {
        [DBValue("T")]
        Terranova,
        //Obsoleta
        //[DBValue("H")]
        //Huawei,
        [DBValue("R")]
        Telereading,
        [DBValue("U")]
        Urmet,
        [DBValue("A")]
        ACSM,
        [DBValue("P")]
        Patavina,
        [DBValue("M")]
        TTS,
        [DBValue("L")]
        UrmetLoRa,
        [DBValue("N")]
        Netmore,
        [DBValue("I")]
        Netmore_NotInstalled,
        [DBValue("C")]
        Chirpstack,


    }

    #endregion


    public enum SACTable
    {
        [DBValue("LET")]
        Letture,
        [DBValue("CTO")]
        CurveOrarie,
        [DBValue("CTQ")]
        CurveQuartorarie,
        [DBValue("CTV")]
        CurveVariabili,     //Unused, but kept for compatibility
        [DBValue("EVE")]
        Eventi,
        [DBValue("RDB")]
        RegistroDiBordo,
        [DBValue("CTC")]
        CurveCampagne,
        [DBValue("CFG")]
        Configurazioni,
    }

    public enum RequestCode : byte
    {
        //Client --> Server
        TraceMeasure = 84,         //'T' Richiesta TraceMeasure
        TraceMeasureLastTime = 76, //'L' Richiesta TraceMeasureLastTime    UNUSED
        Registries = 85,           //'U' Richiesta anagrafica (solo quelle cambiate) 
        SinglePDR = 65,            //'A' Richiesta di una particolare anagrafica
        Continue = 71,             //'G' Pronto a ricevere una nuova trasmissione
        CloseSession = 88,         //'X' Chiusura connessione
        //Server --> Client
        ToBeContinued = 67,        //'C' La risposta alla richiesta è parziale
        Completed = 70,            //'F' La richiesta è stata completamente esaudita
        DatiMinimi = 68            //'D' Richiesta DatiMinimi
    }

    public enum UNITSType
    {
        TCP_GPRS,
        TCP_NBIOT,
        UDP_GPRS,
        UDP_NBIOT
    }

    public enum MDMType
    {
        NONE,
        MDM2,
        MDM3,
        IV,
        MDM3WH
    }

    public enum RSDED_PeriodicRequestType
    {
        None = 0,       //Not used
        Information = 1,
        Parameters = 2,
        All = 3
    }

    public enum MeasureType
    {
        Daily,
        DailyError,
        HourlyFlowrate,
        Billing,
        BillingError,
        BillingMax,
        Current,
        CurrentError
    }

    public enum ErrorResponse
    {
        Success,
        ModemConnect,
        ModemBusy,
        ModemNoAnswer,
        ModemNoCarrier,
        ModemError,
        SocketError,
        Error
    }

    public enum ConnectionType
    {
        [DBValue("GPRS")]
        GPRS,
        [DBValue("NBIOT")]
        NBIOT,
        [DBValue("RF")]
        RF,
        [DBValue("DEFAUL")]
        Default,
    }
}