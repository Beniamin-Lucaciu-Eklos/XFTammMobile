using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SharedDataStore;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using Microsoft.Win32;

namespace SACObjects.Communications.Protocols
{

    //********** Oggetti *****************
    //I vari oggetti sono enumerati in modo che il loro valore permetta di ricavare il loro indirizzo fisico.
    //Il valore degli oggetti è un uint (4 byte) che corrisponde al loro indirizzo logico.
    //La prima word contiene l'indirizzo logico MODBUS, la seconda word contiene l'indirizzo fisico (numero di registro) all'interno dello Slave
    //L'indirizzo logico MODBUS è composto da due byte:
    //  Il primo byte indica il modulo di apprtenenza: è un valore corrispondente al FIOECUModule
    //  Il secondo byte contiene il numero d'ordine dello slave ed il tipo di Slave (4 bit ciascuno):
    //    il numero d'ordine può essere 1..9,
    //    il tipo corrisponde a FIOECUSlaveType
    //Qualora l'indirizzo logico MODBUS sia completamente specificato (tutte le sue parti diverse da 0) è possibile risalire immediatamente all'indirizzo
    //fisico MODBUS (tramite la funzione di protocollo RealModbusAddress). Se invece almeno una parte dell'indirizzo logico MODBUS fosse indefinita (0),
    //occorre fornire tale informazione per potere determinare l'indirizzo fisico.
    //Questo modo di definire gli oggetti consente di identificare immediatamente gli offetti unici (ad esempio il ClockP&CD) e di avere flessibilità per gli oggetti
    //che si possono ripetere su più slaves (ad esempio EventSelector è presente su ogni modulo nello slave Event Database, quindi prima di usarlo occorrerà specificare
    //a quale modulo vogliamo fare riferimento)
    //
    //L'address logico è composto da MMNT: MModulo, Numero progressivo, Tipo di slave
    //public enum FIOECUObjectId  //AAAARRRR: AAAAddress logico, RRRRegistro fisico
    //{
    //    //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD 
    //    NumberOfSlaves        = 0x011100CC,
    //    SlaveTypePeCD         = 0x011100C8,
    //    ConnectionPassword    = 0x011100F4,
    //    SerialNumber          = 0x011100DC,
    //    ClockPeCD             = 0x01110104,
    //    CommandRegister       = 0x011100D0,
    //    VersioneFirmware      = 0x011100CB,
    //    VersioneProtocollo    = 0x011100D5,
    //    AutonomiaBatterie     = 0x011100D1,
    //    IndirizziECU          = 0x011100E0,
    //    CampoGSM              = 0x011100DB,
    //    StatusPeCD            = 0x011100CD,
    //    SmsAlarms             = 0x01110208,
    //    //Oggetti sul 1° Slave di tipo 1 (MasterTable) su più moduli (ECU1, ECU2)
    //    ClockECU              = 0x001100D3,
    //    LogStartTimeStamp     = 0x001100DB,
    //    EndOfConventionalDay  = 0x001100E1,
    //    StatusECU             = 0x001100E5,
    //    //Oggetti sul 1° Slave di tipo 2 (aquisition) su più moduli (ECU1, ECU2)
    //    RtMacroBlock2         = 0x001200D0,
    //    Rec_Analog_In         = 0x001200D1,
    //    DigIActiveLevel       = 0x00120112,
    //    DigICurrentValue      = 0x00120113,
    //    //Oggetti su più Slave di tipo 3 (log) su più moduli (ECU1, ECU2)
    //    LogRecord             = 0x00030000,
    //    SampleTime            = 0x000300D6,
    //    MaxRecords            = 0x000300D9,
    //    LogParameters         = 0x000300DA,
    //    LogSelector           = 0x000300CB,
    //    StoredRecords         = 0x000300CC,
    //    //Oggetti sul 1° Slave di tipo 4 (allarmi) su più moduli (ECU1, ECU2)
    //    AlarmRecord           = 0x00140001,
    //    StartAlarmReading     = 0x001400CC,
    //    AlarmSelector         = 0x001400CD,
    //    LoggedAlarmsCnt       = 0x001400CE,
    //    AlarmDelete           = 0x001400CF,
    //    Rec_All_Ai            = 0x001400FD,
    //    //Oggetti sul 1° Slave di tipo 5 (eventi) su più moduli (P&CD, ECU1, ECU2)
    //    EventRecord           = 0x00150001,
    //    StartEventReading     = 0x001500CC,
    //    EventSelector         = 0x001500CD,
    //    LoggedEventsCnt       = 0x001500CE,
    //    EventDelete           = 0x001500CF,
    //    //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
    //    //FIO_mode              = 0x001700CA,
    //    RtMacroBlock7         = 0x001700C9,
    //    ParRemoteShtdwn       = 0x001700CA, //Corrisponde a FIO_mode
    //    DiagECU               = 0x001700CB,
    //    MOD_status            = 0x001700CC, //0x001700EA oppure 0x001700CC ??
    //    P_SetPoint            = 0x001700D1,
    //    Qb                    = 0x001700D7,
    //    LIM_status            = 0x001700D9,
    //    QLim                  = 0x00170155,
    //    Counters              = 0x001701B8,
    //    CounterUP             = 0x001701B9, //<---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
    //    CounterCOM            = 0x001701BA, //<---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
    //    //Oggetti per la lettura dei parametri di funzionamento
    //    //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD
    //    ParSacAddress         = 0x011101B2,
    //    ParPatrols            = 0x01110259,
    //    //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
    //    ParFlowMeasure2       = 0x001700E5,
    //    ParRemote             = 0x001700E8,
    //    ParCommons            = 0x001700EB,
    //    ModSetCmd             = 0x001700FC,
    //    PasSetCmd             = 0x00170103,
    //    ParFlowMeasure1       = 0x00170142,
    //    ParFlowMeasureID      = 0x0017014F,
    //    ParLimitation         = 0x00170154,
    //    EUMSet                = 0x00170168,
    //    EUMReset              = 0x00170169,
    //    EUM_CMD               = 0x0017017C,
    //    ParProfileDay1        = 0x001703E8,
    //    ParProfileDay2        = 0x00170430,
    //    ParProfileDay3        = 0x00170478,
    //    ParProfileDay4        = 0x001704C0,
    //    ParProfileDay5        = 0x00170508,
    //    ParProfileDay6        = 0x00170550,
    //    ParProfileDay7        = 0x00170598,
    //    ParCompensation       = 0x00170BB8,

    //    //Fine comunicazione
    //    END_DATA_COMMUNICATION = 0x01110000
    //}


    public enum LoginResult : int
    {
        LoginOk = 0,
        ProtocolError = -1,  //Dovuto ad errori di protocollo
        LoginError = -2,     //GRDF Dovuto a credenziali invalide
    }

    //Aggiornato alla mappa versione 26I
    public enum GrdfCommandsTABValues : ushort
    {
        LastCommandexecuted = 0,
        LastCommandunknown = 1,
        LastCommandNotAcknowledge = 2,
        WriteDateTimeWithShift = 6,
        WriteDateTimeImmediate = 7,
        EndOfCommunication = 8,
        SmartlogSwitchOff = 9,
        SelectNetworkModeDual = 10,
        SelectNetworkMode2G = 11,
        SelectNetworkMode3G = 12,
        NetworkOperatorSearchStart = 13,
        TestCallToPrimaryCommunicationDriver = 14,
        TestCallToSecondaryCommunicationDriver = 15,
        ChangeBluetoothPin = 16,
        TestCallToPrimaryAlarmDriver = 17,
        TestCallToSecondaryAlarmDriver = 18,
        BatteryChangeEnd = 19,
        SilenceAlarm = 20,
        SmartlogReboot = 21,
        ChangeSIMPIN = 22,
        RestoreDefault = 23,
        FirmwareUpdateRemoteCommand = 24,
    }


    //Composizione del dispositivo fisico: indirizzi modbus dei moduli e sequenza di slaves per ogni modulo
    public class FioPhisicalDevice
    {
        public FIODatabaseType[] PeCD_slave;
        public FIODatabaseType[] ECU1_slave;
        public FIODatabaseType[] ECU2_slave;
        //Indirizzi Modbus di default
        public byte MODBUSbaseAddress = 20;
        public byte MODBUSecu1Address = 0;
        public byte MODBUSecu2Address = 10;

        public byte GetModbusAddress(FioLogicalObject logicalObject)
        {
            if (logicalObject.Slave == FIOModule.UNKN)  //Gioco sporco!
                return (byte)logicalObject.Progressivo;

            uint uiProgressivo = logicalObject.Progressivo;

            //Questo test assegna l'indirizzo di default al 1° modulo Master del P&CD (21): indispensabile per procedere con l'identificazione del chiamante
            if (logicalObject.Slave == FIOModule.PeCD &&
                logicalObject.Tipo == FIODatabaseType.MasterTable &&
                logicalObject.Progressivo == 1)
                return (byte)(MODBUSbaseAddress + 1);
            //Questo test assegna l'indirizzo di default al 1° modulo Master del FIO2 (1): indispensabile per procedere con l'identificazione del chiamante
            if (logicalObject.Slave == FIOModule.FIO2 &&
                logicalObject.Tipo == FIODatabaseType.MasterTable &&
                logicalObject.Progressivo == 1)
                return (byte)(MODBUSecu1Address + 1);

            FIODatabaseType[] usRegistro;
            byte byModbusAddress;
            switch (logicalObject.Slave)
            {
                case FIOModule.PeCD:
                    byModbusAddress = MODBUSbaseAddress;      //Contenuto del registro 223 ma da tenere sempre al valore 20
                    usRegistro = PeCD_slave;
                    break;
                case FIOModule.ECU1:
                case FIOModule.FIO2:                       //Nel caso del FIO2 viene usato l'array dell'ECU1 forzando l'indirizzo a 0
                    byModbusAddress = MODBUSecu1Address;      //Contenuto del registro 224
                    usRegistro = ECU1_slave;
                    break;
                case FIOModule.ECU2:
                    byModbusAddress = MODBUSecu2Address;      //Contenuto del registro 225
                    usRegistro = ECU2_slave;
                    break;
                default:
                    throw new Exception(string.Format("Modulo {0} del FIO_ECU non definito", logicalObject.Slave));
            }
            if (usRegistro == null)
                //throw new Exception(string.Format("Modulo {0} non definito", logicalObject.Slave));
                //Non usare l'eccezione perchè il valore ritornato viene usato nei test di presenza dei moduli ECU
                return 0;       //Modulo non disponibile
            byModbusAddress++;  //Incremento perchè all'indirizzo base non c'è nessuno slave, si parte da 1

            //Scorro l'elenco dei tipi fino a trovare l'ennesimo Slave del Tipo desiderato
            for (int i = 0; i < usRegistro.Length; ++i)
            {
                if (usRegistro[i] == logicalObject.Tipo)
                {
                    if (uiProgressivo == 1)
                        return (byte)(byModbusAddress + i);
                    else
                        uiProgressivo--;
                }
            }
            //throw new Exception(string.Format("Slave {0} di tipo {1} non disponoibile nel modulo {2} indicato", logicalObject.Progressivo, logicalObject.Tipo, logicalObject.Slave));
            return 0;
        }
    }

    #region Interpreti

    public abstract class FioInterpreter
    {
        public abstract FioLogicalObject Logical(FioMnemonicObject spObj);
    }

    public class Fio1_Interpreter : FioInterpreter
    {
        public override FioLogicalObject Logical(FioMnemonicObject spObj)
        {
            FioLogicalObject baseObject;
            if (spObj.id == FIOObjectId.RAW)
            {
                return FioLogicalObject.DecodeDeviceInfo(spObj.Progressivo);
            }
            if (!Diz.TryGetValue(spObj.id, out baseObject))
                return null;
            FioLogicalObject logicalObject = new FioLogicalObject(baseObject);
            if (spObj.Progressivo != 0)
                logicalObject.Progressivo = spObj.Progressivo;
            if (spObj.channel == FIOChannel.Default)
                return logicalObject;
            if (logicalObject.Slave == FIOModule.UNKN)
            {
                switch (spObj.channel)
                {
                    case FIOChannel.Common:
                        logicalObject.Slave = FIOModule.PeCD;
                        break;
                    case FIOChannel.Line1:
                        logicalObject.Slave = FIOModule.ECU1;
                        break;
                    case FIOChannel.Line2:
                        logicalObject.Slave = FIOModule.ECU2;
                        break;
                    default:
                        return null;
                }
                return logicalObject;
            }
            if (spObj.channel == FIOChannel.Common)
                return (logicalObject.Slave == FIOModule.PeCD) ? logicalObject : null;
            if (spObj.channel == FIOChannel.Line1)
                return (logicalObject.Slave == FIOModule.ECU1) ? logicalObject : null;
            if (spObj.channel == FIOChannel.Line2)
            {
                if (logicalObject.Slave != FIOModule.ECU1)
                    return null;
                logicalObject.Slave = FIOModule.ECU2;
                return logicalObject;
            }
            return null;
        }

        protected static FIOValidationCommand FIO1_LOGIN = new FIOValidationCommand(0xD0, 0x201);
        protected static FIOValidationCommand FIO1_IDENTIFICATION = new FIOValidationCommand(0xD0, 0x05);
        protected static FIOValidationCommand FIO1_SETCLOCK_PeCD = new FIOValidationCommand(0xD0, 0x06);
        protected static FIOValidationCommand FIO1_SMS_ALLARMI = new FIOValidationCommand(0xD0, 0x0D);
        protected static FIOValidationCommand FIO1_SETCLOCK_ECU = new FIOValidationCommand(0xCF, 0x07);
        protected static FIOValidationCommand FIO1_MODULATION_SET = new FIOValidationCommand(0xFC, 0x01);
        protected static FIOValidationCommand FIO1_PERIODICHE = new FIOValidationCommand(0xD0, 0x0E);
        protected static FIOValidationCommand FIO1_DATI_ALLARMI = new FIOValidationCommand(0xD0, 0x0C);
        protected static FIOValidationCommand FIO1_COMP_SET = new FIOValidationCommand(0x103, 0x03);
        protected static FIOValidationCommand FIO1_END_DATA_COMM = new FIOValidationCommand(0xD0, 0xFFFF);
        protected static FIOValidationCommand FIO1_DELETE_EVENTS = new FIOValidationCommand(0xCC, 0x0001);

        protected static Dictionary<FIOObjectId, FioLogicalObject> Diz = new Dictionary<FIOObjectId, FioLogicalObject>()
        {
            //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD 
            { FIOObjectId.NumberOfSlaves, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xCC ) },
            { FIOObjectId.SlaveTypePeCD, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xC8 )},
            { FIOObjectId.ConnectionPassword, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xF4, 4, FIO1_IDENTIFICATION ) },
            { FIOObjectId.Login, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xF4, 4, FIO1_LOGIN ) },
            { FIOObjectId.SerialNumber, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xDC, 3 , FIO1_IDENTIFICATION ) },
            { FIOObjectId.FIO1ClockPeCD, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0x104, 6,FIO1_SETCLOCK_PeCD ) },
            { FIOObjectId.CommandRegister, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xD0 ) },
            { FIOObjectId.VersioneFirmware, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.MasterTable, 0xCB ) },
            { FIOObjectId.VersioneProtocollo, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xD5 ) },
            { FIOObjectId.AutonomiaBatterie, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xD1, 2) },
            { FIOObjectId.IndirizziECU, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xE0, 2) },
            { FIOObjectId.CampoGSM, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xDB ) },
            { FIOObjectId.StatusPeCD, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0xCD, 2) },
            { FIOObjectId.SmsAlarms, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0x208, 29, FIO1_SMS_ALLARMI) },
            //Oggetti sul 1° Slave di tipo 1 (MasterTable) su più moduli (ECU1, ECU2)
            //{ FIOObjectId.FIO1ClockECU, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xD3, 6, FIO1_DATAORA_ECU ) },
            { FIOObjectId.ClockGet, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xD3, 6) },
            { FIOObjectId.ClockSet, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xD3, 6, FIO1_SETCLOCK_ECU) },

            { FIOObjectId.LogStartTimeStamp, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xDB, 6) },
            { FIOObjectId.EndOfConventionalDay, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xE1) },
            { FIOObjectId.StatusECU, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0xE5) },
            //Oggetti sul 1° Slave di tipo 2 (aquisition) su più moduli (ECU1, ECU2)
            { FIOObjectId.RtMacroBlock2, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Acquisition, 0xD0, 68) },
            { FIOObjectId.Rec_Analog_In, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Acquisition, 0xD1, 33) },
            { FIOObjectId.DigIActiveLevel, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Acquisition, 0x112) },
            { FIOObjectId.DigICurrentValue, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Acquisition, 0x113) },
            //Oggetti su più Slave di tipo 3 (log) su più moduli (ECU1, ECU2)
            { FIOObjectId.LogRecord, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0x00) },
            { FIOObjectId.SampleTime, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0xD6) },
            { FIOObjectId.MaxRecords, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0xD9) },
            { FIOObjectId.LogParameters, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0xDA) },
            { FIOObjectId.LogSelector, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0xCB) },
            { FIOObjectId.StoredRecords, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 0xCC) },
            //Oggetti sul 1° Slave di tipo 4 (allarmi) su più moduli (P&CD, ECU1, ECU2)
            { FIOObjectId.AlarmRecord, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Alarm, 0x01, 9) },
            { FIOObjectId.StartAlarmReading, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Alarm, 0xCC) },
            { FIOObjectId.AlarmSelector, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Alarm, 0xCD) },
            { FIOObjectId.LoggedAlarmsCnt, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Alarm, 0xCE) },
            { FIOObjectId.AlarmDelete, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Alarm, 0xCF, FIO1_DELETE_EVENTS) },
            //Oggetti sul 1° Slave di tipo 4 (allarmi) su più moduli (ECU1, ECU2)
            { FIOObjectId.Rec_All_Ai, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 253, 108) },  //§
            { FIOObjectId.Rec_All_Ai1, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 253, 18) },  //§
            { FIOObjectId.Rec_All_Ai2, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 271, 18) },  //§
            { FIOObjectId.Rec_All_Ai3, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 289, 18) },  //§
            { FIOObjectId.Rec_All_Ai4, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 307, 18) },  //§
            { FIOObjectId.Rec_All_Ai5, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 325, 18) },  //§
            { FIOObjectId.Rec_All_Ai6, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 343, 18) },  //§
            //Oggetti sul 1° Slave di tipo 5 (eventi) su più moduli (P&CD, ECU1, ECU2)
            { FIOObjectId.EventRecord, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Event, 0x01, 9) },
            { FIOObjectId.StartEventReading, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Event, 0xCC) },
            { FIOObjectId.EventSelector, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Event, 0xCD) },
            { FIOObjectId.LoggedEventsCnt, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Event, 0xCE) },
            { FIOObjectId.EventDelete, new FioLogicalObject(FIOModule.UNKN, 1, FIODatabaseType.Event, 0xCF, FIO1_DELETE_EVENTS) },
            //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
            //FIO_mode              = 0x001700CA,
            { FIOObjectId.RtMacroBlock7, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xC9, 17) },
            { FIOObjectId.ParRemoteShtdwn, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xCA) }, //Corrisponde a FIO_mode
            { FIOObjectId.Diagnostic, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xCB) }, //§
            { FIOObjectId.MOD_status, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 234, FIO1_MODULATION_SET) }, //0x001700EA oppure 0x001700CC ??
            { FIOObjectId.P_SetPoint, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xD1, 2) },
            { FIOObjectId.Qb, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xD7, 2) },
            { FIOObjectId.LIM_status, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xD9) },
            { FIOObjectId.QLim, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x155, 2) },
            { FIOObjectId.Counters, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x1B8, 4) }, //§
            { FIOObjectId.CounterUP, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 440) },   //§ <---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
            { FIOObjectId.CounterDOWN, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 441) },   //§ <---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
            { FIOObjectId.CounterCOM, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x1BA) },  //§ <---------- Usato solo in scrittura, per la lettura meglio usare Counters con lunghezza 8 byte
            //Oggetti per la lettura dei parametri di funzionamento
            //Oggetti sul 1° Slave di tipo 1 (MasterTable) del P&CD
            { FIOObjectId.ParSacAddress, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0x1B2, 8, FIO1_DATI_ALLARMI) },
            { FIOObjectId.ParPatrols, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0x259, 6, FIO1_PERIODICHE) },
            //Oggetti sul 1° Slave di tipo 7 (System) su più moduli (ECU1, ECU2)
            { FIOObjectId.ParFlowMeasure2, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xE5) },  //§
            { FIOObjectId.ParRemote, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xE8,2, FIO1_MODULATION_SET) }, //§
            { FIOObjectId.ParCommons, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xEB, 16, FIO1_MODULATION_SET) },  //§
            { FIOObjectId.ModSetCmd, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xFC) },
            { FIOObjectId.PasSetCmd, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x103) },   //§ Questo oggetto poteva figurare come comando di attivazione degli oggetti relativi?
            { FIOObjectId.ParFlowMeasure1, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x142, 14) }, //§
            { FIOObjectId.ParFlowMeasureID, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x14F) },    //§
            { FIOObjectId.ParLimitation, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x154, 14) },   //§
            //{ FIOObjectId.EUMSet, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x168) },
            //{ FIOObjectId.EUMReset, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x169) },
            //{ FIOObjectId.EUM_CMD, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x17C) },
            { FIOObjectId.ParProfileDay1Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x3E8, 72) },  //§
            { FIOObjectId.ParProfileDay2Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x430, 72) },
            { FIOObjectId.ParProfileDay3Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x478, 72) },
            { FIOObjectId.ParProfileDay4Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x4C0, 72) },
            { FIOObjectId.ParProfileDay5Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x508, 72) },
            { FIOObjectId.ParProfileDay6Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x550, 72) },
            { FIOObjectId.ParProfileDay7Get, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0x598, 72) },
            { FIOObjectId.ParProfileDay1Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2000, 72) },  //§
            { FIOObjectId.ParProfileDay2Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2072, 72) },
            { FIOObjectId.ParProfileDay3Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2144, 72) },
            { FIOObjectId.ParProfileDay4Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2216, 72) },
            { FIOObjectId.ParProfileDay5Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2288, 72) },
            { FIOObjectId.ParProfileDay6Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2360, 72) },
            { FIOObjectId.ParProfileDay7Set, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 2432, 72) },
            { FIOObjectId.ParCompensation, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xBB8, 22) }, //§
            { FIOObjectId.ParCompensationSet, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.FioSystem, 0xFA0, 22) }, //§
            //EXPLORER DL
            { FIOObjectId.IdentificationCode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0xCD, 2) }, //Inserito come FIO2 perché in Identifiazione non è nota la configurazione (dov'è? ECU1???)
            { FIOObjectId.ParPatrolsExplorer, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 248) },
            //{ FIOObjectId.END_DATA_COMMUNICATION2, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0x00, EXPLORER_DL_END_DATA_COMM) }, Che ci fa qui? Spostato nell'interprete dell'Explorer DL

            //Fine comunicazione: oggetto dummy per contenere il COMANDO DI ATTIVAZIONE
            { FIOObjectId.END_DATA_COMMUNICATION, new FioLogicalObject(FIOModule.PeCD, 1, FIODatabaseType.MasterTable, 0x00, FIO1_END_DATA_COMM) },
        };
    }

    public class Fio2_Interpreter : FioInterpreter
    {
        public Fio2_Interpreter()
        {
            buildDiz();
        }

        public override FioLogicalObject Logical(FioMnemonicObject spObj)
        {
            if (spObj.id == FIOObjectId.RAW)
            {
                return FioLogicalObject.DecodeDeviceInfo(spObj.Progressivo);
            }

            FioLogicalObject oggettoLogico;
            if (spObj.channel == FIOChannel.Default ||
                spObj.channel == FIOChannel.Common ||
                spObj.channel == FIOChannel.Line1)
            {
                DizBase.TryGetValue(spObj.id, out oggettoLogico); //In caso di fallimento oggettoBase contiene il Default Value del FIO_LogicalObject: null
            }
            else
            {
                Diz2.TryGetValue(spObj.id, out oggettoLogico);
            }
            if (oggettoLogico != null && spObj.Progressivo != 0)
                oggettoLogico.Progressivo = spObj.Progressivo;
            return oggettoLogico;
        }

        private static FIOValidationCommand FIO2_LOGIN = new FIOValidationCommand(0x100, 0x0C);
        private static FIOValidationCommand FIO2_LOGIN_GDF = new FIOValidationCommand(0x100, 23);
        private static FIOValidationCommand FIO2_CHANGE_STID_GDF = new FIOValidationCommand(0x100, 0x18);
        private static FIOValidationCommand FIO2_CHANGE_PWD_GDF = new FIOValidationCommand(0x100, 0x15);
        private static FIOValidationCommand FIO2_SETCLOCK = new FIOValidationCommand(0x100, 0x07);
        private static FIOValidationCommand FIO2_END_DATA_COMM = new FIOValidationCommand(0x100, 0x08);
        private static FIOValidationCommand FIO2_CHANGE_SIM_PIN = new FIOValidationCommand(0x100, 0x16);
        private static FIOValidationCommand FIO2_MODULATION_SET = new FIOValidationCommand(270, 0x01);
        private static FIOValidationCommand FIO2_IPI_SET = new FIOValidationCommand(342, 0x01);

        private static Dictionary<FIOObjectId, FioLogicalObject> DizBase;

        private void buildDiz()
        {
            DizBase = new Dictionary<FIOObjectId, FioLogicalObject>()
            {
                { FIOObjectId.SerialNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0xD5, 6) },
                { FIOObjectId.Login, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x118, 4, FIO2_LOGIN ) },
                { FIOObjectId.ConnectionPassword, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x118, 4, FIO2_LOGIN ) },
                { FIOObjectId.ClockGet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 219, 6) },
                { FIOObjectId.ClockSet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 250,6, FIO2_SETCLOCK) },

                { FIOObjectId.VersioneFirmware, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 203, 2) },
                { FIOObjectId.AutonomiaBatterie, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 240 ) },
                { FIOObjectId.CampoGSM, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 228 ) },
                { FIOObjectId.Diagnostic, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 226, 2 ) },
                { FIOObjectId.MaintenanceStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 244, 1 ) },

                { FIOObjectId.DayLightSaving, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 263, 1 ) },

                { FIOObjectId.NumberLine, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 292, 1 ) },
                // raggrupparli leggere tutta la table ? 
                { FIOObjectId.PdFS, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 204, 2 )},
                { FIOObjectId.PuFS, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 211, 2 )},
                { FIOObjectId.Pu2SensorType, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 217, 1)},
                { FIOObjectId.Pu2FS, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 218, 2 )},               
                { FIOObjectId.PtankSensortype, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 224, 1 )},
                { FIOObjectId.PtankFS, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 225, 2 )},
                

                { FIOObjectId.LoggedEventsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 0xCE) },
                { FIOObjectId.EventSelector, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 0xCD) },
                { FIOObjectId.StartEventReading, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 0xCC) },
                { FIOObjectId.EventRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 1000, 10) },       //2
                { FIOObjectId.EventDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 0xCF) },

                { FIOObjectId.LoggedAlarmsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 0xCE) },
                { FIOObjectId.AlarmSelector, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 0xCD) },
                { FIOObjectId.StartAlarmReading, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 0xCC) },
                { FIOObjectId.AlarmRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 0x01, 10) },
                { FIOObjectId.AlarmDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 0xCF) },

                { FIOObjectId.StoredRecords, new FioLogicalObject(FIOModule.FIO2, 0, FIODatabaseType.Logger, 202) }, //0xCC) }, Modificato per leggere lo stato del logger

                { FIOObjectId.LogRecord, new FioLogicalObject(FIOModule.FIO2, 0, FIODatabaseType.Logger, 1000) },
            
                { FIOObjectId.SampleTime, new FioLogicalObject(FIOModule.FIO2, 0, FIODatabaseType.Logger, 214) },

                //{ FIOObjectId.LogParameters, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 218, 41) },

                { FIOObjectId.FIO_mode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 202, 2) },
                { FIOObjectId.LIM_status, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 216) },
                { FIOObjectId.FIO2OPCmode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 252, 2, FIO2_MODULATION_SET) },   //Comandi

                { FIOObjectId.LogStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 228 ) },
                //{ FIOObjectId.FIO2LogCommand, new FioLogicalObject(FIOModule.FIO2, 0, FIODatabaseType.Logger, 205) },

                { FIOObjectId.AutoConnect, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 232, 8) },                           // Richiesta calling window.

                { FIOObjectId.ParSacAddress, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 241, 11) },                         //Comandi // errato ? 
                { FIOObjectId.CallCentroInfo1 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 241, 11) },                         //Comandi -- sono i riferimenti a GPRS GSM 
                { FIOObjectId.CallCentroInfo2 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 252, 11) },                         //Comandi -- Per le nuove versioni è UDP packet dest 1
                { FIOObjectId.CallCentroInfo3 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 263, 11) },                         //Comandi
                { FIOObjectId.CallCentroInfo4 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 274, 11) },                         //Comandi
                // riferimenti agli sms 
                { FIOObjectId.CallStrategyInfo1 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 335, 22) },                         //Comandi 
                { FIOObjectId.CallStrategyInfo2 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 356, 22) },                         //Comandi
                { FIOObjectId.CallStrategyInfo3 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 377, 12) },                         //Comandi
                { FIOObjectId.CallStrategyInfo4 , new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 398, 12) },                         //Comandi
                { FIOObjectId.SMSActive, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 329, 1) },                         //attivazione invio sms = 0:Off-1:sequential2:send to all 
                

                { FIOObjectId.MOD_status, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 204) },
                //{ FIOObjectId.MOD_SetCmd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 270) },                          //Comandi
                { FIOObjectId.ParLimitation, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 310, 14) },                     //Comandi Attenzion tipi cambiati e nuovo registro (rimosso in versione successiva)
                { FIOObjectId.ParRemote, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 250, 2, FIO2_MODULATION_SET) },     //Comandi
                { FIOObjectId.ParCommons, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 254, 17, FIO2_MODULATION_SET) },   //Comandi
                { FIOObjectId.ParCompensation, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 3000, 22) },
                { FIOObjectId.ParCompensationSet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 4000, 22) }, //§
                { FIOObjectId.InputCounterType, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 250) },                    //Comandi
                { FIOObjectId.PulseTypeSelector1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 253, 2) },               //Comandi
                { FIOObjectId.PulseTypeSelector2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 259, 2) },               //Comandi

                { FIOObjectId.FlowMeasureBlock1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 673, 10) },                 //Comandi
                { FIOObjectId.FlowMeasureBlock2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 873, 10) },                 //Comandi
                { FIOObjectId.AirRelativeDensity, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 294, 2) },                 //Comandi
                { FIOObjectId.IndirectFloConstantsLine1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 667, 4) },          //Comandi
                { FIOObjectId.IndirectFloConstantsLine2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 867, 4) },          //Comandi
                { FIOObjectId.ParRemoteShtdwn, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 330, 13, FIO2_IPI_SET) },
                { FIOObjectId.ParFlowMeasure1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 667, 16) },
                { FIOObjectId.ParFlowMeasure2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 867, 16) },

                //{ FIOObjectId.IndirectPSelect1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 674) },                      //Comandi
                //{ FIOObjectId.IndirectPSelect2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 874) },                      //Comandi
                //{ FIOObjectId.CMD_TAB, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 256 ) }, Usato per alcuni test di debug

                { FIOObjectId.PasSetCmd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 286) },                         //SetProfile7x7
                { FIOObjectId.ParProfileDay1Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1000, 86) },
                { FIOObjectId.ParProfileDay2Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1086, 86) },
                { FIOObjectId.ParProfileDay3Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1172, 86) },
                { FIOObjectId.ParProfileDay4Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1258, 86) },
                { FIOObjectId.ParProfileDay5Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1344, 86) },
                { FIOObjectId.ParProfileDay6Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1430, 86) },
                { FIOObjectId.ParProfileDay7Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1516, 86) },
                { FIOObjectId.ParProfileDay1Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2000, 86) },
                { FIOObjectId.ParProfileDay2Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2086, 86) },
                { FIOObjectId.ParProfileDay3Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2172, 86) },
                { FIOObjectId.ParProfileDay4Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2258, 86) },
                { FIOObjectId.ParProfileDay5Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2344, 86) },
                { FIOObjectId.ParProfileDay6Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2430, 86) },
                { FIOObjectId.ParProfileDay7Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2516, 86) },

                //RT
                { FIOObjectId.RtMacroBlock2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 203, 60) },       //Fio2 OK
                { FIOObjectId.Rec_All_All, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 646, 152) },              //Supera i 256 byte!!!
                { FIOObjectId.Rec_All_Ai, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 646, 108) },               //Fio2 OK
                // spachetto per conf e comandi ? 
                { FIOObjectId.Rec_All_Ai1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 646, 18) },
                { FIOObjectId.Rec_All_Ai2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 664, 18) },
                { FIOObjectId.Rec_All_Ai3, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 682, 18) },
                { FIOObjectId.Rec_All_Ai4, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 700, 18) },
                { FIOObjectId.Rec_All_Ai5, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 718, 18) },
                { FIOObjectId.Rec_All_Ai6, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 736, 18) },
                

                //
                { FIOObjectId.RtMacroBlockStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 204, 13) },    //Fio2 OK
                { FIOObjectId.Qb1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 500, 2) },
                { FIOObjectId.Qb2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 700, 2) },
                { FIOObjectId.Rec_All_Dig, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 788, 10) },               //Fio2 OK
                { FIOObjectId.P_SetPoint, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 209, 2) },
                { FIOObjectId.Counters, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 240, 4) },
                { FIOObjectId.CounterUP, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 240) },
                { FIOObjectId.CounterDOWN, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 241) },
                { FIOObjectId.CounterUP2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 242) },
                { FIOObjectId.CounterDOWN2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 243) },

                //{ FIOObjectId.Qb, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 230, 2) },

                //Fine comunicazione Oggetto dummy per contenere il COMANDO DI ATTIVAZIONE
                { FIOObjectId.END_DATA_COMMUNICATION, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x00, FIO2_END_DATA_COMM) },
            };
        }
        private static Dictionary<FIOObjectId, FioLogicalObject> Diz2 = new Dictionary<FIOObjectId, FioLogicalObject>()
        {
        };
    }


    //Attenzione!! Ho provato a far derivare SmartlogInterpreter da Fio2Interpreter e mettere "protected" la variabile Fio2Interpreter.DizBase
    //Quando veniva chiamato il costruttore del SmartlogInterpreter veniva chiamato il metodo SmartlogInterpreter.buildDiz che costruiva il giusto dizionario.
    //Però ho fatto una prova: ho provato ad istanziare sia un Fio2Interpreter che un SmartlogInterpreter ed ho visto che il costruttore del SmartlogInterpreter
    //sovrascriveva il dizionario del Fio2Interpreter. Ho preferito quindi, a costo di un po' di duplicazione di codice nel metodo "Logical" di fare due classi
    //che derivino ambedue da FioInterpreter. Per adesso sembra funzionare. Cambierò se mi verrà in mente una soluzione più raffinata.
    public class Smartlog_Interpreter : FioInterpreter
    {
        private static FIOValidationCommand GDF_SETCLOCK = new FIOValidationCommand(666, 7);
        private static FIOValidationCommand GDF_END_DATA_COMM = new FIOValidationCommand(60, 8);

        private static Dictionary<FIOObjectId, FioLogicalObject> DizBase;

        public Smartlog_Interpreter()
        {
            buildDiz();
            FioInfo.GrdfEventJournal = new JournalEventsHelper(DizBase);
        }

        public override FioLogicalObject Logical(FioMnemonicObject spObj)
        {
            if (spObj.id == FIOObjectId.RAW)
            {
                return FioLogicalObject.DecodeDeviceInfo(spObj.Progressivo);
            }

            FioLogicalObject oggettoLogico;
            if (spObj.channel == FIOChannel.Default ||
                spObj.channel == FIOChannel.Common ||
                spObj.channel == FIOChannel.Line1)
            {
                DizBase.TryGetValue(spObj.id, out oggettoLogico); //In caso di fallimento oggettoBase contiene il Default Value del FIO_LogicalObject: null
            }
            else
            {
                Diz2.TryGetValue(spObj.id, out oggettoLogico);
            }
            if (oggettoLogico != null && spObj.Progressivo != 0)
                oggettoLogico.Progressivo = spObj.Progressivo;
            return oggettoLogico;
        }



        private void buildDiz()
        {
            buildDiz20I();
        }

        //Parametri attualmente non gestiti
        //parametersDictionary.Add(1, "LGNLOC"); // Login connexion locale ancienne et nouvelle valeur paramètre -- //Impossibile da parametrizzare. Al momento non c'è.
        //parametersDictionary.Add(516, "ACTCMP"); // Activation Comptage valeur -- //Si moodifica insieme alla label. Se segnalo questo non segnalo la label e viceversa 

        //INVECE GLI EVENTI DI INIBIZIONE SONO GESTITI!!!
        //parametersDictionary.Add(231, "INIDALM"); // Inhibition Défaut Alimentation valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.
        //parametersDictionary.Add(231, "INIDINT"); // Inhibition Défaut Interne valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.
        //parametersDictionary.Add(231, "INIDE1"); // Inhibition Défaut EANA1 valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.
        //parametersDictionary.Add(231, "INIDE2"); // Inhibition Défaut EANA2 valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.
        //parametersDictionary.Add(231, "INIDCD"); // Inhibition Défaut Com Driver valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.
        //parametersDictionary.Add(231, "INIDCA"); // Inhibition Défaut Com Alarme valeur -- //Tutte le inibizioni hanno lo stesso indirizzo.

        //parametersDictionary.Add(1, "DECCMP"); // NB décimales compteur ancienne et nouvelle valeur paramètre -- //Non esiste
        //parametersDictionary.Add(1, "TYPMOD"); // Type de modem ancienne et nouvelle valeur paramètre -- //Non esiste

        private void buildDiz20I()
        {
            DizBase = new Dictionary<FIOObjectId, FioLogicalObject>()
            {
                //Master Table
                { FIOObjectId.GdFHourlyMeasuredVolume, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUint)) },
                { FIOObjectId.GdFParameters1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0, 90) },
                { FIOObjectId.GdFParameters1And2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0, 244) },
                { FIOObjectId.GdFStationId, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 2, 8, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "IDPDR", string.Empty)) },
                { FIOObjectId.GdFStationName, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 10, 32, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "NOMPDR", string.Empty, "NPD")) }, //Deve essere gestito solo l'evento MLP
                { FIOObjectId.GdFLocalPassword, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 42, 8, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, string.Empty, "MDPERTU")) },  //Gestito solo evento MDP //Verificare se nell'evento la password è in chiaro              
                { FIOObjectId.SerialNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 50, 6) },
                { FIOObjectId.VersioneFirmware, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 56) },
                { FIOObjectId.AutonomiaBatterie, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 57, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "ENRREST", string.Empty )) },
                //{ FIOObjectId.GdFExternPowerSupplyState, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 58 ) },
                //{ FIOObjectId.GdFNewDataRecordNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 59 ) },
                { FIOObjectId.ClockGet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 60, 6) },
                { FIOObjectId.GdFPuAndPd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 67, 2) },
                { FIOObjectId.GdFPu, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 67, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                { FIOObjectId.GdFPd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 68, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                { FIOObjectId.GdFPressureFullRanges, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 69, 2) },
                { FIOObjectId.GdFPuFullRange, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 69, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                { FIOObjectId.GdFPdFullRange, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 70, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                { FIOObjectId.GdFActivationComptage, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 71, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "ACTCMP", string.Empty)) },
                { FIOObjectId.GdFTotalizer,        new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 72, 3, new GrdfAdditionaObjectInfo(GrdfMappingType.None,       "INDCMP", string.Empty)) },
                //{ FIOObjectId.GdFTotalizerDecimal, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 72,    new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "INDCMP", string.Empty)) },
                //{ FIOObjectId.GdFTotalizerInteger, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 73, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUint, "INDCMP", string.Empty)) },
                { FIOObjectId.DigICurrentValue, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 75) },
                { FIOObjectId.GdFAlarmStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 76 ) },
                { FIOObjectId.GdFFaultStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 77 ) },
                { FIOObjectId.GdFCallReason, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 78) },
                { FIOObjectId.GdFFwDownloadRunningFlag, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 79) },
                { FIOObjectId.GdFCallCurrentActionAndStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 80, 2) },
                { FIOObjectId.GdFCallCurrentAction, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 80) },
                { FIOObjectId.GdFCallCurrentStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 81) },
                { FIOObjectId.CampoGSM, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 83 ) },  //Attenzione!! non è più in DBM
                { FIOObjectId.GdFNumbOfIntPartDigits, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 86, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "INTCMP", string.Empty)) },
                { FIOObjectId.GdFPressureMeasuresHistoryDepth, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 87, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "QRYEHIM")) },
                { FIOObjectId.GdFMultiValuesHistoryDepth, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 88, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "QRYHEIS")) },
                { FIOObjectId.GdFJournalEventHistoryDepth, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 89, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "QRYHEIJ")) },


                //Parametri pubblici
                { FIOObjectId.GdFParameters2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 90, 154) },  //Parametri pubblici
                { FIOObjectId.GdFAlarmsEnable, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 90, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "R_ALMENAB", "R_ALMENAB")) },
                { FIOObjectId.GdFPuFaultThresholdLow, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 91, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VSBEPAM", "VSBEPAM")) },
                { FIOObjectId.GdFPuFaultThresholdHigh, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 92, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VSHEPAM", "VSHEPAM")) },
                { FIOObjectId.GdFPuFaultLowFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 93, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TSBEPAM", "TSBEPAM")) },
                { FIOObjectId.GdFPuFaultHighFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 94, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TSHEPAM", "TSHEPAM")) },
                { FIOObjectId.GdFPdFaultThresholdLow, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 95, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VSBEPAV", "VSBEPAV")) },
                { FIOObjectId.GdFPdFaultThresholdHigh, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 96, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VSHEPAV", "VSHEPAV")) },
                { FIOObjectId.GdFPdFaultLowFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 97, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TSBEPAV", "TSBEPAV")) },
                { FIOObjectId.GdFPdFaultHighFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 98, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TSHEPAV", "TSHEPAV")) },
                { FIOObjectId.GdFDIN1FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 99, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN1", "TACEIN1")) },
                { FIOObjectId.GdFDIN2FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 100, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN2", "TACEIN2")) },
                { FIOObjectId.GdFDIN3FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 101, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN3", "TACEIN3")) },
                { FIOObjectId.GdFDIN4FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 102, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN4", "TACEIN4")) },
                { FIOObjectId.GdFDIN5FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 103, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN5", "TACEIN5")) },
                { FIOObjectId.GdFDIN6FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 104, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN6", "TACEIN6")) },
                { FIOObjectId.GdFDIN7FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 105, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN7", "TACEIN7")) },
                { FIOObjectId.GdFDIN8FaultFilter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 106, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TACEIN8", "TACEIN8")) },
                { FIOObjectId.GdFPressureAcquisitionPeriod, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 107, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "PTAEMPE")) }, //Non modificabile da locale
                { FIOObjectId.GdFPressureRegistrationPeriod, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 108, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "PTEEMPE")) }, //Non modificabile da locale
                { FIOObjectId.GdFStatisticalPressureRegistrationPeriod, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 109, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "PTEESPE")) }, //Non modificabile da locale
                { FIOObjectId.GdFPressureDephtBeforeAlarm, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 110, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "PHIEMPA", "PHIEMPA")) },
                { FIOObjectId.GdFPressureDepthAfterAlarm, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 111, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "PHIEMPP", "PHIEMPP")) },
                { FIOObjectId.GdFDigitalAcquisitionPeriod, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 112, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, string.Empty, "PTAEINT")) }, //Non modificabile da locale
                { FIOObjectId.GdFNetworkMode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 113, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "MODERTU", "MODERTU", "M2G/M3G")) },//??

                //{ FIOObjectId.GdFDIN1AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 114, 2) },
                //{ FIOObjectId.GdFDIN2AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 116, 2) },
                //{ FIOObjectId.GdFDIN3AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 118, 2) },
                //{ FIOObjectId.GdFDIN4AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 120, 2) },
                //{ FIOObjectId.GdFDIN5AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 122, 2) },
                //{ FIOObjectId.GdFDIN6AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 124, 2) },
                //{ FIOObjectId.GdFDIN7AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 126, 2) },
                //{ FIOObjectId.GdFDIN8AlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 128, 2) },
                //{ FIOObjectId.GdFPuThresholdHighAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 130, 2) },
                //{ FIOObjectId.GdFPuThresholdLowAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 132, 2) },
                //{ FIOObjectId.GdFPdThresholdHighAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 134, 2) },
                //{ FIOObjectId.GdFPdThresholdLowAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 136, 2) },
                //{ FIOObjectId.GdFOperatorDelayTimeoutAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 138, 2) },
                //{ FIOObjectId.GdFOperatorPresenceAlarmLastChangeTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 140, 2) },

                { FIOObjectId.GdFAlarmPrimaryDestination, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 146, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "IPPEDAN", "IPPEDAN", "DAN")) },
                { FIOObjectId.GdFAlarmPrimaryPort, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 162, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "IPPEDAN", "IPPEDAN", "DAN")) },//??
                { FIOObjectId.GdFAlarmSecondaryDestination, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 163, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "IPPEDAS", "IPPEDAS", "DAS")) },
                { FIOObjectId.GdFAlarmSecondaryPort, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 179, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "IPPEDAS", "IPPEDAS", "DAS")) },//??
                { FIOObjectId.GdFCommunicationPrimaryDestination, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 180, 16,new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "IPPEDCN", "IPPEDCN", "DCN")) },
                { FIOObjectId.GdFCommunicationPrimaryPort, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 196,new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "IPPEDCN", "IPPEDCN", "DCN")) },//??
                { FIOObjectId.GdFCommunicationSecondaryDestination, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 197, 16,new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "IPPEDCS", "IPPEDCS", "DCS")) },
                { FIOObjectId.GdFCommunicationSecondaryPort, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 213, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "IPPEDCS", "IPPEDCS", "DCS")) },//??
                { FIOObjectId.GdFSMSAlarmsNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 214, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "NASETEL", "NASETEL")) },
                { FIOObjectId.GdFDinAlarmLevelMask, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 230, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TBCONTIN", string.Empty )) },
                { FIOObjectId.GdFFaultsEnable, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 231, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "L_FAULTS", "R_FAULTS")) },
                { FIOObjectId.GdFPuHysteresis, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 232, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VHYEPAM", "VHYEPAM")) },
                { FIOObjectId.GdFPdHysteresis, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 233, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "VHYEPAV", "VHYEPAV")) },
                { FIOObjectId.GdFPulseWeight, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 234,new GrdfAdditionaObjectInfo( GrdfMappingType.TypeUshort, "POIIMP", string.Empty)) },
                { FIOObjectId.GdFAlarmPrimaryMaxRetries, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 235, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "NBRDAN", string.Empty)) },
                { FIOObjectId.GdFAlarmPrimaryRetriesDelay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 236, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DDAN", string.Empty)) },
                { FIOObjectId.GdFAlarmSecondaryMaxRetries, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 237, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "NBRDAS", string.Empty )) },
                { FIOObjectId.GdFAlarmSecondaryRetriesDelay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 238, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DDAS", string.Empty)) },
                { FIOObjectId.GdFCommunicationPrimaryMaxRetries, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 239, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "NBRDCN", string.Empty )) },
                { FIOObjectId.GdFCommunicationPrimaryRetriesDelay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 240, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DDCN", string.Empty)) },
                { FIOObjectId.GdFCommunicationSecondaryMaxRetries, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 241, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "NBRDCS", string.Empty)) },
                { FIOObjectId.GdFCommunicationSecondaryRetriesDelay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 242, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DDCS", string.Empty)) },
                { FIOObjectId.GdFOperatorDelay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 243, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DPOPE", string.Empty)) },

                //Inizio della zona delle labels
                
                { FIOObjectId.GdFLabelsAndRemainingData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 244, 390) },
                { FIOObjectId.GdFLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 244, 352) },
                
                { FIOObjectId.GdFPLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 244, 32, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPuLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 244, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEENA1", "LIBEENA1")) },
                { FIOObjectId.GdFPdLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 260, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEENA2", "LIBEENA2")) },
                
                { FIOObjectId.GdFPAlarmHighLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 276, 32, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPuAlarmHighLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 276, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEHNA1", "LIBEHNA1")) },
                { FIOObjectId.GdFPdAlarmHighLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 292, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEHNA2", "LIBEHNA2")) },
                
                { FIOObjectId.GdFPAlarmLowLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 308, 32, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPuAlarmLowLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 308, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEBNA1", "LIBEBNA1")) },
                { FIOObjectId.GdFPdAlarmLowLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 324, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEBNA2", "LIBEBNA2")) },
                
                { FIOObjectId.GdFTORFaultStatusLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 340, 128, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFTOR1FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 340, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR1", "LIBEAOR1")) },
                { FIOObjectId.GdFTOR2FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 356, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR2", "LIBEAOR2")) },
                { FIOObjectId.GdFTOR3FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 372, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR3", "LIBEAOR3")) },
                { FIOObjectId.GdFTOR4FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 388, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR4", "LIBEAOR4")) },
                { FIOObjectId.GdFTOR5FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 404, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR5", "LIBEAOR5")) },
                { FIOObjectId.GdFTOR6FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 420, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR6", "LIBEAOR6")) },
                { FIOObjectId.GdFTOR7FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 436, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR7", "LIBEAOR7")) },
                { FIOObjectId.GdFTOR8FaultStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 452, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEAOR8", "LIBEAOR8")) },
                
                { FIOObjectId.GdFTORNormalStatusLabels, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 468, 128, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFTOR1NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 468, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR1", "LIBEEOR1")) },
                { FIOObjectId.GdFTOR2NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 484, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR2", "LIBEEOR2")) },
                { FIOObjectId.GdFTOR3NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 500, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR3", "LIBEEOR3")) },
                { FIOObjectId.GdFTOR4NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 516, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR4", "LIBEEOR4")) },
                { FIOObjectId.GdFTOR5NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 532, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR5", "LIBEEOR5")) },
                { FIOObjectId.GdFTOR6NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 548, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR6", "LIBEEOR6")) },
                { FIOObjectId.GdFTOR7NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 564, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR7", "LIBEEOR7")) },
                { FIOObjectId.GdFTOR8NormalStatusLabel, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 580, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LIBEEOR8", "LIBEEOR8")) },


                //Per questo parametro dobbiamo gestire in maniera diversa gli eventi di modifica da locale e da remoto. Per riconoscerlo metto una etichetta fittizia per la modifica di parametro da locale. 
                //Poi  quando processo l'evento devo scegliere se preocessare l'evento come evento MDP o MLP in base al tipo o anche alla etichetta. L'etichetta fittizia è comunque necessaria altrimenti l'evento
                //verrebbe scartato.
                //{ FIOObjectId.GdFFirmwareFtpServerData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 596, 32, new GrdfAdditionaObjectInfo(MappingType.TypeAsciiString, string.Empty, "FTPSADD", "FPN")) }, //indirizzo ip, login e password
                { FIOObjectId.GdFFirmwareFtpServerData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 596, 32, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "LFTPSADD", "FTPSADD", "FPN")) }, //indirizzo ip, login e password
                
                //{ FIOObjectId.GdFPuMeanCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 628) },
                //{ FIOObjectId.GdFPuMinCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 629) },
                //{ FIOObjectId.GdFPuMaxCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 630) },
                //{ FIOObjectId.GdFPdMeanCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 631) },
                //{ FIOObjectId.GdFPdMinCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 632) },
                //{ FIOObjectId.GdFPdMaxCurrent, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 633) },

                //Dati di apparato non chiesti nei tag OPC
                { FIOObjectId.GdFNumbOfDecPartDigits, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 647 , new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "DECCMP", string.Empty)) },
                { FIOObjectId.GdFPowerSupplyType, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 648 , new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "TYPALIM", string.Empty)) },
                { FIOObjectId.GdFModemRebootTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 652, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "RMOD", string.Empty )) },
                { FIOObjectId.ClockSet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 660 ,6, GDF_SETCLOCK) },
                { FIOObjectId.GdFCommandRegister, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 666) }, 
                { FIOObjectId.GdFNetworkSearchStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 671) }, // 0 off 1 running
                { FIOObjectId.GdFNetworkSearchPercentage, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 672) }, //percentuale ricerca operatori
               
                { FIOObjectId.GdFSIMICCID, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 804, 10) },
                { FIOObjectId.GdFSIMPin, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 814, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "CDEPIN", string.Empty)) },
                { FIOObjectId.GdFSignalAcquisitionInterval, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 828, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort, "AGSM", string.Empty )) },
                { FIOObjectId.GdFMaintData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 829, 44) },
                { FIOObjectId.GdFIMEI, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 829, 10, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFIMSI, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 839, 10, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPuSerialNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 849, 6, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPdSerialNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 855, 6, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPuPartNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 861, 6, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFPdPartNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 867, 6, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString)) },
                { FIOObjectId.GdFApnUserNameAndPwd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 873, 52) },
                { FIOObjectId.GdFApn, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 873, 20, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "APNLOC", string.Empty, "APN")) },
                { FIOObjectId.GdFApnUserName, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 893, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "APNUSR", string.Empty)) },
                { FIOObjectId.GdFApnPassword, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 909, 16, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeAsciiString, "APNPWD", string.Empty)) },

                { FIOObjectId.GdFPuCalibSensorId, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1011, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                { FIOObjectId.GdFPuCalibrationCommand, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1012, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeUshort)) },
                
                { FIOObjectId.GdFPuCalibrationData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1020, 6) },
                { FIOObjectId.GdFPuCurrentHighRes, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1020, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                { FIOObjectId.GdFPuMaxOffset, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1022, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                { FIOObjectId.GdFPuCurrentOffset, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1024, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                                
                { FIOObjectId.GdFPdCalibrationData, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1030, 6) },
                { FIOObjectId.GdFPdCurrentHighRes, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1030, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                { FIOObjectId.GdFPdMaxOffset, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1032, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                { FIOObjectId.GdFPdCurrentOffset, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 1034, 2, new GrdfAdditionaObjectInfo(GrdfMappingType.TypeFloat)) },
                                
                { FIOObjectId.GdFGsmNetworkList, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 2000, 144) },
                { FIOObjectId.GdFGsmNetworkRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 2000, 9) },

                //Archivio differenze
                { FIOObjectId.DifferenceRecordsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfDifferences, 2) },
                { FIOObjectId.DifferenceRecordsDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfDifferences, 3) },

                //Logger
                { FIOObjectId.GdFLogPressureRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 1000, 4) },
                { FIOObjectId.GdFLogVolumeRecord, new FioLogicalObject(FIOModule.FIO2, 2, FIODatabaseType.Logger, 1000, 5) },
                { FIOObjectId.GdFLogStatisticsRecord, new FioLogicalObject(FIOModule.FIO2, 3, FIODatabaseType.Logger, 1000, 12) },

                //Alarm/Event era Alarm                
                { FIOObjectId.LoggedAlarmsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 2) },
                { FIOObjectId.AlarmDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 3) },
                { FIOObjectId.AlarmRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 10000, 6) },
                //{ FIOObjectId.GdFAlarmRecordPrimary, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 10000, 6) },
                //{ FIOObjectId.LoggedEventsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 5) },
                //{ FIOObjectId.EventDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 6) },
                //{ FIOObjectId.EventRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 20000, 10) }, 
                ////{ FIOObjectId.GdFAlarmRecordSecondary, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfAlarmsEvents, 30000, 6) },

                //JournalEvent era Event    
                { FIOObjectId.GdFJournalEventCounter, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfJournalEvents, 1) },       
                { FIOObjectId.GdFJournalEventRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.GdfJournalEvents, 1000, 38) },       
            };
        }


        private static Dictionary<FIOObjectId, FioLogicalObject> Diz2 = new Dictionary<FIOObjectId, FioLogicalObject>()
        {
        };
    }


    public class ExplorerDL_Interpreter : Fio1_Interpreter
    {
        public override FioLogicalObject Logical(FioMnemonicObject spObj)
        {
            FioLogicalObject baseObject;
            if (spObj.id == FIOObjectId.RAW)
            {
                return FioLogicalObject.DecodeDeviceInfo(spObj.Progressivo);
            }
            if (!DizE.TryGetValue(spObj.id, out baseObject))
            {
                if (!Diz.TryGetValue(spObj.id, out baseObject))
                {
                    return null;
                }
            }
            FioLogicalObject logicalObject = new FioLogicalObject(baseObject);
            if (spObj.Progressivo != 0)
                logicalObject.Progressivo = spObj.Progressivo;
            if (spObj.channel == FIOChannel.Default)
                return logicalObject;
            if (logicalObject.Slave == FIOModule.UNKN)
            {
                switch (spObj.channel)
                {
                    case FIOChannel.Common:
                        logicalObject.Slave = FIOModule.PeCD;
                        break;
                    case FIOChannel.Line1:
                        logicalObject.Slave = FIOModule.ECU1;
                        break;
                    case FIOChannel.Line2:
                        logicalObject.Slave = FIOModule.ECU2;
                        break;
                    default:
                        return null;
                }
                return logicalObject;
            }
            if (spObj.channel == FIOChannel.Common)
                return (logicalObject.Slave == FIOModule.PeCD) ? logicalObject : null;
            if (spObj.channel == FIOChannel.Line1)
                return (logicalObject.Slave == FIOModule.ECU1) ? logicalObject : null;
            if (spObj.channel == FIOChannel.Line2)
            {
                if (logicalObject.Slave != FIOModule.ECU1)
                    return null;
                logicalObject.Slave = FIOModule.ECU2;
                return logicalObject;
            }
            return null;
        }

        protected static FIOValidationCommand EXPLORER_DL_END_DATA_COMM = new FIOValidationCommand(0xCF, 0x0008);

        protected static Dictionary<FIOObjectId, FioLogicalObject> DizE = new Dictionary<FIOObjectId, FioLogicalObject>()
        {
            { FIOObjectId.ParSacAddress, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.Alarm, 216) },
            { FIOObjectId.END_DATA_COMMUNICATION, new FioLogicalObject(FIOModule.ECU1, 1, FIODatabaseType.MasterTable, 0x00, EXPLORER_DL_END_DATA_COMM) },

        };
    }


    public class ExplorerMiniDL_Interpreter : FioInterpreter
    {
        public override FioLogicalObject Logical(FioMnemonicObject spObj)
        {
            if (spObj.id == FIOObjectId.RAW)
            {
                return FioLogicalObject.DecodeDeviceInfo(spObj.Progressivo);
            }

            FioLogicalObject oggettoLogico;
            if (spObj.channel == FIOChannel.Default ||
                spObj.channel == FIOChannel.Common ||
                spObj.channel == FIOChannel.Line1)
            {
                DizBase.TryGetValue(spObj.id, out oggettoLogico); //In caso di fallimento oggettoBase contiene il Default Value del FIO_LogicalObject: null
            }
            else
            {
                throw new FormatException("Wrong channel for Explorer Mini DL");
            }
            if (oggettoLogico != null && spObj.Progressivo != 0)
                oggettoLogico.Progressivo = spObj.Progressivo;
            return oggettoLogico;
        }

        private static FIOValidationCommand EXPLORER_MINIDL_SETTIME = new FIOValidationCommand(251, 0x07);                                                       //OK FUNZIONA!!! Comando conferma scrittura istantanea clock dispositivo
        private static FIOValidationCommand EXPLORER_MINIDL_END_DATA_COMM = new FIOValidationCommand(251, 0x08);
        //private static FIOValidationCommand FIO2_LOGIN = new FIOValidationCommand(0x100, 0x0C);
        //private static FIOValidationCommand MINIDL_STARTLOGGING = new FIOValidationCommand(205, 0x03);                                                //
        //private static FIOValidationCommand FIO2_CHANGE_SIM_PIN = new FIOValidationCommand(0x100, 0x16);
        //private static FIOValidationCommand FIO2_MODULATION_SET = new FIOValidationCommand(270, 0x01);
        //private static FIOValidationCommand FIO2_IPI_SET = new FIOValidationCommand(342, 0x01);

        private static Dictionary<FIOObjectId, FioLogicalObject> DizBase = new Dictionary<FIOObjectId, FioLogicalObject>()
        {
            //Master Table

            { FIOObjectId.SerialNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 213, 6) },                                 //OK FUNZIONA!!!
            { FIOObjectId.ClockGet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 219, 6) },                                 //OK FUNZIONA!!!
            { FIOObjectId.ClockSet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 245, 6, EXPLORER_MINIDL_SETTIME) },                 //OK FUNZIONA!!!
            { FIOObjectId.VersioneFirmware, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 260, 2) },                             //OK FUNZIONA!!! 
            { FIOObjectId.AutonomiaBatterie, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 239, 2 ) },                              //OK, REGISTER BATT1, ma ce ne sono 2
            { FIOObjectId.Diagnostic, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 226, 2 ) },                                  //OK SCARICA DATI SENSATI
            { FIOObjectId.MaintenanceStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 241, 1 ) },                           //STATUS MANUTENZIONE 0 NORMAL 1 MANUTENZIONE
            { FIOObjectId.LogStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable,  228 ) },                                     //
            { FIOObjectId.MOD_SetCmd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 243, 1) },                                   //Comando aggiuntivo per cambio display time



            //{ FIOObjectId.Login, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x118, 4, FIO2_LOGIN ) },                         //OK NON SERVE
            //{ FIOObjectId.ConnectionPassword, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x118, 4, FIO2_LOGIN ) },            //OK NON SERVE
            //{ FIOObjectId.FIO2LogCommand, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 251) },                                  //
            //{ FIOObjectId.CMD_TAB, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 256 ) }, Usato per alcuni test di debug
            //|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
            //Nuovi comandi aggiunti da MLC. Verificare l'effettiva necessità di tali comandi.
            //{ FIOObjectId.LoggerStartDate, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 229, 6) }, 
            //{ FIOObjectId.ActualWeekDay, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 225) }, 
            //|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
            { FIOObjectId.DayLightSaving, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 258, 1 ) },
            //Event Database **********************************************************************************************************************************

            { FIOObjectId.LoggedEventsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 206) },                                       //
            { FIOObjectId.EventSelector, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 205) },                                         //
            { FIOObjectId.StartEventReading, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 204) },                                     //
            { FIOObjectId.EventRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 1000, 13) },                                      //
            { FIOObjectId.EventDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 207) },                                           //
            //{ FIOObjectId.EventLoggingStrategy, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Event, 203,1) },                                //

            //Alarm Database **********************************************************************************************************************************

            //Allarmi da rivedere perchè non tornano i register!

            { FIOObjectId.LoggedAlarmsCnt, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 206) },                                       //
            { FIOObjectId.AlarmSelector, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 205) },                                         //
            { FIOObjectId.StartAlarmReading, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 204) },                                     //
            { FIOObjectId.AlarmRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 1000, 13) },                                      //
            { FIOObjectId.AlarmDelete, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 207) },                                           //

            { FIOObjectId.CampoGSM, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 228 ) },                                             //OK CORRETTA ANCHE PER MINI-DL

            { FIOObjectId.AutoConnect, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 232, 8) },                              //Comando aggiuntivo per rilettura delle finestre di communicazione

            { FIOObjectId.ParSacAddress, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 241, 11) },                                     //Comandi            
            { FIOObjectId.GSM_PhoneNumber, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 220, 8) },                                    //Comandi
            { FIOObjectId.CallStrategyInfo1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 241, 12) },                                 //Comandi
            { FIOObjectId.CallStrategyInfo2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 253, 12) },                                 //Comandi
            { FIOObjectId.CallStrategyInfo3, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 265, 12) },                                 //Comandi
            { FIOObjectId.CallStrategyInfo4, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 277, 12) },                                 //Comandi
            { FIOObjectId.SMSActive, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 512, 1) },                         //attivazione invio sms = 0:Off-1:sequential2:send to all 
            { FIOObjectId.Rec_All_Ai1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 350, 18) },
            { FIOObjectId.Rec_All_Ai2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 368, 18) },
            { FIOObjectId.Rec_All_Ai3, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 386, 18) },
            { FIOObjectId.Rec_All_Ai4, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 404, 18) },
            { FIOObjectId.Rec_All_Ai5, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 422, 18) },
            { FIOObjectId.Rec_All_Ai6, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 440, 18) },

            //{ FIOObjectId.CallStrategyInfo3, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 265, 12) },                                 //Comandi
            //{ FIOObjectId.CallStrategyInfo4, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 277, 12) },                                 //Comandi
            
            //Data Logger Database ****************************************************************************************************************************

            { FIOObjectId.StoredRecords, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 202) },                                        //
            { FIOObjectId.LogRecord, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 1000) },                                           //
            { FIOObjectId.SampleTime, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 214) },                                           //
            

            //{ FIOObjectId.LogParameters, new FioLogicalObject(FIOModule.ECU1, 0, FIODatabaseType.Logger, 218, 41) },
            
            //|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||
            //Nuovi comandi aggiunti da MLC. Verificare l'effettiva necessità di tali comandi.
            //{ FIOObjectId.SetCursorPosition, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 203) },                                    //
            //{ FIOObjectId.LogSampleInfo_SLAVE, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 214,3)},                                 //
            //{ FIOObjectId.LoggingType_SLAVE, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 215) },                                    //
            //{ FIOObjectId.LoggingStrategy_SLAVE, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 216) },                                //
            //{ FIOObjectId.MemoryDimension_SLAVE, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 217) },                                //
            //{ FIOObjectId.RecordSize, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 218) },                                           //
            //{ FIOObjectId.RecordStructure, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 219, 10) },                                    //così ne leggo solo 1... dovrei leggere dal 219 al 234. Li scanno sequenzialmente e quando trovo 0 mi fermo.
            //{ FIOObjectId.LogCommandSlave, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 205) },                                      //
            //{ FIOObjectId.LogStatus_SLAVE, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Logger, 202) },                                      //
            //|||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||||

            //{ FIOObjectId.FIO_mode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 202, 2) },                                       //
            //{ FIOObjectId.LIM_status, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 216) },                                        //
            //{ FIOObjectId.FIO2OPCmode, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 252, 2, FIO2_MODULATION_SET) },               //Comandi
            //{ FIOObjectId.MOD_status, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 204) },                                        //
            //{ FIOObjectId.ParLimitation, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 310, 14) },                                 //Comandi Attenzion tipi cambiati e nuovo registro (rimosso in versione successiva)
            //{ FIOObjectId.ParRemote, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 250, 2, FIO2_MODULATION_SET) },                 //Comandi
            //{ FIOObjectId.ParCommons, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 254, 17, FIO2_MODULATION_SET) },               //Comandi
            //{ FIOObjectId.ParCompensation, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 3000, 22) },                              //
            //{ FIOObjectId.ParCompensationSet, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 4000, 22) },                           //§
            //{ FIOObjectId.FlowMeasureBlock1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 673, 10) },                             //Comandi
            //{ FIOObjectId.FlowMeasureBlock2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 873, 10) },                             //Comandi
            //{ FIOObjectId.AirRelativeDensity, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 294, 2) },                             //Comandi
            //{ FIOObjectId.IndirectFloConstantsLine1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 667, 4) },                      //Comandi
            //{ FIOObjectId.IndirectFloConstantsLine2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 867, 4) },                      //Comandi
            //{ FIOObjectId.ParRemoteShtdwn, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 330, 13, FIO2_IPI_SET) },                 //
            //{ FIOObjectId.ParFlowMeasure1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 667, 16) },                               //
            //{ FIOObjectId.ParFlowMeasure2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 867, 16) },                               //
            //{ FIOObjectId.IndirectPSelect1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 674) },                                //Comandi
            //{ FIOObjectId.IndirectPSelect2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 874) },                                //Comandi
            //{ FIOObjectId.PasSetCmd, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 286) },                                         //SetProfile7x7
            //{ FIOObjectId.ParProfileDay1Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1000, 86) },                            //
            //{ FIOObjectId.ParProfileDay2Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1086, 86) },                            //
            //{ FIOObjectId.ParProfileDay3Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1172, 86) },                            //
            //{ FIOObjectId.ParProfileDay4Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1258, 86) },                            //
            //{ FIOObjectId.ParProfileDay5Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1344, 86) },                            //
            //{ FIOObjectId.ParProfileDay6Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1430, 86) },                            //
            //{ FIOObjectId.ParProfileDay7Get, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 1516, 86) },                            //
            //{ FIOObjectId.ParProfileDay1Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2000, 86) },                            //
            //{ FIOObjectId.ParProfileDay2Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2086, 86) },                            //
            //{ FIOObjectId.ParProfileDay3Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2172, 86) },                            //
            //{ FIOObjectId.ParProfileDay4Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2258, 86) },                            //
            //{ FIOObjectId.ParProfileDay5Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2344, 86) },                            //
            //{ FIOObjectId.ParProfileDay6Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2430, 86) },                            //
            //{ FIOObjectId.ParProfileDay7Set, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 2516, 86) },                            //

            //{ FIOObjectId.InputCounterType, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 250) },                                //Comandi
            //{ FIOObjectId.PulseTypeSelector1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 253, 2) },                           //Comandi
            //{ FIOObjectId.PulseTypeSelector2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 259, 2) },                           //Comandi

            //RT
            //{ FIOObjectId.RtMacroBlock2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Acquisition, 203, 60) },                               //Fio2 OK
            //{ FIOObjectId.Rec_All_All, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 646, 152) },                                      //Supera i 256 byte!!!
            //{ FIOObjectId.Rec_All_Ai, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 646, 108) },                                       //Fio2 OK
            //{ FIOObjectId.RtMacroBlockStatus, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 204, 13) },                            //Fio2 OK
            //{ FIOObjectId.Qb1, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 500, 2) },                                            //
            //{ FIOObjectId.Qb2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 700, 2) },                                            //
            //{ FIOObjectId.Rec_All_Dig, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.Alarm, 788, 10) },                                       //Fio2 OK
            //{ FIOObjectId.P_SetPoint, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 209, 2) },                                     //
            //{ FIOObjectId.Counters, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 240, 4) },                                       //
            //{ FIOObjectId.CounterUP, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 240) },                                         //
            //{ FIOObjectId.CounterDOWN, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 241) },                                       //
            //{ FIOObjectId.CounterUP2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 242) },                                        //
            //{ FIOObjectId.CounterDOWN2, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 243) },                                      //

            //{ FIOObjectId.Qb, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.FioSystem, 230, 2) },
            //Fine comunicazione Oggetto dummy per contenere il COMANDO DI ATTIVAZIONE
            { FIOObjectId.END_DATA_COMMUNICATION, new FioLogicalObject(FIOModule.FIO2, 1, FIODatabaseType.MasterTable, 0x00, EXPLORER_MINIDL_END_DATA_COMM) },
        };
    }



#endregion

}
