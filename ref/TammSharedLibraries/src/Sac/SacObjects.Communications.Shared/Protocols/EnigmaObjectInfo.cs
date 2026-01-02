using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols
{
    public enum EnigmaStructID : byte
    {
        None = 0x00,
        DailyReport01 = 0x01,
        DailyReport02 = 0x02,
        DailyReport03 = 0x03,

        LogStatChannel1Summary = 0x07,      //NEXT Riassunto Log Statistico canale 1 
        LogStatChannel2Summary = 0x08,
        LogStatChannel3Summary = 0x09,
        LogStatChannel4Summary = 0x0A,
        LogStatChannel5Summary = 0x0B,
        LogStatChannel6Summary = 0x0C,
        LogStatChannel7Summary = 0x0D,
        LogStatChannel8Summary = 0x0F,
        LogStatChannel9Summary = 0x0F,
        LogStatChannel10Summary = 0x10,
        LogStatChannel11Summary = 0x11,
        LogStatChannel12Summary = 0x12,

        LogContChannel1Summary = 0x13,      //NEXT Riassunto Log Continuo canale 1 
        LogContChannel2Summary = 0x14,
        LogContChannel3Summary = 0x15,
        LogContChannel4Summary = 0x16,
        LogContChannel5Summary = 0x17,
        LogContChannel6Summary = 0x18,
        LogContChannel7Summary = 0x19,
        LogContChannel8Summary = 0x1A,
        LogContChannel9Summary = 0x1B,
        LogContChannel10Summary = 0x1C,
        LogContChannel11Summary = 0x1D,
        LogContChannel12Summary = 0x1E,

        //Azioni
        ActionChangeStatus = 0x21,
        ActionSincroClock = 0x23,
        ActionSendSyncro = 0x26,

        Anagraphic = 0x60,
        Diagnostic = 0x61,
        Status = 0x62,
        ConfigChannel1 = 0x63, //Configurazione del canale di lettura 1
        ConfigChannel2 = 0x64,
        ConfigChannel3 = 0x65,
        ConfigChannel4 = 0x66,
        ConfigChannel5 = 0x67,
        ConfigChannel6 = 0x68,
        ConfigChannel7 = 0x69,
        ConfigChannel8 = 0x6A,
        ConfigChannel9 = 0x6B,
        ConfigChannel10 = 0x6C,
        ConfigChannel11 = 0x6D,
        ConfigChannel12 = 0x6E,

        ConfigDigitalInputs = 0x73,
        ConfigDigitalOutputs = 0x74,
        ConfigGPRS = 0x75,
        ConfigTelNumDataSms = 0x76,      //Numeri di telefono DATI e SMS
        ConfigModemStart = 0x77,         //Configurazione del modem e strategie di accensione
        MissionsLogEStatGroup1 = 0x78,   //Impostazioni missioni log esteso statistico (canali 1,2,3,4)
        MissionsLogEStatGroup2 = 0x79,   //Impostazioni missioni log esteso statistico (canali 5,6,7,8)
        MissionsLogEStatGroup3 = 0x7A,   //Impostazioni missioni log esteso statistico (canali 9,10,11,12)
        MissionsLogEContGroup1 = 0x7B,   //Impostazioni missioni log esteso continuo (canali 1,2,3,4)
        MissionsLogEContGroup2 = 0x7C,   //Impostazioni missioni log esteso continuo (canali 5,6,7,8)
        MissionsLogEContGroup3 = 0x7D,   //Impostazioni missioni log esteso continuo (canali 9,10,11,12)
        MissionOFF = 0x7E,               //Impostazioni missione di OFF (NEXT ONLY)
        ConfigDailyLog = 0x7F,
        TimeZone = 0x80,
        CurrentExtendedLogsIndexes = 0x81,   //Indici correnti dei log estesi
        ReadingsChannel1 = 0x82,   //Dettaglio letture del canale 1
        ReadingsChannel2 = 0x83,
        ReadingsChannel3 = 0x84,
        ReadingsChannel4 = 0x85,
        ReadingsChannel5 = 0x86,
        ReadingsChannel6 = 0x87,
        ReadingsChannel7 = 0x88,
        ReadingsChannel8 = 0x89,
        ReadingsChannel9 = 0x8A,
        ReadingsChannel10 = 0x8B,
        ReadingsChannel11 = 0x8C,
        ReadingsChannel12 = 0x8D,
        ConfigReadingChannels = 0x8E,    //Configurazione dei canali di lettura (struttura unica)
        ConfigSD = 0x8F,                 //Configurazione scheda SD
        SyncroStruct = 0x90,
        SupportDatesStruct = 0x91,       //Struttura Date di supporto
        ConfigMission = 0x92,            //Impostazioni missione log unica
        PowerSupply = 0x93,              //Impostazioni scheda DAT3024 (alimentatore) (NEXT ONLY)
        MissionOffParameters = 0x94,     //DK Impostazioni parametri missione OFF
        ConfigBLE = 0x95,                //DK Impostazioni configurazione modulo BLE
        PowerSupplyMode = 0x96,          //DK Impostazioni modo funzionamento e modo alimentazione
        PhisicalLogicalChannels = 0x96,  //DK Associazione canale logico con canale fisico

        FirmwareUploadStatus = 0xC0,
        FirmwareUploadStart = 0xC1,
        FirmwareUploadPage = 0xC2,
        FirmwareNewForceApplication = 0xC3,
        FirmwareUploadReset = 0xC4,
        FirmwareOldVersionRestore = 0xC5,


        ReadingsLogStatChannel1 = 0xD0,      //NEXT Lettura Log Statistico canale 1 
        ReadingsLogStatChannel2 = 0xD1,
        ReadingsLogStatChannel3 = 0xD2,
        ReadingsLogStatChannel4 = 0xD3,
        ReadingsLogStatChannel5 = 0xD4,
        ReadingsLogStatChannel6 = 0xD5,
        ReadingsLogStatChannel7 = 0xD6,
        ReadingsLogStatChannel8 = 0xD7,
        ReadingsLogStatChannel9 = 0xD8,
        ReadingsLogStatChannel10 = 0xD9,
        ReadingsLogStatChannel11 = 0xDA,
        ReadingsLogStatChannel12 = 0xDB,

        ReadingsLogContChannel1 = 0xDC,      //NEXT Lettura Log Continuo canale 1 
        ReadingsLogContChannel2 = 0xDD,
        ReadingsLogContChannel3 = 0xDE,
        ReadingsLogContChannel4 = 0xDF,
        ReadingsLogContChannel5 = 0xE0,
        ReadingsLogContChannel6 = 0xE1,
        ReadingsLogContChannel7 = 0xE2,
        ReadingsLogContChannel8 = 0xE3,
        ReadingsLogContChannel9 = 0xE4,
        ReadingsLogContChannel10 = 0xE5,
        ReadingsLogContChannel11 = 0xE6,
        ReadingsLogContChannel12 = 0xE7,

        ReadExtendedLogs = 0xE8,         // DK Lettura log (statistico/continuo/off esterno)

        DummyStruct = 0xF0,              //Struttura Dummy – CODICE DI SERVIZIO TODO DESCRIZIONE
        DailyReport = 0xF1,              //Struttura Daily Report ALL – CODICE DI SERVIZIO TODO DESCRIZIONE
        DailyReportEND = 0xF2,           //Struttura Daily Report END – CODICE DI SERVIZIO TODO DESCRIZIONE

        AlarmSMS = 0xF8                  //Struttura riservata per gli SMS di Allarme – CODICE DI SERVIZIO TODO DESCRIZIONE
                                         //Codici disponibili per strutture dati personalizzate  0x98 - 0xBF
    }

    public enum EnigmaObject
    {
        //0x23 Sincronizzazione Clock
        CorrectYear,
        CorrectMonth,
        CorrectDay,
        CorrectHour,
        CorrectMinute,
        CorrectSecond,

        //0x21 action di modifica dello stato del device
        NewDeviceStatus,

        //0x26 action per invio cartolina
        SyncroReason,

        //0x60 anagrafica dispositivo
        DeviceFamily,
        FirmwareVersion,
        Unused,
        SerialNumber,
        OFG,
        Pdr,
        Disco,
        Geo,
        CustomerCode,

        //0x61 Diagnostica
        CurrentStatus,
        CurrentDiag,
        DailyDiag,
        LastCID,
        LastSMSReason,
        BatteryPercentage,

        //0x62 stato dispositivo
        DateTime,              //La data e ora del dispositivo è da considerarsi sempre UTC per il drone, per il NEXt no.
        Shift,                // Solo NEXT
        LastEvent,             // Solo NEXT
        ReadingsStatus,
        MissionsStatus,        // Solo NEXT
        OFFStatus,             // Solo NEXT
        ModemStatus,
        DailyLogCurrentPage,   // Solo NEXT

        //0x63 - 0x6E configurazione canale
        ChannelConfiguration,
        ChannelAdcGain,
            
        //0x75 configurazione comunicazione GPRS
        PrimaryDestination,
        SecondaryDestination,
        APN,

        //0x76 configurazione numeri di telefono dati ed SMS
        PrimaryDataClientNumber,
        BackupDataClientNumber,
        SMSMainClientNumber,
        SMSPostcardsClientNumber,
        SMSAlarmsClientNumber,

        //0x77 Configurazione modem e strategie di accensione
        SimPhoneNumber,
        SimPin,
        TelephoneOperatorsRoamingCodes,
        BlockCodes,
        GsmNetworkCouplingStrategy,
        PowerOnStrategyAtEndOfMetrologicalDay,
        //WeeklyWindows,
        MonthlyStrategy,

        //0x78, 0x78, 0x7A 
        EStatLogEnabling,
        EStatLogActivationDateTime,
        EStatLogReActivationDateTime,
        EStatLogSamplingMinutes,
        EStatLogEndRegistrationDateTime,

        //0x7B, 0x7C, 0x7D 
        EContLogEnabling,
        EContLogActivationDateTime,
        EContLogNumberOfSamplesPerPage,
        EContLogActivationTime,
        EContLogSamplingSeconds,
        EContLogEndRegistrationDateTime,

        //0x80
        TimeZone,

        //0x91
        SupportDateTime1,
        SupportDateTime2,
        SupportDateTime3,
        SupportDateTime4,

        //0x94
        MissionOFFEnabling,
        MissionOFFActivationDateTime,
        MissionOFFEndDateTime,
        MissionOFFReadingDelay,
        MissionOFFSamplingTime,
        MissionOFFPeriod,
        MissionOFFNumberOfSamples,

        //0x95
        PasswordRequired,
        ProductionPassword,
        MaintenancePassword,
        UserPassword,

        //0x97
        ChanAssociatedToPhisical0,
        ChanAssociatedToPhisical1,
        ChanAssociatedToPhisical2,
        ChanAssociatedToPhisical3,

        //0xE08
        ExtendedLogsrequestMode,
        ExtendedLogschannel,
        ExtendedLogsstartDateTime,
        ExtendedLogsendDateTime,

        //0xF1
        DailyReportRequestMode,
        DailyReportStartTime,
        DailyReportEndTime,
    }

    //Note:
    //Strutture 0x82 - 0x8D: Per il momento non le implemento perchè non sono usate nel Drone Kompact
    //Struttura 0x8E: Per il momento non la implemento perchè è l'unione delle strutture 0x63- 0x6E
    //struttura 0x90: Per il momento non la implemento perchè la scrittura non serve e non ho chiaro come fare la lettura
    //Struttura 0x96: Per il momento non la implemento perchè non è usata nel Drone Kompact
    //Struttura 0x4A: Per il momento non la implemento (Calibrazione) 

    public enum EnigmaDataType
    {
        QualifiedByte,
        QualifiedUShort,
        QualifiedU24,
        QualifiedUInt,
        QualifiedULong,
        QualifiedString,
        QualifiedByteArray,
        QualifiedGeo,
        Byte,
        Uint,
        Ushort,
        String
    }

    public enum EnigmaFunction : byte
    {
        Polling = 0x30,
        Write = 0x31,
        Execute = 0x32,
        ReadDailyLog = 0x33,
        UploadFirmware = 0x50,
        Voluntary = 0x80,
    }

    [Flags]
    public enum MissionStatus : byte
    {
        Unused = 0x01,
        LogEnabled = 0x02,
        LogContPageReady = 0x04,
        LogContClosed = 0x08,
        LogContRunning = 0x10,
        LogStatPageReady = 0x20,
        LogStatClosed = 0x40,
        LogStatRunning = 0x80,
    }


    public class EnigmaObjectDescriptor
    {
        public EnigmaObject enigmaObject;
        public EnigmaStructID[] enigmaStructIds;
        public EnigmaDataType enigmaDataType;
        public ushort length;

        public EnigmaObjectDescriptor(EnigmaObject enigmaObject, EnigmaStructID enigmaStructId, EnigmaDataType enigmaDataType, ushort length)
        {
            this.enigmaObject = enigmaObject;
            this.enigmaStructIds = new EnigmaStructID[] { enigmaStructId };
            this.enigmaDataType = enigmaDataType;
            this.length = length;
        }

        public EnigmaObjectDescriptor(EnigmaObject enigmaObject, EnigmaStructID[] enigmaStructIds, EnigmaDataType enigmaDataType, ushort length)
        {
            this.enigmaObject = enigmaObject;
            this.enigmaStructIds = enigmaStructIds;
            this.enigmaDataType = enigmaDataType;
            this.length = length;
        }
    }

    public class EnigmaObjectChannelCouple
    {
        public EnigmaObject enigmaObject;
        public byte channel;

        public EnigmaObjectChannelCouple(EnigmaObject enigmaObj, byte channel)
        {
            this.enigmaObject = enigmaObj;
            this.channel = channel;
        }
    }

    public class EnigmaObjectChannelValueTriple
    {
        public EnigmaObjectChannelCouple objectChannelCouple;
        public object value;

        public EnigmaObjectChannelValueTriple(EnigmaObjectChannelCouple objectChannelCouple, object value)
        {
            this.objectChannelCouple = objectChannelCouple;
            this.value = value;
        }

        public EnigmaObjectChannelValueTriple(EnigmaObject enigmaObject, byte channel, object value)
        {
            this.objectChannelCouple = new EnigmaObjectChannelCouple(enigmaObject, channel);
            this.value = value;
        }
    }

    public static class EnigmaObjectInfo
    {
        static EnigmaObjectInfo()
        {
            buildDiz();
        }

        private static Dictionary<EnigmaObject, EnigmaObjectDescriptor> enigmaDiz;

        private static void buildDiz()
        {
            if (enigmaDiz == null)
            {
                enigmaDiz = new Dictionary<EnigmaObject, EnigmaObjectDescriptor>()
                {
                    //0x60 anagrafica dispositivo
                    { EnigmaObject.DeviceFamily, new EnigmaObjectDescriptor(EnigmaObject.DeviceFamily, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedString, 3) },
                    { EnigmaObject.FirmwareVersion, new EnigmaObjectDescriptor(EnigmaObject.FirmwareVersion, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedString, 6) },
                    //{ EnigmaObject.Unused, new EnigmaObjectDescriptor(EnigmaObject.Unused, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.SerialNumber, new EnigmaObjectDescriptor(EnigmaObject.SerialNumber, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedString, 8) },
                    { EnigmaObject.OFG, new EnigmaObjectDescriptor(EnigmaObject.OFG, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedByte, 1) },
                    { EnigmaObject.Pdr, new EnigmaObjectDescriptor(EnigmaObject.Pdr, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedString, 24) },
                    { EnigmaObject.Disco, new EnigmaObjectDescriptor(EnigmaObject.Disco, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedString, 24) },
                    { EnigmaObject.Geo, new EnigmaObjectDescriptor(EnigmaObject.Geo, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedGeo, 7) },
                    { EnigmaObject.CustomerCode, new EnigmaObjectDescriptor(EnigmaObject.CustomerCode, EnigmaStructID.Anagraphic, EnigmaDataType.QualifiedULong, 4) },

                    //0x61 diagnostica dispositivo
                    { EnigmaObject.CurrentStatus, new EnigmaObjectDescriptor(EnigmaObject.CurrentStatus, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedByte, 1) },
                    { EnigmaObject.CurrentDiag, new EnigmaObjectDescriptor(EnigmaObject.CurrentDiag, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedUShort, 2) },
                    { EnigmaObject.DailyDiag, new EnigmaObjectDescriptor(EnigmaObject.DailyDiag, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedUShort, 2) },
                    { EnigmaObject.LastCID, new EnigmaObjectDescriptor(EnigmaObject.LastCID, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedString, 8) },
                    { EnigmaObject.LastSMSReason, new EnigmaObjectDescriptor(EnigmaObject.LastSMSReason, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedByte, 1) },
                    { EnigmaObject.BatteryPercentage, new EnigmaObjectDescriptor(EnigmaObject.BatteryPercentage, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedByte, 1) },
                    //{ EnigmaObject.Unused, new EnigmaObjectDescriptor(EnigmaObject.Unused, EnigmaStructID.Diagnostic, EnigmaDataType.QualifiedByteArray, 4) }

                    //0x62 stato dispositivo
                    { EnigmaObject.DateTime, new EnigmaObjectDescriptor(EnigmaObject.DateTime, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.Shift, new EnigmaObjectDescriptor(EnigmaObject.Shift, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 2) },
                    { EnigmaObject.LastEvent, new EnigmaObjectDescriptor(EnigmaObject.LastEvent, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 2) },
                    { EnigmaObject.ReadingsStatus, new EnigmaObjectDescriptor(EnigmaObject.ReadingsStatus, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 24) },
                    { EnigmaObject.MissionsStatus, new EnigmaObjectDescriptor(EnigmaObject.MissionsStatus, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 12) },
                    { EnigmaObject.OFFStatus, new EnigmaObjectDescriptor(EnigmaObject.OFFStatus, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 1) },                  
                    { EnigmaObject.ModemStatus, new EnigmaObjectDescriptor(EnigmaObject.ModemStatus, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 11) },
                    { EnigmaObject.DailyLogCurrentPage, new EnigmaObjectDescriptor(EnigmaObject.DailyLogCurrentPage, EnigmaStructID.Status, EnigmaDataType.QualifiedByteArray, 2) },


                    //0x63 - 0x6E configurazione canale
                    { EnigmaObject.ChannelConfiguration, new EnigmaObjectDescriptor(EnigmaObject.ChannelConfiguration,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.ConfigChannel1, EnigmaStructID.ConfigChannel2, EnigmaStructID.ConfigChannel3,
                                         EnigmaStructID.ConfigChannel4, EnigmaStructID.ConfigChannel5, EnigmaStructID.ConfigChannel6, EnigmaStructID.ConfigChannel7,
                                         EnigmaStructID.ConfigChannel8, EnigmaStructID.ConfigChannel9, EnigmaStructID.ConfigChannel10, EnigmaStructID.ConfigChannel11,
                                         EnigmaStructID.ConfigChannel12 },
                         EnigmaDataType.QualifiedByteArray, 21) },
                    { EnigmaObject.ChannelAdcGain, new EnigmaObjectDescriptor(EnigmaObject.ChannelAdcGain,
                                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.ConfigChannel1, EnigmaStructID.ConfigChannel2, EnigmaStructID.ConfigChannel3,
                                         EnigmaStructID.ConfigChannel4, EnigmaStructID.ConfigChannel5, EnigmaStructID.ConfigChannel6, EnigmaStructID.ConfigChannel7,
                                         EnigmaStructID.ConfigChannel8, EnigmaStructID.ConfigChannel9, EnigmaStructID.ConfigChannel10, EnigmaStructID.ConfigChannel11,
                                         EnigmaStructID.ConfigChannel12 },
                        EnigmaDataType.QualifiedByte, 1) },

                    //0x75 comunicazione GPRS
                    { EnigmaObject.PrimaryDestination, new EnigmaObjectDescriptor(EnigmaObject.PrimaryDestination, EnigmaStructID.ConfigGPRS, EnigmaDataType.QualifiedByteArray, 7) },
                    { EnigmaObject.SecondaryDestination, new EnigmaObjectDescriptor(EnigmaObject.SecondaryDestination, EnigmaStructID.ConfigGPRS, EnigmaDataType.QualifiedByteArray, 7) },
                    { EnigmaObject.APN, new EnigmaObjectDescriptor(EnigmaObject.APN, EnigmaStructID.ConfigGPRS, EnigmaDataType.QualifiedString, 59) },

                    //0x76 configurazione numeri di telefono dati ed SMS
                    { EnigmaObject.PrimaryDataClientNumber, new EnigmaObjectDescriptor(EnigmaObject.PrimaryDataClientNumber, EnigmaStructID.ConfigTelNumDataSms, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.BackupDataClientNumber, new EnigmaObjectDescriptor(EnigmaObject.BackupDataClientNumber, EnigmaStructID.ConfigTelNumDataSms, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.SMSMainClientNumber, new EnigmaObjectDescriptor(EnigmaObject.SMSMainClientNumber, EnigmaStructID.ConfigTelNumDataSms, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.SMSPostcardsClientNumber, new EnigmaObjectDescriptor(EnigmaObject.SMSPostcardsClientNumber, EnigmaStructID.ConfigTelNumDataSms, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.SMSAlarmsClientNumber, new EnigmaObjectDescriptor(EnigmaObject.SMSAlarmsClientNumber, EnigmaStructID.ConfigTelNumDataSms, EnigmaDataType.QualifiedByteArray, 14) },
        
                    //0x77 Configurazione modem e strategie di accensione
                    { EnigmaObject.SimPhoneNumber, new EnigmaObjectDescriptor(EnigmaObject.SimPhoneNumber, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 14) },
                    { EnigmaObject.SimPin, new EnigmaObjectDescriptor(EnigmaObject.SimPin, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 4) },
                    { EnigmaObject.TelephoneOperatorsRoamingCodes, new EnigmaObjectDescriptor(EnigmaObject.TelephoneOperatorsRoamingCodes, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 20) },
                    { EnigmaObject.BlockCodes, new EnigmaObjectDescriptor(EnigmaObject.BlockCodes, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 4) },
                    { EnigmaObject.GsmNetworkCouplingStrategy, new EnigmaObjectDescriptor(EnigmaObject.GsmNetworkCouplingStrategy, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByte, 1) },
                    { EnigmaObject.PowerOnStrategyAtEndOfMetrologicalDay, new EnigmaObjectDescriptor(EnigmaObject.PowerOnStrategyAtEndOfMetrologicalDay, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 12) },
                    //{ EnigmaObject.WeeklyWindows, new EnigmaObjectDescriptor(EnigmaObject.WeeklyWindows, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 12) },
                    { EnigmaObject.MonthlyStrategy, new EnigmaObjectDescriptor(EnigmaObject.MonthlyStrategy, EnigmaStructID.ConfigModemStart, EnigmaDataType.QualifiedByteArray, 4) },

                    //0x78, 0x78, 0x7A Impostazione missioni log esteso statistico
                     { EnigmaObject.EStatLogEnabling, new EnigmaObjectDescriptor(EnigmaObject.EStatLogEnabling,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3},
                         EnigmaDataType.Byte, 1) },
                    { EnigmaObject.EStatLogActivationDateTime, new EnigmaObjectDescriptor(EnigmaObject.EStatLogActivationDateTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3},
                         EnigmaDataType.Uint, 4) },//La lunghezza è in bytes
                    { EnigmaObject.EStatLogReActivationDateTime, new EnigmaObjectDescriptor(EnigmaObject.EStatLogReActivationDateTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3},
                         EnigmaDataType.Uint, 4) },
                    { EnigmaObject.EStatLogSamplingMinutes, new EnigmaObjectDescriptor(EnigmaObject.EStatLogSamplingMinutes,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3},
                         EnigmaDataType.Ushort, 2) },
                    { EnigmaObject.EStatLogEndRegistrationDateTime, new EnigmaObjectDescriptor(EnigmaObject.EStatLogEndRegistrationDateTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEStatGroup1, EnigmaStructID.MissionsLogEStatGroup2, EnigmaStructID.MissionsLogEStatGroup3},
                         EnigmaDataType.Uint, 4) },

                    //0x7B, 0x7C, 0x7D Impostazioni missioni log esteso continuo
                    { EnigmaObject.EContLogEnabling, new EnigmaObjectDescriptor(EnigmaObject.EContLogEnabling,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Byte, 1) },
                    { EnigmaObject.EContLogActivationDateTime, new EnigmaObjectDescriptor(EnigmaObject.EContLogActivationDateTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Uint, 4) },
                    { EnigmaObject.EContLogNumberOfSamplesPerPage, new EnigmaObjectDescriptor(EnigmaObject.EContLogNumberOfSamplesPerPage,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Byte, 1) },
                    { EnigmaObject.EContLogActivationTime, new EnigmaObjectDescriptor(EnigmaObject.EContLogActivationTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Uint, 4) },
                    { EnigmaObject.EContLogSamplingSeconds, new EnigmaObjectDescriptor(EnigmaObject.EContLogSamplingSeconds,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Ushort, 2) },
                    { EnigmaObject.EContLogEndRegistrationDateTime, new EnigmaObjectDescriptor(EnigmaObject.EContLogEndRegistrationDateTime,
                        new EnigmaStructID[] { EnigmaStructID.None, EnigmaStructID.MissionsLogEContGroup1, EnigmaStructID.MissionsLogEContGroup2, EnigmaStructID.MissionsLogEContGroup2},
                         EnigmaDataType.Uint, 4) },

                    //0x80 Impostazioni fuso orario
                    { EnigmaObject.TimeZone, new EnigmaObjectDescriptor(EnigmaObject.TimeZone, EnigmaStructID.TimeZone, EnigmaDataType.QualifiedByte, 1) },

                    //0x91 Struttura date di supporto
                    { EnigmaObject.SupportDateTime1, new EnigmaObjectDescriptor(EnigmaObject.SupportDateTime1, EnigmaStructID.SupportDatesStruct, EnigmaDataType.Uint, 4) },
                    { EnigmaObject.SupportDateTime2, new EnigmaObjectDescriptor(EnigmaObject.SupportDateTime2, EnigmaStructID.SupportDatesStruct, EnigmaDataType.Uint, 4) },
                    { EnigmaObject.SupportDateTime3, new EnigmaObjectDescriptor(EnigmaObject.SupportDateTime3, EnigmaStructID.SupportDatesStruct, EnigmaDataType.Uint, 4) },
                    { EnigmaObject.SupportDateTime4, new EnigmaObjectDescriptor(EnigmaObject.SupportDateTime4, EnigmaStructID.SupportDatesStruct, EnigmaDataType.Uint, 4) },

                    //0x94 Impostazione parametri missione OFF
                    { EnigmaObject.MissionOFFEnabling, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFEnabling, EnigmaStructID.MissionOffParameters, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.MissionOFFActivationDateTime, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFActivationDateTime, EnigmaStructID.MissionOffParameters, EnigmaDataType.Uint, 4) },
                    { EnigmaObject.MissionOFFEndDateTime, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFEndDateTime, EnigmaStructID.MissionOffParameters, EnigmaDataType.Uint, 4) },
                    { EnigmaObject.MissionOFFReadingDelay, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFReadingDelay, EnigmaStructID.MissionOffParameters, EnigmaDataType.Ushort, 2) },
                    { EnigmaObject.MissionOFFSamplingTime, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFSamplingTime, EnigmaStructID.MissionOffParameters, EnigmaDataType.Ushort, 2) },
                    { EnigmaObject.MissionOFFPeriod, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFPeriod, EnigmaStructID.MissionOffParameters, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.MissionOFFNumberOfSamples, new EnigmaObjectDescriptor(EnigmaObject.MissionOFFNumberOfSamples, EnigmaStructID.MissionOffParameters, EnigmaDataType.Byte, 1) },

                    //0x95 Impostazione configurazione modulo BLE
                    { EnigmaObject.PasswordRequired, new EnigmaObjectDescriptor(EnigmaObject.PasswordRequired, EnigmaStructID.ConfigBLE, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.ProductionPassword, new EnigmaObjectDescriptor(EnigmaObject.ProductionPassword, EnigmaStructID.ConfigBLE, EnigmaDataType.String, 15) },
                    { EnigmaObject.MaintenancePassword, new EnigmaObjectDescriptor(EnigmaObject.MaintenancePassword, EnigmaStructID.ConfigBLE, EnigmaDataType.String, 15) },
                    { EnigmaObject.UserPassword, new EnigmaObjectDescriptor(EnigmaObject.UserPassword, EnigmaStructID.ConfigBLE, EnigmaDataType.String, 15) },

                    //0x97 Associazione canale logico con canale fisico
                    { EnigmaObject.ChanAssociatedToPhisical0, new EnigmaObjectDescriptor(EnigmaObject.ChanAssociatedToPhisical0, EnigmaStructID.PhisicalLogicalChannels, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.ChanAssociatedToPhisical1, new EnigmaObjectDescriptor(EnigmaObject.ChanAssociatedToPhisical1, EnigmaStructID.PhisicalLogicalChannels, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.ChanAssociatedToPhisical2, new EnigmaObjectDescriptor(EnigmaObject.ChanAssociatedToPhisical2, EnigmaStructID.PhisicalLogicalChannels, EnigmaDataType.Byte, 1) },
                    { EnigmaObject.ChanAssociatedToPhisical3, new EnigmaObjectDescriptor(EnigmaObject.ChanAssociatedToPhisical3, EnigmaStructID.PhisicalLogicalChannels, EnigmaDataType.Byte, 1) },
                };
            }
        }

        private static EnigmaStructID getEnigmaStruct(EnigmaObject enigmaObject, byte channel)
        {
            if(checkChannelPresence(enigmaObject, channel))
            {
                return enigmaDiz[enigmaObject].enigmaStructIds[channel];
            }
            return EnigmaStructID.None;
        }

        public static EnigmaStructID GetEnigmaStruct(EnigmaObjectChannelCouple objectChannelCouple)
        {
            return getEnigmaStruct(objectChannelCouple.enigmaObject, objectChannelCouple.channel);
        }

        private static bool checkChannelPresence(EnigmaObject enigmaObject, byte channel)
        {
            return (enigmaDiz[enigmaObject].enigmaStructIds.Length > channel);
        }


        public static EnigmaFunction GetFunctionForStruct(EnigmaStructID structId)
        {
            switch (structId)
            {
                case EnigmaStructID.ActionChangeStatus:
                case EnigmaStructID.ActionSincroClock:
                case EnigmaStructID.ActionSendSyncro:
                    return EnigmaFunction.Execute;

                case EnigmaStructID.FirmwareUploadStatus:
                case EnigmaStructID.FirmwareUploadStart:
                case EnigmaStructID.FirmwareUploadPage:
                case EnigmaStructID.FirmwareNewForceApplication:
                case EnigmaStructID.FirmwareUploadReset:
                case EnigmaStructID.FirmwareOldVersionRestore:
                    return EnigmaFunction.UploadFirmware;

                default:
                    return EnigmaFunction.Write;
            }
        }
    }

}
