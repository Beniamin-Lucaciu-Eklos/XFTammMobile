using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.ModbusInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.DataManagers
{
    public class FastLoggerInfo
    {
        public enum FastDeviceType : byte
        {
            UNKNOWN = 0x00,
            GLOG = 0x06,
            EPLOG = 0x22,
        }

        public enum FastLoggerObjectID
        {
            Identification,
            Authentication,
            HistoricalFileOpen,
            HistoricalFileHeader,
            SetClock,
            GetClock,
            DeviceType,
            EventBuffer,
            EndOfSession,
            ConfigAreaOpen,
            ConfigCommit,
            HrCommConfigArea,
            HrCommRiftelTable,
            HrCommWakeUpWindows,
            HrCommApn,
            HrCommApnUserPwd,
            HrHistConfigArea,
            Unknown
        }

        public enum ModbusArea
        {
            HR,     //Holding registers
            IS,     //Input status
            CO,     //Coil
            IR,     //Input registers
        }

        public enum LogDataType
        {
            None,
            W,
            DW,
            F
        }

        public enum FastLoggerVariable
        {
            NONE,
            P,
            P_UP,
            P_UP_HH,
            P_UP_H,
            P_UP_L,
            P_UP_LL,
            P_DOWN,
            P_DOWN_HH,
            P_DOWN_H,
            P_DOWN_L,
            P_DOWN_LL,
            T,
            T_HH,
            T_H,
            T_L,
            T_LL,
            DI1,
            DI2,
            DI3,
            DI4,
            DI5,
            DI6,
            DI7,
            DI8,
            DI9,
            DI10,
        }

        public enum FastLoggerVarType
        {
            NONE,
            AI,
            DI,
            CNT,
            DO,
            AO,
            FV,
            LV,
            BV,
            ALM
        }


        public static class FastLoggerObjectInfo
        {
            private static Dictionary<FastLoggerObjectID, FastLoggerLogicalObject> loggerObjects;

            public static Dictionary<OutType, HistoricalFileParameters> epLog_900_HistoricalFiles;
            public static Dictionary<OutType, HistoricalFileParameters> epLog_300_HistoricalFiles;
            public static Dictionary<OutType, HistoricalFileParameters> gLogHistoricalFiles;
            public static Dictionary<OutType, HistoricalFileParameters> gLog_Q_HistoricalFiles;

            public static Dictionary<uint, FastLoggerVariable> epLogVariables;
            public static Dictionary<uint, FastLoggerVariable> gLogVariables;


            public static Tuple<ushort[], FastLoggerVarType>[] varTypeTable;

            //Attenzione!!! In realtà la lunghezza della configurazione potrebbe dipendere dal tipo di variabile.
            //Ho visto che per le variabili di tipo 1, 2, 3 e 254 sono presenti anche i campi
            // * HRHIST+8 DWORD: Periodo della misura (StoricoHF)
            // * HRHIST+10 DWORD: Indirizzo S.M con il valore corrente...
            public const ushort HRHIST_SINGLE_VAR_MIN_CONF_LEN = 7;
            public const ushort HRHIST_SINGLE_VAR_MAX_CONF_LEN = 11;

            #region costruzione dei dizionari statici

            static FastLoggerObjectInfo()
            {
                if (loggerObjects == null)
                    buildObjectsDictionary();

                if (epLog_900_HistoricalFiles == null)
                    buildEpLog_900_HistoryFilesDictionary();

                if (epLog_300_HistoricalFiles == null)
                    buildEpLog_300_HistoryFilesDictionary();

                if (gLogHistoricalFiles == null)
                    buildGLogHistoryFilesDictionary();

                if (gLog_Q_HistoricalFiles == null)
                    buildGLog_Q_HistoryFilesDictionary();

                if (epLogVariables == null)
                    BuildEpLogVariablesDictionary();

                if (gLogVariables == null)
                    BuildGLogVariablesDictionary();

                if (varTypeTable == null)
                    BuildVarTypeTable();
            }

            private static void buildObjectsDictionary()
            {
                loggerObjects = new Dictionary<FastLoggerObjectID, FastLoggerLogicalObject>()
                {
                    { FastLoggerObjectID.Identification, new FastLoggerLogicalObject(FastLoggerObjectID.Identification, 0xFDEF, 0x09, ModbusArea.HR) },
                    { FastLoggerObjectID.Authentication, new FastLoggerLogicalObject(FastLoggerObjectID.Authentication, 0xFDEF, 0x08, ModbusArea.HR) },
                    { FastLoggerObjectID.HistoricalFileOpen, new FastLoggerLogicalObject(FastLoggerObjectID.HistoricalFileOpen, 0xFF7D, 0x01, ModbusArea.HR) },
                    { FastLoggerObjectID.HistoricalFileHeader, new FastLoggerLogicalObject(FastLoggerObjectID.HistoricalFileHeader, 0x0000, 0x06, ModbusArea.HR) },
                    { FastLoggerObjectID.SetClock, new FastLoggerLogicalObject(FastLoggerObjectID.SetClock, 0xFDE9, 0x04, ModbusArea.HR) },
                    { FastLoggerObjectID.GetClock, new FastLoggerLogicalObject(FastLoggerObjectID.GetClock, 0xFDE9, 0x02, ModbusArea.IR) },
                    { FastLoggerObjectID.DeviceType, new FastLoggerLogicalObject(FastLoggerObjectID.DeviceType, 0xFDFC, 0x01, ModbusArea.IR) },
                    { FastLoggerObjectID.EventBuffer, new FastLoggerLogicalObject(FastLoggerObjectID.EventBuffer, 0xFA00, 0x200, ModbusArea.IR) },
                    { FastLoggerObjectID.EndOfSession, new FastLoggerLogicalObject(FastLoggerObjectID.EndOfSession, 0xF801, 0x01, ModbusArea.CO) },
                    { FastLoggerObjectID.ConfigAreaOpen, new FastLoggerLogicalObject(FastLoggerObjectID.ConfigAreaOpen, 0xFF7C, 0x01, ModbusArea.HR) },
                    { FastLoggerObjectID.ConfigCommit, new FastLoggerLogicalObject(FastLoggerObjectID.ConfigCommit, 0xE03F, 0x01, ModbusArea.CO) },
                    { FastLoggerObjectID.HrCommConfigArea, new FastLoggerLogicalObject(FastLoggerObjectID.HrCommConfigArea, 0x00, 0x200, ModbusArea.HR) },
                    { FastLoggerObjectID.HrCommRiftelTable, new FastLoggerLogicalObject(FastLoggerObjectID.HrCommRiftelTable, 0x07, 0xC8, ModbusArea.HR) },
                    { FastLoggerObjectID.HrCommWakeUpWindows, new FastLoggerLogicalObject(FastLoggerObjectID.HrCommWakeUpWindows, 0x00, 0x06, ModbusArea.HR) },
                    { FastLoggerObjectID.HrCommApn, new FastLoggerLogicalObject(FastLoggerObjectID.HrCommApn, 0xCF, 0x19, ModbusArea.HR) },
                    { FastLoggerObjectID.HrCommApnUserPwd, new FastLoggerLogicalObject(FastLoggerObjectID.HrCommApnUserPwd, 0xCF, 0x48, ModbusArea.HR) },
                    { FastLoggerObjectID.HrHistConfigArea, new FastLoggerLogicalObject(FastLoggerObjectID.HrHistConfigArea, 0x00, 0x17, ModbusArea.HR) },
                };
            }

            private static void buildEpLog_900_HistoryFilesDictionary()
            {
                epLog_900_HistoricalFiles = new Dictionary<OutType, HistoricalFileParameters>()
                {
                    //Numero di file,  capacità del file in campioni , intervallo di campionamento,  lunghezza del campione in registri
                    { OutType.P_15, new HistoricalFileParameters(OutType.P_15, 256, 1536, 15, 2, LogDataType.F) },
                    { OutType.T_15, new HistoricalFileParameters(OutType.T_15, 266, 1536, 15, 2, LogDataType.F) },
                };
            }

            private static void buildEpLog_300_HistoryFilesDictionary()
            {
                epLog_300_HistoricalFiles = new Dictionary<OutType, HistoricalFileParameters>()
                {
                    //Numero di file,  capacità del file in campioni , intervallo di campionamento,  lunghezza del campione in registri
                    { OutType.P, new HistoricalFileParameters(OutType.P, 256, 1536, 5, 2, LogDataType.F) },
                    { OutType.T, new HistoricalFileParameters(OutType.T, 266, 1536, 5, 2, LogDataType.F) },
                };
            }

            private static void buildGLogHistoryFilesDictionary()
            {
                gLogHistoricalFiles = new Dictionary<OutType, HistoricalFileParameters>()
                {
                    //Numero di file,  capacità del file in campioni , intervallo di campionamento,  lunghezza del campione in registri
                    //{ OutType.Pu_min, new HistoricalFileParameters(OutType.Pu_min, 256, 2052, 5, 2, LogDataType.F) },
                    { OutType.Pu_mean, new HistoricalFileParameters(OutType.Pu_mean, 257, 2052, 5, 2, LogDataType.F) },
                    //{ OutType.Pu_max, new HistoricalFileParameters(OutType.Pu_max, 258, 2052, 5, 2, LogDataType.F) },
                    //{ OutType.P_min, new HistoricalFileParameters(OutType.P_min, 261, 2052, 5, 2, LogDataType.F) },
                    { OutType.P_mean, new HistoricalFileParameters(OutType.P_mean, 262, 2052, 5, 2, LogDataType.F) },
                    //{ OutType.P_max, new HistoricalFileParameters(OutType.P_max, 263, 2052, 5, 2, LogDataType.F) },
                    //{ OutType.T_min, new HistoricalFileParameters(OutType.T_min, 271, 2052, 5, 2, LogDataType.F) },
                    { OutType.T_mean, new HistoricalFileParameters(OutType.T_mean, 272, 2052, 5, 2, LogDataType.F) },
                    //{ OutType.T_max, new HistoricalFileParameters(OutType.T_max, 273, 2052, 5, 2, LogDataType.F) },
                };
            }

            private static void buildGLog_Q_HistoryFilesDictionary()
            {
                gLog_Q_HistoricalFiles = new Dictionary<OutType, HistoricalFileParameters>()
                {
                    //Numero di file,  capacità del file in campioni , intervallo di campionamento,  lunghezza del campione in registri
                    //{ OutType.Pu_min, new HistoricalFileParameters(OutType.Pu_min, 256, 2016, 5, 2, LogDataType.F) },
                    { OutType.Pu_mean, new HistoricalFileParameters(OutType.Pu_mean, 257, 2016, 5, 2, LogDataType.F) },
                    //{ OutType.Pu_max, new HistoricalFileParameters(OutType.Pu_max, 258, 2016, 5, 2, LogDataType.F) },
                    //{ OutType.P_min, new HistoricalFileParameters(OutType.P_min, 261, 2016, 5, 2, LogDataType.F) },
                    { OutType.P_mean, new HistoricalFileParameters(OutType.P_mean, 262, 2016, 5, 2, LogDataType.F) },
                    //{ OutType.P_max, new HistoricalFileParameters(OutType.P_max, 263, 2016, 5, 2, LogDataType.F) },
                    //{ OutType.T_min, new HistoricalFileParameters(OutType.T_min, 271, 2016, 5, 2, LogDataType.F) },
                    { OutType.T_mean, new HistoricalFileParameters(OutType.T_mean, 272, 2016, 5, 2, LogDataType.F) },
                    //{ OutType.T_max, new HistoricalFileParameters(OutType.T_max, 273, 2016, 5, 2, LogDataType.F) },
                    { OutType.Qm, new HistoricalFileParameters(OutType.Qm, 850, 2016, 5, 2, LogDataType.F) },
                };
            }

            private static void BuildEpLogVariablesDictionary()
            {
                epLogVariables = new Dictionary<uint, FastLoggerVariable>()
                {
                    { 0x00000010, FastLoggerVariable.P },
                    { 0x00000100, FastLoggerVariable.T },
                    { 0x00640000, FastLoggerVariable.DI1 },
                    { 0x00640001, FastLoggerVariable.DI2 },
                };
            }

            private static void BuildGLogVariablesDictionary()
            {
                gLogVariables = new Dictionary<uint, FastLoggerVariable>()
                {
                    { 0x00000000, FastLoggerVariable.P_UP },
                    { 0x01F44E74, FastLoggerVariable.P_UP_HH },
                    { 0x01F44E76, FastLoggerVariable.P_UP_H },
                    { 0x01F44E78, FastLoggerVariable.P_UP_L },
                    { 0x01F44E7A, FastLoggerVariable.P_UP_LL },
                    { 0x00000001, FastLoggerVariable.P_DOWN },
                    { 0x01F44E88, FastLoggerVariable.P_DOWN_HH },
                    { 0x01F44E8A, FastLoggerVariable.P_DOWN_H },
                    { 0x01F44E8C, FastLoggerVariable.P_DOWN_L },
                    { 0x01F44E8E, FastLoggerVariable.P_DOWN_LL },
                    { 0x00000003, FastLoggerVariable.T },
                    { 0x01F44EB0, FastLoggerVariable.T_HH },
                    { 0x01F44EB2, FastLoggerVariable.T_H },
                    { 0x01F44EB4, FastLoggerVariable.T_L },
                    { 0x01F44EB6, FastLoggerVariable.T_LL },
                    { 0x00640000, FastLoggerVariable.DI1 },
                    { 0x00640001, FastLoggerVariable.DI2 },
                    { 0x00640002, FastLoggerVariable.DI3 },
                    { 0x00640003, FastLoggerVariable.DI4 },
                    { 0x00640004, FastLoggerVariable.DI5 },
                    { 0x00640005, FastLoggerVariable.DI6 },
                    { 0x00640006, FastLoggerVariable.DI7 },
                    { 0x00640007, FastLoggerVariable.DI8 },
                    { 0x00640008, FastLoggerVariable.DI9 },
                    { 0x00640009, FastLoggerVariable.DI10 },
                };
            }

            private static void BuildVarTypeTable()
            {
                varTypeTable = new Tuple<ushort[], FastLoggerVarType>[]
                {
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 0 }, FastLoggerVarType.AI),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 100 }, FastLoggerVarType.DI),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 200 }, FastLoggerVarType.CNT),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 300 }, FastLoggerVarType.DO),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 400 }, FastLoggerVarType.AO),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 500, 501, 502, 503 }, FastLoggerVarType.FV),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 600, 601, 602, 603 }, FastLoggerVarType.LV),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 700, 701, 702, 703 }, FastLoggerVarType.BV),
                    new Tuple<ushort[], FastLoggerVarType> (new ushort[] { 800, 801, 802, 803 }, FastLoggerVarType.ALM),
                };
            }

            #endregion costruzione dei dizionari statici

            public static ModbusFunction GetFunctionToRead(ModbusArea modbusArea)
            {
                switch (modbusArea)
                {
                    case ModbusArea.HR:
                        return ModbusFunction.ReadHoldingRegisters;
                    case ModbusArea.CO:
                        return ModbusFunction.Null;
                    case ModbusArea.IR:
                        return ModbusFunction.ReadInputRegisters;
                    case ModbusArea.IS:
                        return ModbusFunction.Null;
                }
                return ModbusFunction.Null;
            }

            public static ModbusFunction GetFunctionToWrite(ModbusArea modbusArea)
            {
                switch (modbusArea)
                {
                    case ModbusArea.HR:
                        return ModbusFunction.PresetMultipleRegisters;
                    case ModbusArea.CO:
                        return ModbusFunction.ForceSingleCoil;
                    case ModbusArea.IR:
                        return ModbusFunction.Null;
                    case ModbusArea.IS:
                        return ModbusFunction.Null;
                }
                return ModbusFunction.Null;
            }

            public static FastLoggerLogicalObject GetLogicalObject(FastLoggerObjectID objId)
            {
                FastLoggerLogicalObject logicalObject = null;
                try
                {
                    //In caso di fallimento il tryget in questo caso restituisce null
                    loggerObjects.TryGetValue(objId, out logicalObject);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"Error: {e.Message} in {e.StackTrace}");
                }
                return logicalObject;
            }

            public static FastLoggerLogicalObject GetVariableLengthLogicalObject(FastLoggerObjectID objId, ushort numbOfRegistries)
            {
                FastLoggerLogicalObject logicalObject = GetLogicalObject(objId);
                if (logicalObject == null)
                    return null;

                logicalObject = new FastLoggerLogicalObject(logicalObject.objectId, logicalObject.fieldRegisterAddress, numbOfRegistries, logicalObject.modbusArea);
                return logicalObject;
            }

            public static Dictionary<OutType, HistoricalFileParameters> GetHistoricalFilesForDevice(FastDeviceType deviceType, EplogConfig eplogConfig, GlogConfig glogConfig)
            {
                switch (deviceType)
                {
                    case FastDeviceType.EPLOG:
                        return GetHistoricalFilesForEpLog(eplogConfig);

                    case FastDeviceType.GLOG:
                        return GetHistoricalFilesForGlog(glogConfig);
                }
                return null;
            }

            public static Dictionary<OutType, HistoricalFileParameters> GetHistoricalFilesForEpLog(EplogConfig eplogConfig)
            {
                switch (eplogConfig)
                {
                    case EplogConfig.E_PT_900:
                        return epLog_900_HistoricalFiles;

                    case EplogConfig.E_PT_300:
                        return epLog_300_HistoricalFiles;
                }
                return null;
            }

            public static Dictionary<OutType, HistoricalFileParameters> GetHistoricalFilesForGlog(GlogConfig glogConfig)
            {
                switch (glogConfig)
                {
                    case GlogConfig.G_PuPT_300:
                        return gLogHistoricalFiles;

                    case GlogConfig.G_PuPTQ_300:
                        return gLog_Q_HistoricalFiles;
                }
                return null;
            }

            //I parametri descrittivi del file dello storico degli allarmi non variano tra Eplog ed i Glog. 
            //Quindi, nel metodo, l'argomento di tipo FastDeviceType non è necessario.
            //public static HistoricalFileParameters GetAlarmsFileParametersForDevice(FastDeviceType deviceType)
            //Se dovessimo integrare anche lo Starbox allora dovremmo reintrodurlo perchè per lo Starbox i 
            //parametri descrittivi del file dello storico degli allarmi sono diversi.
            public static HistoricalFileParameters GetAlarmsFileParametersForEplogAndGlog()
            {
                HistoricalFileParameters fileParams = new HistoricalFileParameters(OutType.None, 255, 64, 0, 10, LogDataType.None);
                return fileParams;
            }

            public static FastLoggerVarType GetVarType(ushort usVt)
            {
                Tuple<ushort[], FastLoggerVarType> tupla = null;
                try
                {
                    tupla = varTypeTable.FirstOrDefault(tup => tup.Item1.Any(us => us == usVt));
                    return tupla == null ? FastLoggerVarType.NONE : tupla.Item2;
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"Error: {e.Message} in decoding variable type {usVt}");
                }
                return FastLoggerVarType.NONE;
            }

            public static FastLoggerVariable GetVariable(FastDeviceType deviceType, uint varCode)
            {
                FastLoggerVariable retVal = FastLoggerVariable.NONE;
                if (deviceType == FastDeviceType.UNKNOWN)
                    return retVal;

                Dictionary<uint, FastLoggerVariable> currDict;
                switch (deviceType)
                {
                    case FastDeviceType.EPLOG:
                        currDict = epLogVariables;
                        break;

                    case FastDeviceType.GLOG:
                        currDict = gLogVariables;
                        break;

                    default:
                        return FastLoggerVariable.NONE;
                }

                currDict.TryGetValue(varCode, out retVal);
                return retVal;
            }

            #region Per il simulatore

            public static FastLoggerLogicalObject GetLogicalObjectFromModbusAddress(ushort modbusAddress)
            {
                try
                {
                    return loggerObjects.Values.FirstOrDefault(lo => lo.fieldRegisterAddress == modbusAddress);
                }
                catch (Exception)
                {
                    return null;
                }
            }

            public static ushort GetVarCodeFromVarType(FastLoggerVarType fastLoggerVarType)
            {
                Tuple<ushort[], FastLoggerVarType> tuple = null;
                try
                {
                    tuple = varTypeTable.FirstOrDefault(t => t.Item2 == fastLoggerVarType);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"Error: {e.Message} in getting code for {fastLoggerVarType}");
                }
                if (tuple != null)
                    return tuple.Item1[0];

                return 0xFFFF;
            }

            public static uint GetVarCodeFromVariable(FastDeviceType deviceType, FastLoggerVariable fastLoggerVariable)
            {
                uint retVal = 0xFFFFFFFF;
                if (deviceType == FastDeviceType.UNKNOWN)
                    return retVal;

                Dictionary<uint, FastLoggerVariable> currDict;
                switch (deviceType)
                {
                    case FastDeviceType.EPLOG:
                        currDict = epLogVariables;
                        break;

                    case FastDeviceType.GLOG:
                        currDict = gLogVariables;
                        break;

                    default:
                        return retVal;
                }

                KeyValuePair<uint, FastLoggerVariable> kvPair = currDict.FirstOrDefault(kvp => kvp.Value == fastLoggerVariable);
                return kvPair.Key;
            }

            #endregion Per il simulatore
        }


        public class FastLoggerLogicalObject
        {
            public readonly FastLoggerObjectID objectId;
            public readonly ushort fieldRegisterAddress;  //Registro di indirizzo (Non byte)
            public readonly ushort fieldRegisterLength;   //Lunghezza in registry (Non bytes)
            public readonly ModbusArea modbusArea;

            public FastLoggerLogicalObject(FastLoggerObjectID objectId, ushort fieldRegisterAddress, ushort fieldRegisterLength, ModbusArea modbusArea)
            {
                this.objectId = objectId;
                this.fieldRegisterAddress = fieldRegisterAddress;  //Registro di indirizzo (Non byte)
                this.fieldRegisterLength = fieldRegisterLength;
                this.modbusArea = modbusArea;
            }
        }

        public class HistoricalFileParameters
        {
            public readonly OutType FileOutType;
            public readonly ushort FileNumber;
            public readonly ushort FileRecordsCapacity; //Dimensioni del file in numero di campioni
            public readonly uint SampleInterval; //tempo di campionamento in minuti
            public readonly ushort RecordSize; //Dimensioni del record in registri
            public readonly LogDataType FileLogDataType;

            public HistoricalFileParameters(OutType outType, ushort fileNumber, ushort fileRecordsCapacity, uint sampleInterval, ushort recordSize, LogDataType logDataType)
            {
                this.FileOutType = outType;
                this.FileNumber = fileNumber;
                this.FileRecordsCapacity = fileRecordsCapacity;
                this.SampleInterval = sampleInterval;
                this.RecordSize = recordSize;
                this.FileLogDataType = logDataType;
            }
        }

        public class FastLoggerAnswer : PacketsContainer
        {
            public readonly FastLoggerObjectID objId = FastLoggerObjectID.Unknown;

            public FastLoggerAnswer(FastLoggerObjectID objId, byte[] receivedBytes) : base(receivedBytes)
            {
                if (receivedBytes == null)
                    return;

                this.objId = objId;
            }
        }

        public class HistoricalFileUtils
        {
            public readonly HistoricalFileParameters fileParams;
            public readonly HistoricalFileHeader historicalFileHeader;

            public HistoricalFileUtils(HistoricalFileParameters fileParams, HistoricalFileHeader historicalFileHeader)
            {
                this.fileParams = fileParams;
                this.historicalFileHeader = historicalFileHeader;
            }

            #region metodi per trovare la data corrispondente al campione immagazzinato ad un certo indirizzo

            public int DateTimeToIndex(DateTime dateTime, bool isStartDate)
            {
                return DateTimeToIndex(dateTime, historicalFileHeader, fileParams, isStartDate);
            }

            /// <summary>
            /// Restituisce indice, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito.
            /// Il calcolo dell'indice del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC. 
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.
            /// </summary>
            /// <param name="dateTime">Istante di chiusura del campione di cui si vuole ricavare l'indice. L'istante è espresso in UTC</param>
            /// <param name="historicalFileHeader">I dati ricavati leggendo l'header del file</param>
            /// <param name="fileParams">I parametri del file aperto</param>
            /// <param name="isStartDate">Indica se considerare l'istante come apertura o chiusura del campione. 
            /// Se è False si intende che il timestamp deve essere il momento di chiusura del campione</param>
            /// <returns>Restituisce l'indice, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito. 
            /// Considerando il dateTime in UTC</returns>
            /// <remarks>Il calcolo dell'indice del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC.
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.</remarks>
            private int DateTimeToIndex(DateTime dateTime, HistoricalFileHeader historicalFileHeader, HistoricalFileParameters fileParams, bool isStartDate)
            {
                int deltaSamples = (int)((historicalFileHeader.lastSampleTimeStamp - dateTime).TotalMinutes / fileParams.SampleInterval);
                if ((historicalFileHeader.lastSampleTimeStamp - dateTime).TotalMinutes % fileParams.SampleInterval > 0)
                {
                    //Se dateTime non era all'istante di apertura del campione lo correggo
                    deltaSamples++;

                    if (!isStartDate)
                        deltaSamples++;
                }

                int lastSampleIndex = (int)(historicalFileHeader.olderSampleIndex - 1);
                int sampleIndex = lastSampleIndex - deltaSamples;
                if (sampleIndex < 0)
                    sampleIndex = sampleIndex + fileParams.FileRecordsCapacity;

                return sampleIndex;
            }

            /// <summary>
            /// Restituisce l'indirizzo modbus, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito.
            /// Il calcolo dell'indirizzo del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC. 
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.
            /// </summary>
            /// <param name="dateTime">Istante di chiusura del campione di cui si vuole ricavare l'indice. L'istante è espresso in UTC</param>
            /// <param name="isStartDate">Indica se considerare l'istante come apertura o chiusura del campione. 
            /// Se è False si intende che il timestamp deve essere il momento di chiusura del campione</param>
            /// <returns>Restituisce l'indice, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito. 
            /// Considerando il dateTime in UTC</returns>
            /// <remarks>Il calcolo dell'indirizzo del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC.
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.</remarks>
            public ushort DateTimeToAddr(DateTime dateTime, bool isStartDate)
            {
                return DateTimeToAddr(dateTime, historicalFileHeader, fileParams, isStartDate);
            }

            /// <summary>
            /// Restituisce l'indirizzo modbus, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito.
            /// Il calcolo dell'indirizzo del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC. 
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.
            /// </summary>
            /// <param name="dateTime">Istante di chiusura del campione di cui si vuole ricavare l'indice. L'istante è espresso in UTC</param>
            /// <param name="historicalFileHeader">I dati ricavati leggendo l'header del file</param>
            /// <param name="fileParams">I parametri del file aperto</param>
            /// <param name="isStartDate">Indica se considerare l'istante come apertura o chiusura del campione. 
            /// Se è False si intende che il timestamp deve essere il momento di chiusura del campione</param>
            /// <returns>Restituisce l'indice, nel file, del campione che si è chiuso all'istante indicato dal dateTime inserito. 
            /// Considerando il dateTime in UTC</returns>
            /// <remarks>Il calcolo dell'indirizzo del campione si basa sul timestamp dell'ultimo campione. Questo è espresso in UTC.
            /// Quindi anche il timestamp che viene passato nel metodo deve essere espresso in UTC.</remarks>
            private ushort DateTimeToAddr(DateTime dateTime, HistoricalFileHeader historicalFileHeader, HistoricalFileParameters fileParams, bool isStartDate)
            {
                int sampleIndex = DateTimeToIndex(dateTime, historicalFileHeader, fileParams, isStartDate);
                return (ushort)(sampleIndex * 2 + 6);
            }

            #endregion metodi per trovare la data corrispondente al campione immagazzinato ad un certo indirizzo


            public ushort GetMaxAddr()
            {
                return (ushort)(fileParams.FileRecordsCapacity * fileParams.RecordSize + 6);
            }


            #region metodi per trovare l'indirizzo a cui è immagazzinato il campione che ha un certo timestamp

            public DateTime AddressToDateTime(ushort address)
            {
                return AddressToDateTime(address, historicalFileHeader, fileParams);
            }

            private DateTime AddressToDateTime(ushort address, HistoricalFileHeader historicalFileHeader, HistoricalFileParameters fileParams)
            {
                int sampleIndex = (address - 6) / 2;
                return IndexToDateTime(sampleIndex, historicalFileHeader, fileParams);
            }

            private DateTime IndexToDateTime(int sampleIndex, HistoricalFileHeader historicalFileHeader, HistoricalFileParameters fileParams)
            {
                int lastSampleIndex = (int)(historicalFileHeader.olderSampleIndex - 1);
                int deltaSamples = lastSampleIndex - sampleIndex;
                if (deltaSamples < 0)
                    deltaSamples += fileParams.FileRecordsCapacity;
                int deltaMinutes = (int)(deltaSamples * fileParams.SampleInterval);
                DateTime sampleTimeStamp = historicalFileHeader.lastSampleTimeStamp.AddMinutes(-deltaMinutes);
                return sampleTimeStamp;
            }


            #endregion metodi per trovare l'indirizzo a cui è immagazzinato il campione che ha un certo timestamp

        }

    }
}
