using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications.DataManagers
{
    public static class FioInfo
    {
        public static byte[] BuildAES256Key(byte[] keyOrigin)
        {
            byte[] key = new byte[32];
            Array.Copy(keyOrigin, 0, key, 0, keyOrigin.Length);
            Array.Copy(keyOrigin, 0, key, 16, keyOrigin.Length);
            return key;
        }

        //Archivio per extractJournalEvent popolato dalla costruzione di Smartlog_Interpreter
        //Inserito qui per nascondere gli interpreti al DataManager
        public static JournalEventsHelper GrdfEventJournal;
    }

    public class JournalEventsHelper
    {
        //Serve per decifrare l'evento del giornale degli eventi che indica la modifica di un parametro di configurazione.
        //So che il registro è nella master table: dal numero di registro devo trovare l'oggetto. 
        //Pongo come condizione che almeno una delle stringhe LocalChangeParameterCode, RemoteChangeParameterCode o SMSChangeParameterCode sia popolata
        public JournalEventsHelper(Dictionary<FIOObjectId, FioLogicalObject> fullDiz)
        {

            Dictionary<FIOObjectId, FioLogicalObject>  tmp = fullDiz.Where(kvp => kvp.Value.Tipo == FIODatabaseType.MasterTable &&
                                     kvp.Value.grdfAdditionalInfo != null
                                     && (!string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.LocalChangeParameterCode) || !string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.RemoteChangeParameterCode) || !string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.SMSChangeParameterCode)))
                                     .ToDictionary(t => t.Key, t => t.Value);

            JournalEvents = fullDiz.Where(kvp => kvp.Value.Tipo == FIODatabaseType.MasterTable &&
                                                 kvp.Value.grdfAdditionalInfo != null
                                                 && (!string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.LocalChangeParameterCode) || !string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.RemoteChangeParameterCode) || !string.IsNullOrEmpty(kvp.Value.grdfAdditionalInfo.SMSChangeParameterCode)))
                                                 .ToDictionary(t => t.Value.RegisterAddress, t => (t.Key, t.Value));
        }
        readonly Dictionary<UInt16, (FIOObjectId, FioLogicalObject)> JournalEvents;

        public (FIOObjectId, FioLogicalObject) GetGrdfModificationParameterCode(ushort register)
        {
            if (JournalEvents.TryGetValue(register, out (FIOObjectId, FioLogicalObject) result))
                return result;
            return (FIOObjectId.UNKNOWN, new FioLogicalObject(FIOModule.UNKN, 0, FIODatabaseType.UNKNOWN, 0));
        }
    }

    public enum FIOObjectId
    {
        UNKNOWN,
        RAW,
        //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD 
        NumberOfSlaves,
        SlaveTypePeCD,
        FIO1ClockPeCD,
        CommandRegister,
        IndirizziECU,
        VersioneProtocollo,
        StatusPeCD,
        SmsAlarms,
        //Oggetti sul 1° Slave di tipo 1 (MasterTable) su più moduli (ECU1, ECU2)
        //        FIO1ClockECU,
        LogStartTimeStamp,
        EndOfConventionalDay,
        StatusECU,
        //Oggetti sul 1° Slave di tipo 2 (aquisition) su più moduli (ECU1, ECU2)
        RtMacroBlock2,
        DigIActiveLevel,
        DigICurrentValue,
        Rec_Analog_In,
        //Oggetti su più Slave di tipo 3 (log) su più moduli (ECU1, ECU2)
        LogRecord,
        SampleTime,
        MaxRecords,
        LogParameters,
        LogSelector,
        AutoConnect,


        //Oggetti sul 1° Slave di tipo 4 (allarmi) su più moduli (ECU1, ECU2)
        Rec_All_All, //Ai + Dig
        Rec_All_Ai,
        Rec_All_Ai1,
        Rec_All_Ai2,
        Rec_All_Ai3,
        Rec_All_Ai4,
        Rec_All_Ai5,
        Rec_All_Ai6,
        //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
        RtMacroBlock7,
        ParRemoteShtdwn,
        Diagnostic,
        MaintenanceStatus,
        MOD_status, //0x001700EA oppure 0x001700CC ??
        P_SetPoint,
        LIM_status,
        QLim,
        Qb,
        Counters,
        CounterUP,   //<---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
        CounterDOWN, //<---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
        CounterCOM,  //<---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
        CounterUP2,  //<---------- SOLO FIO2
        CounterDOWN2,//<---------- SOLO FIO2
        //Oggetti per la lettura dei parametri di funzionamento
        //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD
        ParSacAddress,
        ParPatrols,
        //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
        ParFlowMeasure2,
        ParRemote,
        ParCommons,
        ModSetCmd,
        PasSetCmd,
        ParFlowMeasure1,
        ParFlowMeasureID,
        //EUMSet,
        //EUMReset,
        //EUM_CMD,
        ParProfileDay1Get,
        ParProfileDay2Get,
        ParProfileDay3Get,
        ParProfileDay4Get,
        ParProfileDay5Get,
        ParProfileDay6Get,
        ParProfileDay7Get,
        ParProfileDay1Set,
        ParProfileDay2Set,
        ParProfileDay3Set,
        ParProfileDay4Set,
        ParProfileDay5Set,
        ParProfileDay6Set,
        ParProfileDay7Set,
        ParCompensation,
        ParCompensationSet,
        //---Fio2 -------------------------------------------------------------------------------------------------
        FIO_mode,
        ClockGet,
        ClockSet,
        //FIO2ActualStatusDiagnostic,
        Qb1,
        Qb2,
        //FIO2LogCommand,
        LogStatus,
        //RtMacroBlockAlarm,
        RtMacroBlockStatus,
        Rec_All_Dig,
        MOD_SetCmd,
        InputCounterType,
        PulseTypeSelector1,
        PulseTypeSelector2,
        FIO2OPCmode,

        FlowMeasureBlock1,
        FlowMeasureBlock2,
        AirRelativeDensity,
        IndirectFloConstantsLine1,
        IndirectFloConstantsLine2,
        //CMD_TAB,

        //GdF
        GdFPu,
        GdFPd,
        GdFPuAndPd,
        GdFPuFullRange,
        GdFPdFullRange,
        GdFPressureFullRanges,
        GdFHourlyMeasuredVolume,
        GdFParameters1,
        GdFParameters2,
        GdFParameters1And2,
        //GdFReadings,
        GdFAlarmStatus,
        GdFActivationComptage,
        GdFTotalizer,
        //GdFTotalizerDecimal,
        //GdFTotalizerInteger,
        GdFPdAlarmStatus,
        GdFPuAlarmStatus,
        GdFFaultStatus,
        GdFLog1Record,
        GdFLog2Record,
        GdFLog3Record,
        GdFDifferenceArchiveRecord,
        GdFLogPressureRecord,
        GdFLogVolumeRecord,
        GdFLogStatisticsRecord,
        GdFGsmNetworkList,
        GdFGsmNetworkRecord,
        DifferenceRecordsCnt,
        DifferenceRecordsDelete,
        //GdFPublicParameters,
        //GdFCurrentStationData,
        GdFStationId,
        GdFNetworkMode,
        GdFLoginPassword,
        GdFChangePassword,
        GdFModemRebootTime,
        GdFCallReason,
        GdFFwDownloadRunningFlag,
        GdFCallCurrentActionAndStatus,
        GdFCallCurrentAction,
        GdFCallCurrentStatus,
        GdFSmsAskedMultiHistoryDepth,
        GdFNumbOfIntPartDigits,
        GdFPressureMeasuresHistoryDepth,
        GdFMultiValuesHistoryDepth,
        GdFJournalEventHistoryDepth,
        GdFAlarmsEnable,
        GdFPuFaultHighFilter,
        GdFPuFaultLowFilter,
        GdFPdFaultHighFilter,
        GdFPdFaultLowFilter,
        GdFDIN1FaultFilter,
        GdFDIN2FaultFilter,
        GdFDIN3FaultFilter,
        GdFDIN4FaultFilter,
        GdFDIN5FaultFilter,
        GdFDIN6FaultFilter,
        GdFDIN7FaultFilter,
        GdFDIN8FaultFilter,
        GdFPuFaultThresholdHigh,
        GdFPuFaultThresholdLow,
        GdFPuHysteresis,
        GdFPdFaultThresholdHigh,
        GdFPdFaultThresholdLow,
        GdFPdHysteresis,
        GdFPressureAcquisitionPeriod,
        GdFPressureRegistrationPeriod,
        GdFStatisticalPressureRegistrationPeriod,
        GdFDigitalAcquisitionPeriod,
        GdFPressureDephtBeforeAlarm,
        GdFPressureDepthAfterAlarm,
        GdFPulseWeight,
        GdFCommunicationPrimaryDestination,
        GdFCommunicationSecondaryDestination,
        GdFCommunicationPrimaryPort,
        GdFCommunicationSecondaryPort,
        GdFCommunicationPrimaryMaxRetries,
        GdFCommunicationSecondaryMaxRetries,
        GdFCommunicationPrimaryRetriesDelay,
        GdFCommunicationSecondaryRetriesDelay,
        GdFAlarmPrimaryDestination,
        GdFAlarmPrimaryPort,
        GdFAlarmSecondaryDestination,
        GdFAlarmSecondaryPort,
        GdFAlarmPrimaryMaxRetries,
        GdFAlarmSecondaryMaxRetries,
        GdFAlarmPrimaryRetriesDelay,
        GdFAlarmSecondaryRetriesDelay,
        GdFSMSAlarmsNumber,
        GdFIPMTU,
        GdFApnUserNameAndPwd,
        GdFApn,
        GdFApnUserName,
        GdFApnPassword,
        GdFPuCurrentHighRes,
        GdFPuMaxOffset,
        GdFPuCurrentOffset,
        GdFPdCurrentHighRes,
        GdFPdMaxOffset,
        GdFPdCurrentOffset,
        GdFNumbOfDecPartDigits,
        GdFPowerSupplyType,
        GdFStationName,
        GdFLocalPassword,
        GdFSIMICCID,
        GdFSIMPin,
        GdFCommandRegister,
        GdFNetworkSearchStatus,
        GdFNetworkSearchPercentage,
        GdFSignalAcquisitionInterval,
        GdFPuCalibSensorId,
        GdFPuCalibrationCommand,
        GdFPuCalibrationData,
        GdFPdCalibrationData,
        GdFMaintData,
        GdFIMEI,
        GdFIMSI,
        GdFPuSerialNumber,
        GdFPdSerialNumber,
        GdFPuPartNumber,
        GdFPdPartNumber,
        GdFOperatorDelay,
        //GdFDSTSetup,
        GdFFaultsEnable,
        GdFTORFaultStatusLabels,
        GdFTOR1FaultStatusLabel,
        GdFTOR2FaultStatusLabel,
        GdFTOR3FaultStatusLabel,
        GdFTOR4FaultStatusLabel,
        GdFTOR5FaultStatusLabel,
        GdFTOR6FaultStatusLabel,
        GdFTOR7FaultStatusLabel,
        GdFTOR8FaultStatusLabel,
        GdFTORNormalStatusLabels,
        GdFTOR1NormalStatusLabel,
        GdFTOR2NormalStatusLabel,
        GdFTOR3NormalStatusLabel,
        GdFTOR4NormalStatusLabel,
        GdFTOR5NormalStatusLabel,
        GdFTOR6NormalStatusLabel,
        GdFTOR7NormalStatusLabel,
        GdFTOR8NormalStatusLabel,
        GdFLabelsAndRemainingData,
        GdFLabels,
        GdFPLabels,
        GdFPuLabel,
        GdFPdLabel,
        GdFPAlarmHighLabels,
        GdFPuAlarmHighLabel,
        GdFPdAlarmHighLabel,
        GdFPAlarmLowLabels,
        GdFPuAlarmLowLabel,
        GdFPdAlarmLowLabel,

        GdFJournalEventCounter,
        GdFJournalEventRecord,
        //GdFExternPowerSupplyState,
        //GdFNewDataRecordNumber,
        GdFFirmwareFtpServerData,
        GdFDinAlarmLevelMask,

        //--Comuni a FIO1 e FIO2 ----------------------------------------------------------------------------------
        Login,
        ConnectionPassword,
        SerialNumber,
        VersioneFirmware,
        AutonomiaBatterie,
        BatteryUtilization,
        CampoGSM,
        //Oggetti sul 1° Slave di tipo 5 (eventi) su più moduli (P&CD, ECU1, ECU2, FIO2)
        LoggedEventsCnt,
        EventSelector,
        StartEventReading,
        EventRecord,
        EventDelete,
        //Oggetti sul 1° Slave di tipo 4 (allarmi) su più moduli (ECU1, ECU2, FIO2)
        LoggedAlarmsCnt,
        AlarmSelector,
        StartAlarmReading,
        AlarmRecord,
        //GdFAlarmRecordPrimary,
        //GdFAlarmRecordSecondary,
        AlarmDelete,
        //
        StoredRecords,
        //
        //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2, FIO2)
        ParLimitation,
        IdentificationCode, //EXPLORER_DL
        //FirmwareVersion,  //EXPLORER_DL
        ParPatrolsExplorer, //EXPLORER_DL
        //Fine comunicazione
        END_DATA_COMMUNICATION,
        //END_DATA_COMMUNICATION2, //EXPLORER_DL Perché differenziarlo se c'è un apposito interprete?

        //||||||||||||||||||||||||||||||||||||||||||||||||||Oggetti inseriti MLC. Da controllare|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||        
        //Master table :
        //LoggerStartDate,
        //ActualWeekDay,
        //Event :
        //EventLoggingStrategy,
        //Logger :
        //RecordSize,
        //RecordStructure,
        //SetCursorPosition,
        //LoggingStrategy_SLAVE,
        //LoggingType_SLAVE,
        //LogCommandSlave,
        //LogStatus_SLAVE,
        GSM_PhoneNumber,
        CallStrategyInfo1,
        CallStrategyInfo2,
        CallStrategyInfo3,
        CallStrategyInfo4,
        CallCentroInfo1,
        CallCentroInfo2,
        CallCentroInfo3,
        CallCentroInfo4,

        SMSActive,
        //MemoryDimension_SLAVE,
        //LogSampleInfo_SLAVE
        // mettere tutti insieme
        NumberLine, // numero linee del fio 
        DayLightSaving,
        PuFS,
        Pu2FS,
        PdFS,
        PtankFS,
        Pu2SensorType, //
        PtankSensortype,

        //|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
    }

    public enum FIOChannel
    {
        Default = 0,
        Common,
        Line1,
        Line2
    }

    public enum FIOModule
    {
        UNKN = 0,
        PeCD = 1,           //indirizzo MODBUS in registro 223 (assumo valido il valore 20 di default altrimenti come faccio a raggiungerlo????)
        ECU1 = 2,           //indirizzo MODBUS in registro 224 (default 0)
        ECU2 = 3,           //indirizzo MODBUS in registro 225 (default 10)
        FIO2 = 4            //indirizzo MODBUS in registro 246 (assumo valido il valore 0 di default altrimenti come faccio a raggiungerlo?) ** FIO2 **
    }

    //********** Tipo di Slave ***********
    //-T--- P&CD ------- ECUx
    // 1    MasterTable  MasterTable
    // 2                 Acquisition
    // 3                 Logger
    // 4    Alarm        Alarm
    // 5    Event        Event
    // 6                 FlowComputer
    // 7                 System  
    public enum FIODatabaseType : ushort
    {
        UNKNOWN = 0,
        MasterTable = 1,
        Acquisition = 2,
        Logger = 3,
        Alarm = 4,
        Event = 5,
        FlowComputer = 6,
        FioSystem = 7,
        GdfDifferences = 8,
        GdfAlarmsEvents = 9,
        GdfJournalEvents = 10,
        GdfConfigTable = 11
    }

    //Bruttissimo. Un enumerativo per indicare su quale tipo C# deve essere mappato l'oggetto.
    //Serve per l'estrazione degli eventi del giornale degli eventi di GrDF.
    public enum GrdfMappingType
    {
        None,
        TypeUshort,
        TypeUint,
        TypeFloat,
        TypeAsciiString,
        TypeString,
    }

    //----------------------------------------------------------------------------------

    /// <summary>
    /// Oggetto mmnemonico: dal suo ID e dal Canale (ed con il progressivo per i LOGs) è possibile risalire all'oggetto logico
    /// </summary>
    public class FioMnemonicObject
    {
        public FIOObjectId id;
        public FIOChannel channel; //Canale
        public uint Progressivo;
        public FioMnemonicObject(FIOObjectId id)
            : this(id, FIOChannel.Default, 0) { }
        public FioMnemonicObject(FIOObjectId id, FIOChannel channel)
            : this(id, channel, 0) { }
        public FioMnemonicObject(FIOObjectId id, FIOChannel channel, uint Progressivo)
        {
            this.id = id;
            this.channel = channel;
            this.Progressivo = Progressivo;
        }
    }
    public class FioMnemonicObjectEqualityComparer : IEqualityComparer<FioMnemonicObject>
    {
        public bool Equals(FioMnemonicObject x, FioMnemonicObject y)
        {
            return (x.id == y.id && x.channel == y.channel);
        }

        public int GetHashCode(FioMnemonicObject obj)
        {
            int hCode = (int)obj.id ^ (int)obj.channel;
            return hCode.GetHashCode();
        }
    }

    /// <summary>
    /// Oggetto logico: quando tutte le sue caratteristice sono note (modulo e slave) è possibile risalire all'indirizzo fisico
    /// </summary>
    public class FioLogicalObject
    {
        //Estremi oggetto per determinare l'indirizzo
        public FIOModule Slave { get; set; }    //Forse sarebbe il caso di rinominare questa proprietà
        public uint Progressivo { get; set; }
        public FIODatabaseType Tipo { get; set; }
        public GrdfAdditionaObjectInfo grdfAdditionalInfo { get; set; }
        public UInt16 RegisterAddress { get; set; } //Non lo posso proteggere perché a volte viene rimodificato per accedere ai registri seguenti
        //Numero registri impegnati
        public UInt16 Length { get; protected set; }
        //Estremi comando di validazione per le scritture
        public FIOValidationCommand ValidationCommand { get; protected set; }

        public FioLogicalObject(FioLogicalObject src)
            : this(src.Slave, src.Progressivo, src.Tipo, src.RegisterAddress, src.Length, src.ValidationCommand, null) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, 1, null, null) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, GrdfAdditionaObjectInfo grdfInfo)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, 1, null, grdfInfo) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, UInt16 nRegisters)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, nRegisters, null, null) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, UInt16 nRegisters, FIOValidationCommand ValidationCommand)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, nRegisters, ValidationCommand, null) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, UInt16 nRegisters, GrdfAdditionaObjectInfo grdfInfo)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, nRegisters, null, grdfInfo) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, FIOValidationCommand ValidationCommand)
            : this(Modulo, Progressivo, Tipo, RegisterAddress, 1, ValidationCommand, null) { }

        public FioLogicalObject(FIOModule Modulo, uint Progressivo, FIODatabaseType Tipo, UInt16 RegisterAddress, UInt16 nRegisters, FIOValidationCommand ValidationCommand, GrdfAdditionaObjectInfo grdfInfo)
        {
            this.Slave = Modulo;
            this.Progressivo = Progressivo;
            this.Tipo = Tipo;
            this.RegisterAddress = RegisterAddress;
            this.Length = nRegisters;
            this.ValidationCommand = ValidationCommand;
            this.grdfAdditionalInfo = grdfInfo;
        }

        public override string ToString()
        {
            return string.Format("{0}:{1}° of {2}:{3}", Slave, Progressivo, Tipo, RegisterAddress);
        }

        public UInt32 EncodeDeviceInfo()
        {
            UInt32 Result;
            Result = (UInt32)Slave;
            Result = Result << 4 | Progressivo;
            Result = Result << 8 | (UInt16)Tipo;
            Result = Result << 16 | RegisterAddress;
            return Result;
        }
        public static FioLogicalObject DecodeDeviceInfo(UInt32 info)
        {
            FIOModule Module;
            FIODatabaseType DbType;
            uint Progressivo;
            UInt16 Address;
            Address = (UInt16)info;
            DbType = (FIODatabaseType)((info >> 16) & 0xFF);
            Progressivo = ((info >> 24) & 0x0F);
            Module = (FIOModule)(info >> 28);
            return new FioLogicalObject(Module, Progressivo, DbType, Address);
        }
    }

    public class GrdfAdditionaObjectInfo
    {
        public string LocalChangeParameterCode = string.Empty;
        public string RemoteChangeParameterCode = string.Empty;
        public string SMSChangeParameterCode = string.Empty;
        public GrdfMappingType mappingType;

        public GrdfAdditionaObjectInfo(GrdfMappingType mappingType, string localParCode, string remoteParCode, string smsParCode)
        {
            this.mappingType = mappingType;
            LocalChangeParameterCode = localParCode;
            RemoteChangeParameterCode = remoteParCode;
            SMSChangeParameterCode = smsParCode;
        }

        public GrdfAdditionaObjectInfo(GrdfMappingType mappingType, string localParCode, string remoteParCode) :
            this(mappingType, localParCode, remoteParCode, string.Empty)
        { }

        public GrdfAdditionaObjectInfo(GrdfMappingType mappingType) :
            this(mappingType, string.Empty, string.Empty, string.Empty)
        { }
    }

    /// <summary>
    /// Informazioni di supporto per i comandi di validazione: estrae dall'enumerato FIOValidationCommand il registro in cui scrivere ed il valore da scrivere (modulo e tipo sono gli stessi del Oggetto cui il ValidationCommand è associato)
    /// </summary>
    public class FIOValidationCommand
    {
        public FIOValidationCommand(UInt16 Register, UInt16 Value)
        {
            this.Register = Register;
            this.Value = Value;
        }
        public UInt16 Register { get; protected set; }
        public UInt16 Value { get; protected set; }
    }


    //Parametri per il logs (vd pag 14 del manuale ECU)
    public static class FioLogParameters
    {
        public struct VartabElement
        {
            public FIOECUvartabType tSourceType;
            public OutType otGrandezza;
            public ushort usRegistersSize
            {
                get
                {
                    switch (tSourceType)
                    {
                        case FIOECUvartabType.varTab_UINT:
                            return 1;
                        case FIOECUvartabType.varTab_ULONG:
                        case FIOECUvartabType.varTab_FLOAT:
                            return 2;
                        case FIOECUvartabType.varTab_NONE:
                        default:
                            return 0;
                    }
                }
            }
            public byte Channel;
        }
        public enum FIOECUvartabType
        {
            varTab_NONE,
            varTab_UINT,
            varTab_ULONG,
            varTab_FLOAT
        }
        /// <summary>
        /// Questi valori sono impostati in modo da essere corretti per il periodo di campionamento usato.
        /// Il protocollo FIO-ECU prevede alcuni parametri di cui è possibile effettuare il log. Il periodo di LOG è libero.
        /// Dal momento che noi usiamo OutType differenti in caso di periodi di campionamento differenti mi trovo nell'impossibilità di replicare la
        /// grandissima gamma di possibilità offerte dal protocollo.
        /// Per semplicità, fisso un unico OutType di default, qualora il periodo di campionamento fosse giornaliero, orario o quartorario l'ultimo
        /// suffisso dopo il carattere '_' verrà modificicato in "g", "h", o "15"
        /// </summary>
        public static readonly VartabElement[] vartabTemplateFIO1 = new VartabElement[] {
            new VartabElement { tSourceType = FIOECUvartabType.varTab_NONE, otGrandezza = OutType.None },              //0
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.P_15},               //1
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.Pu_15},              //2
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.Apertura_15},        //3
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Tot_Vb_g},           //4
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Tot_Vm_g},           //5
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Vb_g},               //6
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Vm_g},               //7
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.StatoDispositivo},   //8
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm_15},             //9
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qbc},               //10 ??
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb_15},             //11
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Vm_g},              //12
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve_g}               //13 ?? Tot_Vme_g
        };
        //public static readonly VartabElement[] vartabTemplateFIO2 = new VartabElement[] {
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_NONE, otGrandezza = OutType.None},                      //0
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Pu_h, Channel = 1 },       //1
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Pu_h, Channel = 2 },       //2
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.P_h },                     //3
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.T_h },                     //4
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm_g, Channel = 1 },   //5
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb_g, Channel = 1 },   //6
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme_g, Channel = 1 },  //7
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm_g, Channel = 2 },   //8
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb_g, Channel = 2 },   //9
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme_g, Channel = 2 },  //10
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm_g, Channel = 0 },   //11
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb_g, Channel = 0 },   //12
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme_g, Channel = 0 },  //13
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm_15 , Channel = 1 },     //14
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm_15 , Channel = 2 },     //15
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm_15 , Channel = 0 },     //16
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb_15 , Channel = 1 },     //17
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb_15 , Channel = 2 },     //18
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb_15 , Channel = 0 },     //19
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm_g, Channel = 1 },       //20
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm_g, Channel = 2 },       //21
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm_g, Channel = 0 },       //22
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb_g, Channel = 1 },       //23
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb_g, Channel = 2 },       //24
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb_g, Channel = 0 },       //25
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve_g, Channel = 1 },       //26
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve_g, Channel = 2 },       //27
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve_g, Channel = 0 },       //28
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qbc_max_h, Channel = 1 },  //29  Speed non MAX!!!
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qbc_max_h, Channel = 2 },  //30  Speed non MAX!!!
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Diagnostica },             //31
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.P_h },                     //32  P tank !!!
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Apertura_h, Channel = 1 }, //30
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Apertura_h, Channel = 2 }, //31
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.P_h },                     //32  Pressione ambiente
        //    new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.T_h },                     //33  Temperature ambiente
        //};
        public static readonly VartabElement[] vartabTemplateFIO2 = new VartabElement[] {
            new VartabElement { tSourceType = FIOECUvartabType.varTab_NONE, otGrandezza = OutType.None},          //0
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Pu },          //1
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Pu2 },         //2
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.P },           //3
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.T },           //4
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm1 },     //5
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb1 },     //6
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme1 },    //7
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm2 },     //8
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb2 },     //9
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme2 },    //10
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm },      //11
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb },      //12
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vme },     //13
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm1 },         //14
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm2 },         //15
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm },          //16
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb1 },         //17
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb2 },         //18
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb },          //19
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm1 },         //20
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm2 },         //21
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vm },          //22
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb1 },         //23
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb2 },         //24
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Vb },          //25
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve1 },         //26
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve2 },         //27
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve },          //28
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.GasSpeed1 },   //29
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.GasSpeed2 },   //30
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Diagnostica }, //31
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Ptank },       //32
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Apertura, },   //30
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Apertura2 },   //31
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Penv },        //32  Pressione ambiente
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Tenv },        //33  Temperature ambiente
        };
        public static readonly VartabElement[] vartabTemplateEXPLORER = new VartabElement[] {
            new VartabElement { tSourceType = FIOECUvartabType.varTab_NONE, otGrandezza = OutType.None },              //0
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.P_15},               //1
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.Pu_15},              //2
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.T_15},               //3
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Tot_Vb_g},           //4
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Tot_Vm_g},           //5
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Vb_g},               //6
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza= OutType.Vm_g},               //7
            new VartabElement { tSourceType = FIOECUvartabType.varTab_UINT, otGrandezza = OutType.StatoDispositivo},   //8
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qm_15},             //9
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qbc},               //10 ??
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Qb_15},             //11 
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Vm_g},              //12
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Ve_g}               //13 ?? Tot_Vme_g
        };
        public static readonly VartabElement[] vartabTemplate_MINIDL = new VartabElement[] {
            new VartabElement { tSourceType = FIOECUvartabType.varTab_NONE, otGrandezza = OutType.None },                //0
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Pu },                 //1
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.P },                  //2
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vm },             //3
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.Tot_Vb },             //4
            new VartabElement { tSourceType = FIOECUvartabType.varTab_FLOAT, otGrandezza = OutType.Tot_Vme },            //5
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.TimeOverMaxP },       //6
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.TimeUnderMinP },      //7
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.TimeOverMaxPu },      //8
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.TimeUnderMinPu },     //9
            new VartabElement { tSourceType = FIOECUvartabType.varTab_ULONG, otGrandezza = OutType.StatoDispositivo }    //10 ??
        };
    }

    //La seguente classe è utile per tenere traccia della richiesta effettuata perchè, al contrario del CTR, le risposte ricevute non
    //contengono alcuna informazione riguardo al registro (oggetto) interessato
    //Quando è usata in questo modo in Report si troverà la RISPOSTA al comando inviato
    //Un ulteriore utilizzo è per realizzare una collezione di comandi da inviare con i relativi parametri.
    //Quando è usata in questo modo in Report si troveranno i valori ancora da spedire
    //
    //TODO: Simone - Sarebbe opportuno spstare questa definizione in una classe base delle strategie FIOrentini
    public class FioObjectReport : BaseCommandFromMDM
    {
        public FioMnemonicObject spObject;
        public byte[] Report { get; protected set; }
        public int Length { get { return Report.Length; } }
        public FioObjectReport(FioMnemonicObject specificObject, byte[] buffer)
        {
            this.spObject = specificObject;
            this.Report = buffer;
        }
    }


}
