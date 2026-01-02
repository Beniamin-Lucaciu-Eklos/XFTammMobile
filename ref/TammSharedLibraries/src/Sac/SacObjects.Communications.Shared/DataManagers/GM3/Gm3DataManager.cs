using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DpTableStorer;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Gm3DataManager : MeasureStorageDataManager
    {
        private Gm3DpTableManager gm3DpTableManager;
        private Gm3ZdTableManager Gm3ZdTableManager;

        private PlumDeviceType plumDeviceType;
        public PlumDeviceType PlumDeviceType
        {
            get
            {
                return plumDeviceType;
            }
            set
            {
                if (plumDeviceType == PlumDeviceType.unknown)
                    plumDeviceType = value;
            }
        }

        protected readonly int ofgc;
        protected readonly TimeZoneHelper.Zone remoteZoneCode;
        protected readonly TimeZoneHelper.Zone deviceZoneCode;
        //protected readonly TimeZoneHelper BaseTime;

        public TimeZoneHelper TimeZoneHelper
        {
            get { return BaseTime; }
        }

        /// <summary>
        /// True se la struttura della DP table è diversa da null
        /// </summary>
        public bool DpTableKnown { get { return GetCurrDpTableStruct() != null; } }

        /// <summary>
        /// True se la struttura della Zd table è diversa da null
        /// </summary>
        public bool ZdTableKnown { get { return GetCurrZdTableStruct() != null; } }

        public Gm3DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }

            this.ofgc = ofgc;
            this.remoteZoneCode = remoteZoneCode;
            this.deviceZoneCode = deviceZoneCode;

            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);

            gm3DpTableManager = new Gm3DpTableManager();
            Gm3ZdTableManager = new Gm3ZdTableManager();
        }


        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            byte[] gm3Frame = (byte[])dataPack;
            Gm3MessageType messageType = GetGm3MessageType(gm3Frame);

            switch (messageType)
            {
                case Gm3MessageType.DpTableStructAnswer:
                    return ExtractDpTableStrucFrames(gm3Frame);

                case Gm3MessageType.ZdTableStructAnswer:
                    return ExtractZdTableStrucFrames(gm3Frame);

                case Gm3MessageType.CurrentValuesAnswer:
                    return ExtractDpTableValuesFrames(gm3Frame, sr);

                case Gm3MessageType.CurrentEventsAnswer:
                    return ExtractZdTableEventsFrames(gm3Frame, sr);

                case Gm3MessageType.RegisteredDataNextAnswer:
                    return ExtractRegisteredDataFrames(gm3Frame, sr);
            }

            return true;
        }

        #region Metodi di estrazione delle varie strutture

        #region Metodi di estrazione della struttura della DP Table

        private bool ExtractDpTableStrucFrames(byte[] gm3Frame)
        {
            int index = 8;
            byte numbOfLines = gm3Frame[index++];

            ushort tableIndex;
            if (!ValueExtractionHelper.EstraiValoreLe(gm3Frame, ref index, out tableIndex))
            {
                LoggerManager.Warn("Can't extract number of lines from DP table struct frame");
                return false;
            }

            //if (tableIndex >= numbOfLines)
            //{
            //    LoggerManager.Warn($"First line index {tableIndex} is higher then number of lines {numbOfLines}");
            //}

            if (tableIndex == 0)
            {
                //Se sto ricevendo il primo pacchetto della struttura della tabela. Creo la lista.  
                gm3DpTableManager.ReceivedDpTableStruct = new List<DpTableEntry>();
            }
;
            for (int i = 0; i < numbOfLines; i++)
            {
                DpTableEntry tableEntry = ExtractDpTableStructEntry(gm3Frame, ref index, tableIndex + i);
                if (tableEntry == null)
                {
                    LoggerManager.Warn($"Can't extract line {i} from DP table struct frame");
                    continue;
                }
                gm3DpTableManager.ReceivedDpTableStruct.Add(tableEntry);
            }
            LoggerManager.Debug($"Added {numbOfLines} entries in DP Table Struct");

            gm3DpTableManager.DumpReceivedDpTableStruct(tableIndex, tableIndex + numbOfLines);

            return true;
        }

        private DpTableEntry ExtractDpTableStructEntry(byte[] gm3Frame, ref int index, int lineIndex)
        {
            //Campo descrizione
            int endOfField = ByteArrayHelper.FirstIndexOf(gm3Frame, new byte[] { 0x00 }, index);
            if (endOfField == -1)
            {
                LoggerManager.Warn($"Error in extracting name of line {lineIndex} from DP table struct");
                return null;
            }

            byte[] nameBa = new byte[endOfField - index];
            Array.Copy(gm3Frame, index, nameBa, 0, endOfField - index);
            string name = Encoding.UTF8.GetString(nameBa);
            index = endOfField + 1;


            //Campo unità di misura
            endOfField = ByteArrayHelper.FirstIndexOf(gm3Frame, new byte[] { 0x00 }, index);
            if (endOfField == -1)
            {
                LoggerManager.Warn($"Error in extracting description of line {lineIndex} from DP table struct");
                return null;
            }

            byte[] meterUnitBa = new byte[endOfField - index];
            Array.Copy(gm3Frame, index, meterUnitBa, 0, endOfField - index);
            string meterUnit = Encoding.UTF8.GetString(meterUnitBa);
            index = endOfField + 1;

            byte indexField = gm3Frame[index++];

            byte additionalInfo = gm3Frame[index++];

            LoggerManager.Debug($"Line {lineIndex}: Name: \"{name}\",  Meter Unit: \"{Encoding.ASCII.GetString(meterUnitBa)}\", Index: 0x{indexField:X2}, Additional Info: 0x{additionalInfo:X2}, Description: \"{name}\"");

            DpTableEntry retVal = new DpTableEntry(lineIndex, name, meterUnit, indexField, additionalInfo, name);
            return retVal;
        }

        #endregion Metodi di estrazione della struttura della DP Table



        #region Metodi di estrazione della struttura della ZD Table

        private bool ExtractZdTableStrucFrames(byte[] gm3Frame)
        {
            int index = 8;
            byte numbOfLines = gm3Frame[index++];

            ushort tableIndex;
            if (!ValueExtractionHelper.EstraiValoreLe(gm3Frame, ref index, out tableIndex))
            {
                LoggerManager.Warn("Can't extract number of lines from DP table struct frame");
                return false;
            }

            if (tableIndex == 0)
            {
                //Se sto ricevendo il primo pacchetto della struttura della tabela. Creo la lista.  
                Gm3ZdTableManager.ReceivedZdTableStruct = new List<ZdTableEntry>();
            }
;
            for (int i = 0; i < numbOfLines; i++)
            {
                ZdTableEntry tableEntry = ExtractZdTableStructEntry(gm3Frame, ref index, tableIndex + i);
                if (tableEntry == null)
                {
                    LoggerManager.Warn($"Can't extract line {i} from ZD table struct frame");
                    continue;
                }
                Gm3ZdTableManager.ReceivedZdTableStruct.Add(tableEntry);
            }
            LoggerManager.Debug($"Added {numbOfLines} entries in ZD Table Struct");

            Gm3ZdTableManager.DumpZdTableStruct();

            return true;
        }

        private ZdTableEntry ExtractZdTableStructEntry(byte[] gm3Frame, ref int index, int lineIndex)
        {
            //Campo Code
            byte Code = gm3Frame[index];
            index++;

            //Campo descrizione
            int endOfFieldDescription = ByteArrayHelper.FirstIndexOf(gm3Frame, new byte[] { 0x00 }, index);
            if (endOfFieldDescription == -1)
            {
                LoggerManager.Warn($"Error in extracting description of line {lineIndex} from ZD table struct");
                return null;
            }

            byte[] descBa = new byte[endOfFieldDescription - index];
            Array.Copy(gm3Frame, index, descBa, 0, endOfFieldDescription - index);
            string description = Encoding.UTF8.GetString(descBa);
            index = endOfFieldDescription + 1;

            //Campo Amount of registered params
            byte NumOfParams = gm3Frame[index];
            index++;

            if (NumOfParams < 0)
            {
                LoggerManager.Warn($"Error in extracting amount of params associated to the event '{description}' of line {lineIndex} from ZD table struct: amount of params cannot be negative!");
                return null;
            }

            //Inizializzo la lista degli indici dei parametri relativi alla tabella DP
            //Gli indici sono su 2 byte
            List<ushort> AssociatedParamsIndex = new List<ushort>(NumOfParams);

            for (int i = 0; i < NumOfParams; i++/*,index+=2*/)
            {
                ushort DPIndex = BitConverter.ToUInt16(gm3Frame, index);
                AssociatedParamsIndex.Add(DPIndex);
                index += 2;
            }

            ZdTableEntry retVal = new ZdTableEntry(Code, description, NumOfParams, AssociatedParamsIndex);

            LoggerManager.Debug($"Detected descriptor for ZDTable Entry: {retVal}");

            return retVal;
        }

        #endregion Metodi di estrazione della struttura della ZD Table





        #region Metodi di estrazione dei valori correnti della DP Table

        private DpTableEntry[] GetCurrDpTableStruct()
        {
            if (gm3DpTableManager.ReceivedDpTableStruct != null)
                return gm3DpTableManager.ReceivedDpTableStruct.ToArray();
            else
                return GetDpTableStructFromDevType();
        }

        private DpTableEntry[] GetDpTableStructFromDevType()
        {
            switch (plumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    return Gm3DpTableManager.DefaultMacR6IoTDpTableStruct;

                case PlumDeviceType.MacR6_Z0:
                    return Gm3DpTableManager.DefaultMacR6Z0DpTableStruct;

                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    return Gm3DpTableManager.MacBat5_3653_DpTableStruct;
                default:
                    break;
            }
            LoggerManager.Warn($"Can't find DP table struct for {plumDeviceType}");
            return null;
        }

        private DpTableStorer GetDpTableStorer()
        {
            DpTableStorer dpTableStorer;
            switch (plumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    dpTableStorer = new MacR6IoTDpTableStorer(plumDeviceType, ofgc, BaseTime);
                    return dpTableStorer;

                case PlumDeviceType.MacR6_Z0:
                    dpTableStorer = new MacR6Z0DpTableStorer(plumDeviceType, ofgc, BaseTime);
                    return dpTableStorer;

                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    dpTableStorer = new MacBat5_3653_DpTableStorer(plumDeviceType, ofgc, BaseTime);
                    return dpTableStorer;
            }
            LoggerManager.Warn($"Can't find DP table Storer for {plumDeviceType}");
            return null;
        }

        private bool ExtractDpTableValuesFrames(byte[] gm3Frame, IStrategyResult sr)
        {
            //Scelgo la struttura della tabella prendo quello di default o quello ricevuto dal meter nel caso in cui lo abbia mandato.
            DpTableEntry[] currTableStruct = GetCurrDpTableStruct();

            if (currTableStruct == null)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Missing DPTable structure");
                return false;
            }

            int index = 8;
            byte numbOfLines = gm3Frame[index++];

            ushort tableIndex;
            if (!ValueExtractionHelper.EstraiValoreLe(gm3Frame, ref index, out tableIndex))
            {
                LoggerManager.Warn("Can't extract number of lines from DP table struct frame");
                return false;
            }

            if (tableIndex >= numbOfLines)
            {
                LoggerManager.Warn($"First line index {tableIndex} is higher then number of lines {numbOfLines}");
            }

            //Inizializzata nel costruttore Gm3ExtraInfo
            //if (tableIndex == 0)
            //{
            //    //Se sto ricevendo il primo pacchetto dei valori correnti creo la lista 
            //    ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList = new List<DpTableValue>();
            //}

            DpTableEntry tableEntry;
            DpTableValue dpTableValue;
            for (int i = 0; i < numbOfLines; i++)
            {
                tableEntry = currTableStruct[tableIndex + i];
                //Se è null vado avanti o esco?
                dpTableValue = ExtractDpTableValue(gm3Frame, ref index, tableEntry);
                if (dpTableValue != null)
                    ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.Add(dpTableValue);
            }
            return true;
        }


        /// <summary>
        /// Estrae ed effettua lo store dei valori correnti della DP Table
        /// </summary>
        /// <param name="sr">IStrategyResult in cui salvare i valori</param>
        public void ExtractCurrentValues(IStrategyResult sr)
        {
            LoggerManager.Debug(((Gm3ExtraInfo)sr.InternalInfo).DumpDPTableValues());
            LoggerManager.Debug(((Gm3ExtraInfo)sr.InternalInfo).DumpZDTableValues());

            DpTableStorer dpTableStorer = GetDpTableStorer();
            if (dpTableStorer == null)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Missing DPTable storer");
                return;
            }
            dpTableStorer.StoreValues(sr);
        }

        private DpTableValue ExtractDpTableValue(byte[] gm3Frame, ref int index, DpTableEntry tableEntry)
        {
            int fieldLength = Gm3DpTableManager.GetFieldLengthFromAddInfo(tableEntry.AdditionaInfo);
            if (fieldLength == int.MinValue)
            {
                LoggerManager.Warn($"Error in extracting field {tableEntry}");
                return null;
            }

            byte status = gm3Frame[index++];

            //Caso stringa
            if (fieldLength == -1)
            {
                int endOfField = ByteArrayHelper.FirstIndexOf(gm3Frame, new byte[] { 0x00 }, index);
                if (endOfField == -1)
                {
                    LoggerManager.Warn($"Error in extracting field {tableEntry}");
                    return null;
                }

                fieldLength = endOfField - index;
            }

            byte[] field = new byte[fieldLength];
            Array.Copy(gm3Frame, index, field, 0, fieldLength);
            FieldType? fieldType = Gm3DpTableManager.GetFieldTypeFromAddInfo(tableEntry.AdditionaInfo);

            if (fieldType == null)
            {
                LoggerManager.Warn($"Error in extracting field {tableEntry}");
                return null;
            }

            index += (fieldLength);

            //Nel caso di stringa copio nel campo field tutti i byte che compongono la stringa, escluso
            //il byte di valore 0x00 che fa da terminatore. Il fieldLenght conta i bytes del campo, escluso
            //Il byte di valore 0x00 che funge da terminatore.
            //Per riallineare index con il capo succesivo devo incrementare index di uno, in modo da saltare
            //il byte di valore 0x00 che funge da terminatore e passare al campo successivo.
            if (fieldType == FieldType.String)
                index++;

            Object obj = ExtractFieldValue(field, fieldType.Value, tableEntry.IndexField);

            DpTableValue dpTableValue = new DpTableValue(tableEntry, status, field, fieldLength, fieldType.Value, obj);
            LoggerManager.Debug($"Extracted DpTableValue: {tableEntry}");

            return dpTableValue;
        }

        private Object ExtractFieldValue(byte[] field, FieldType fieldType, byte indexField)
        {
            switch (fieldType)
            {
                case FieldType.Int8:
                    return (sbyte)field[0];

                case FieldType.Int16:
                    return BitConverter.ToInt16(field, 0);

                case FieldType.Int32:
                    return BitConverter.ToInt32(field, 0);

                case FieldType.Uint8:
                    return field[0];

                case FieldType.Uint16:
                    return BitConverter.ToUInt16(field, 0);

                case FieldType.Uint32:
                    return BitConverter.ToUInt32(field, 0);

                case FieldType.Float32:
                    return BitConverter.ToSingle(field, 0);

                case FieldType.Float64:
                    return BitConverter.ToDouble(field, 0);

                case FieldType.Bool:
                    return field[0] > 0;

                case FieldType.String:
                    return Encoding.UTF8.GetString(field);
            }
            return null;
        }

        #endregion Metodi di estrazione dei valori correnti della DP Table


        #region Metodi di estrazione dei RegisteredData

        private bool ExtractRegisteredDataFrames(byte[] gm3Frame, IStrategyResult sr)
        {
            int index = 8;
            byte numbOfSamples = gm3Frame[index++];

            ushort tableIndex;
            if (!ValueExtractionHelper.EstraiValoreLe(gm3Frame, ref index, out tableIndex))
            {
                LoggerManager.Warn("Can't extract table index in Registered data Frame");
                return false;
            }

            byte samplingPeriod = gm3Frame[index++];

            int minute = gm3Frame[index++];
            int hour = gm3Frame[index++];
            int day = gm3Frame[index++];
            int month = gm3Frame[index++];
            int year = gm3Frame[index++];


            DateTime timeStamp;
            try
            {
                timeStamp = new DateTime(year + 2000, month, day, hour, minute, 0);
            }
            catch (Exception)
            {
                LoggerManager.Warn("Can't extract timestamp in Registered data Frame");
                return false;
            }

            uint sampleIndex;
            if (!ValueExtractionHelper.EstraiValoreLe(gm3Frame, ref index, out sampleIndex))
            {
                LoggerManager.Warn("Can't extract sample index in Registered data Frame");
                return false;
            }

            DpTableEntry[] currTableStruct = GetCurrDpTableStruct();
            if (currTableStruct == null)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Missing DP Table structure");
                return false;
            }

            DpTableEntry tableEntry = currTableStruct[tableIndex];
            DpTableValue dpTableValue;
            List<DpTableValue> dpTableValueList = new List<DpTableValue>();
            for (int i = 0; i < numbOfSamples; i++)
            {
                //Se è null vado avanti o esco?
                dpTableValue = ExtractDpTableValue(gm3Frame, ref index, tableEntry);
                if (dpTableValue != null)
                    dpTableValueList.Add(dpTableValue);
            }

            //Appoggio i dati nelle ExtraInfo
            ((Gm3ExtraInfo)sr.InternalInfo).RegisteredSamplesGroups.Add(new RegisteredSamplesGroup(samplingPeriod, timeStamp, dpTableValueList));

            return true;
        }

        /// <summary>
        /// Legge i RegisteredData estratti nelle InternalInfo e ne effettua lo store
        /// </summary>
        /// <param name="sr">IStrategyResult in cui salvare i valori</param>
        /// <returns></returns>
        public bool ExtractRegisteredData(IStrategyResult sr)
        {
            DpTableStorer dpTableStorer = GetDpTableStorer();
            if (dpTableStorer == null)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Missing DPTable storer");
                return false;
            }

            return dpTableStorer.StoreRegisteredValuesValues(sr);
        }

        #endregion Metodi di estrazione dei RegisteredData


        #region Estrazione eventi dalla ZD Table

        /// <summary>
        /// Estrae i valori della ZD Table, inserendoli temporaneamente nelle InternalInfo
        /// </summary>
        /// <param name="gm3Frame">Frame GM3 da cui estrarre</param>
        /// <param name="sr">StrategyResul nella quale salvare i dati</param>
        /// <returns>True se l'estrazione termina correttamente, false altrimenti</returns>
        private bool ExtractZdTableEventsFrames(byte[] gm3Frame, IStrategyResult sr)
        {
            //Scelgo la struttura della tabella prendo quello di default o quello ricevuto dal meter nel caso in cui lo abbia mandato.
            ZdTableEntry[] CurrentEventTableStruct = GetCurrZdTableStruct();
            DpTableEntry[] CurrentDPTableStruct = GetCurrDpTableStruct();

            if (CurrentEventTableStruct is null || CurrentDPTableStruct is null)
            {
                LoggerManager.Info($"ID {sr.IDTLT} - Missing DP Table or ZD Table structure");
                return false;
            }

            //Intestazione GM3
            int index = 8;
            ZdTableValue ZdTableValue;

            //il primo byte vale sempre 01 ma non si capisce a cosa serve.
            //Forse indica il numero di eventi presenti nel pacchetto, che in realtà sembra essere sempre 1
            //index++;
            byte NumOfEvent = gm3Frame[index++];

            //Non sappiamo a priori quanti eventi ci sono un frame GM3, però una volta estratti tutti, del frame restano solo i due byte del CRC e l'ultimo 0x16
            for (int i = 0; i < NumOfEvent; i++)
            {
                //Se è null vado avanti o esco?
                ZdTableValue = ExtractZdTableValue(gm3Frame, ref index, CurrentEventTableStruct, CurrentDPTableStruct);
                if (ZdTableValue != null)
                    ((Gm3ExtraInfo)sr.InternalInfo).ZdTableEventsList.Add(ZdTableValue);
            }
            return true;
        }

        /// <summary>
        /// Ottiene il descrittore della ZD Table
        /// </summary>
        /// <returns>L'array dei descrittori della tabella ZD</returns>
        private ZdTableEntry[] GetCurrZdTableStruct()
        {
            if (Gm3ZdTableManager.ReceivedZdTableStruct != null)
                return Gm3ZdTableManager.ReceivedZdTableStruct.ToArray();
            else
                return GetZdTableStructFromDevType();
        }

        /// <summary>
        /// Ricava il descrittore della ZD Table, basandosi sul DeviceType
        /// </summary>
        /// <returns>Un arry di descttori delle entrate della ZD Table</returns>
        private ZdTableEntry[] GetZdTableStructFromDevType()
        {
            switch (plumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    return Gm3ZdTableManager.DefaultMacR6IoTZdTableStruct;

                case PlumDeviceType.MacR6_Z0:
                    return Gm3ZdTableManager.DefaultMacR6Z0ZdTableStruct;

                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    return Gm3ZdTableManager.DefaultMacBat5ZdTableStruct;
            }
            return null;
        }

        /// <summary>
        /// Estrae una riga dalla ZD Table (corrisponde ad un evento)
        /// </summary>
        /// <param name="gm3Frame">Frame contenente i valori della Tabella ZD</param>
        /// <param name="index">Indice dal quale far partire l'estrazione</param>
        /// <param name="tableEntries">Descritttori delle entrate della ZD Table</param>
        /// <param name="currentDPTableStruct">Valori correnti della DP Table, per recuperare i parametri degli eventi</param>
        /// <returns>Una riga della ZD Table</returns>
        private ZdTableValue ExtractZdTableValue(byte[] gm3Frame, ref int index, ZdTableEntry[] tableEntries, DpTableEntry[] currentDPTableStruct)
        {
            ushort Index2B = BitConverter.ToUInt16(gm3Frame, index);
            index += 2;

            uint Index4B = BitConverter.ToUInt32(gm3Frame, index);
            index += 4;

            byte Code = gm3Frame[index];
            index++;

            DateTime Start = GetEventDateTime(gm3Frame, ref index);
            DateTime End = GetEventDateTime(gm3Frame, ref index);

            List<DpTableValue> AdditionParams = new List<DpTableValue>();
            ZdTableEntry TableEntry = tableEntries[Code];

            foreach (ushort DpIndex in TableEntry.ListOfParamsIndex)
            {
                DpTableValue Param = ExtractDpTableValue(gm3Frame, ref index, currentDPTableStruct[DpIndex]);
                AdditionParams.Add(Param);
            }

            ZdTableValue ZdValue = new ZdTableValue(TableEntry, Index2B, Index4B, Start, End, AdditionParams);
            return ZdValue;
        }

        /// <summary>
        /// Estare gli eventi (prendendo i valori dalle ExtraInfo) e li salva nella IStrategyResult, se non sono già conosciuti dal SAC
        /// </summary>
        /// <param name="lastKnownEvent">ID dell'ultimo evento conosciuto</param>
        /// <param name="sr"></param>
        /// <returns>Il numero di eventi salvati in IStrategyResult</returns>
        public int StoreEvents(uint lastKnownEvent, IStrategyResult sr)
        {
            int StoredCounter = 0;

            //Filtro, creando e salvando i soli eventi con indice maggiore a quello conosciuto
            foreach (ZdTableValue ZdLine in ((Gm3ExtraInfo)sr.InternalInfo).ZdTableEventsList.Where(l => ((l.Index4B >= lastKnownEvent) || (l.Start != l.End))))
            {
                List<MeterEvent> Ev = CreateEvent(ZdLine);
                if (Ev != null)
                {
                    sr.Events.AddRange(Ev);
                    StoredCounter += Ev.Count;
                }
            }
            return StoredCounter;
        }

        /// <summary>
        /// Crea uno o due eventi (inizio/fine) da una riga estratta della tabella
        /// </summary>
        /// <param name="zdLine">Riga estratta dalla ZD Table</param>
        private List<MeterEvent> CreateEvent(ZdTableValue zdLine)
        {
            List<MeterEvent> Events = new List<MeterEvent>();

            if (zdLine.Start == zdLine.End)
                Events.Add(CreateSingleEvent(zdLine));
            else
                Events.AddRange(CreateStartStopEvents(zdLine));

            return Events;
        }

        /// <summary>
        /// Crea due eventi, uni di inizio e uno di fine, da una riga della ZD Table
        /// </summary>
        /// <param name="zdLine">Riga estratta della ZD Table</param>
        private List<MeterEvent> CreateStartStopEvents(ZdTableValue zdLine)
        {
            if (zdLine.End == DateTime.MinValue)
            {
                //Se la data di fine non è stata recuperata, allora l'evento ha solo l'inizio. Lo si inserisce
                //in una coda degli eventi differenti, perchè poi verrà inserioto nella coda classica con Inizio/Fine, quando verrà
                //inviato nuovamente con la data di fine popolata
                MeterEvent ExtraEvent = new MeterEvent()
                {
                    ProgressivoEvento = zdLine.Index4B,
                    DataEvento = zdLine.Start,
                    SourceQueue = (int)LogSource.communication,
                    Descrizione = zdLine.ZdTableEntry.Description,
                    HexEvento = zdLine.ZdTableEntry.Code.ToString("X2"),
                    GlobalID = GetGlobalEVentID(zdLine.ZdTableEntry.Code),
                    InizioFine = EventStartEnd.Inizio,
                    InfoAggiuntive1 = GetInfoAggiuntive1(zdLine),
                    InfoAggiuntive2 = GetInfoAggiuntive2(zdLine)
                };
                return new List<MeterEvent>() { ExtraEvent };
            }

            //Se invece entrambe le date sono popolate
            //Si creeranno 2 eventi con lo stesso progressivo. La data dell'evento è uno dei campi chiave della tabella,
            //quindi non avremo chiave duplicate
            MeterEvent EvStart = new MeterEvent()
            {
                ProgressivoEvento = zdLine.Index4B,
                DataEvento = zdLine.Start,
                SourceQueue = EVENTS_QUEUE,
                Descrizione = zdLine.ZdTableEntry.Description,
                HexEvento = zdLine.ZdTableEntry.Code.ToString("X2"),
                GlobalID = GetGlobalEVentID(zdLine.ZdTableEntry.Code),
                InizioFine = EventStartEnd.Inizio,
                InfoAggiuntive1 = GetInfoAggiuntive1(zdLine),
                InfoAggiuntive2 = GetInfoAggiuntive2(zdLine),
            };

            MeterEvent EvEnd = new MeterEvent()
            {
                ProgressivoEvento = zdLine.Index4B,
                DataEvento = zdLine.End,
                SourceQueue = EVENTS_QUEUE,
                Descrizione = zdLine.ZdTableEntry.Description,
                HexEvento = zdLine.ZdTableEntry.Code.ToString("X2"),
                GlobalID = GetGlobalEVentID(zdLine.ZdTableEntry.Code),
                InizioFine = EventStartEnd.Fine,
                InfoAggiuntive1 = GetInfoAggiuntive1(zdLine),
                InfoAggiuntive2 = GetInfoAggiuntive2(zdLine),
            };

            return new List<MeterEvent>() { EvStart, EvEnd };
        }

        /// <summary>
        /// Crea un singolo evento da una riga della ZD Table
        /// </summary>
        /// <param name="zdLine">Riga estratta della ZD Table</param>
        private MeterEvent CreateSingleEvent(ZdTableValue zdLine)
        {
            MeterEvent Ev = new MeterEvent
            {
                ProgressivoEvento = zdLine.Index4B,
                DataEvento = zdLine.Start,
                SourceQueue = EVENTS_QUEUE,
                Descrizione = zdLine.ZdTableEntry.Description,
                HexEvento = zdLine.ZdTableEntry.Code.ToString("X2"),
                GlobalID = GetGlobalEVentID(zdLine.ZdTableEntry.Code),
                InizioFine = EventStartEnd.NonDefinito,
                InfoAggiuntive1 = GetInfoAggiuntive1(zdLine),
                InfoAggiuntive2 = GetInfoAggiuntive2(zdLine),
            };

            return Ev;
        }

        /// <summary>
        /// Estrae un DateTime dai byte del frame GM3. index avanza di 6
        /// </summary>
        /// <param name="gm3Frame">Frame GM3</param>
        /// <param name="index">Indice del byte da cui partire nel frame</param>
        /// <returns>Il DateTime dell'evento, DateTime.MinValue se la data non è corretta</returns>
        private DateTime GetEventDateTime(byte[] gm3Frame, ref int index)
        {
            int Year = 0, Month = 0, Day = 0, Hour = 0, Minute = 0, Second = 0;
            try
            {
                Second = gm3Frame[index++];
                Minute = gm3Frame[index++];
                Hour = gm3Frame[index++];
                Day = gm3Frame[index++];
                Month = gm3Frame[index++];
                Year = gm3Frame[index++];
                Year += 2000;

                return new DateTime(Year, Month, Day, Hour, Minute, Second);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error creating Event Timestamp: {Year}/{Month}/{Day}:{Hour}:{Minute}:{Second}. Error:{e.Message}");
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Ricava la stringa delle info aggiuntive da associare agli eventi
        /// </summary>
        /// <param name="zdLine">Riga estratta dalla ZD Table</param>
        /// <returns>String.Empty se la riga non contiene Infoaggiuntive significanti</returns>
        private static string GetInfoAggiuntive1(ZdTableValue zdLine)
        {
            //Controllo se c'è un parametro associato al totalizzatore
            DpTableValue TotalizerLine = zdLine.DPValuesAssociated.FirstOrDefault(l => l.DpTableEntry.IndexInTable == 0);
            if (TotalizerLine != null)
            {
                double Totalizer = (double)TotalizerLine.ExtractedObject;

                int multiplier = GetMultiplier(TotalizerLine.DpTableEntry.IndexField, TotalizerLine.DpTableEntry.MeterUnit);
                Totalizer *= multiplier;

                //Scelgo l'outType
                OutType PhysicalQuantity = OutType.Tot_Vb;
                if (GetDataOriginFromStatus(TotalizerLine.Status) == DataOrigin.Measured)
                    PhysicalQuantity = OutType.Tot_Vm;

                return $"{PhysicalQuantity} {Totalizer}";
            }

            return string.Empty;
        }

        /// <summary>
        /// Crea una stringa del formato [Descr:Valore][...:...]..., con tutti gli oggetti della Dp Table associati all'evento 
        /// </summary>
        /// <param name="zdLine">Riga della ZD Table (un evento)</param>
        /// <returns>Tutti i parametri associati</returns>
        private string GetInfoAggiuntive2(ZdTableValue zdLine)
        {
            StringBuilder Sb = new StringBuilder();
            foreach (var item in zdLine.DPValuesAssociated)
            {
                Sb.Append($"[{item.DpTableEntry.Name}:{item.ExtractedObject}]");
            }
            return Sb.ToString();
        }

        /// <summary>
        /// Mappa il codice dell'evento (che dipende dalla versione della ZD Table) in un codice univoco usato dal SAC (egid)
        /// </summary>
        /// <param name="code">Codice della ZD Table</param>
        /// <returns>L'EGID rimappato, 0 nei casi di errore (Unknown)</returns>
        private int? GetGlobalEVentID(byte code)
        {
            switch (plumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    return GetValueOrDefault(code, MacR6_IoT_Events);
                case PlumDeviceType.MacR6_Z0:
                    return GetValueOrDefault(code, MacR6_Z0_Events);
                case PlumDeviceType.MacBat5:
                    return GetValueOrDefault(code, MacBAT5_Events); ;
                default:
                    return 0; //Unknown
            }
        }

        /// <summary>
        /// Ritona l'EGID associato al codice, basandosi sul dizionario passsatogli.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="eventDictionary"></param>
        /// <returns>L'EGID corretto, 0 altrimenti (Unknown)</returns>
        private static int? GetValueOrDefault(byte code, Dictionary<byte, int> eventDictionary)
        {
            if (eventDictionary.TryGetValue(code, out int Egid))
                return Egid;
            return 0;
        }


        #region Dizionari mappature per Egid

        private static readonly Dictionary<byte, int> MacR6_Z0_Events = new Dictionary<byte, int>
        {
            [0] = EgId.ColdRestart,
            [1] = EgId.SincroClockOK,
            [2] = EgId.ConfigurationChanged,
            [3] = EgId.RilevataManomissioneTamper,
            [4] = EgId.AlimentazioneLivelloBatteriaInferioreA10,
            [5] = EgId.BatterySubstitution,
            [6] = EgId.RimozioneNonAutorizzataBatteria,
            [7] = EgId.ConfigurationChanged,
            [8] = EgId.MaximumCounterReached,
            [9] = EgId.ConfigurationChanged,
            [10] = EgId.SuperamentoSoglia,
            [11] = EgId.ConfigurationChanged,
            [12] = EgId.ErroreGenerico,
            [13] = EgId.ResetApparato,
            [14] = EgId.ConfigurationChanged,
            [15] = EgId.ConfigurationStarted,
            [16] = EgId.ConfigurationChanged,
            [17] = EgId.ConfigurationChanged,
            [18] = EgId.Unknown,
            [19] = EgId.Unknown,
        };

        private static readonly Dictionary<byte, int> MacR6_IoT_Events = new Dictionary<byte, int>
        {
            [0] = EgId.ColdRestart,
            [1] = EgId.SincroClockOK,
            [2] = EgId.RilevataManomissioneTamper,
            [3] = EgId.AlimentazioneLivelloBatteriaInferioreA10,
            [4] = EgId.BatterySubstitution,
            [5] = EgId.ConfigurationChanged,
            [6] = EgId.GSMNetworkSignalLow,
            [7] = EgId.ConfigurationChanged,
            [8] = EgId.ConfigurationChanged,
            [9] = EgId.ConfigurationChanged,
            [10] = EgId.ConfigurationChanged,
            [11] = EgId.MaximumCounterReached,
            [12] = EgId.ResetApparato,
            [13] = EgId.ConfigurationStarted,
            [14] = EgId.ConfigurationChanged,
            [15] = EgId.ConfigurationChanged,
            [16] = EgId.RilevataManomissioneTamper,
        };

        private static readonly Dictionary<byte, int> MacBAT5_Events = new Dictionary<byte, int>
        {
            [0] = EgId.ColdRestart,
            [1] = EgId.ErroreGenerico,
            [2] = EgId.ErroreMetrologico,
            [3] = EgId.ValueOutOfRange,
            [4] = EgId.Pressure1OutOfRange,
            [5] = EgId.Pressure2OutOfRange,
            [6] = EgId.TemperaturaGasFuoriRange,
            [7] = EgId.FlowRateOutOfRange,
            [8] = EgId.AnalogueErrorEnvironmentTemperature,
            [9] = EgId.AmbientalTemperatureOutOfRange,
            [10] = EgId.AlimentazioneLivelloBatteriaInferioreA10,
            [11] = EgId.MancanzaAlimentazioneEsterna,
            [12] = EgId.MancanzaAlimentazioneEsterna,
            [13] = EgId.ErroreGenerico,
            [14] = EgId.FirmwareAggiornato,
            [15] = EgId.ResetHistoricalData,
            [16] = EgId.ResetHistoricalData,
            [17] = EgId.RegistroEventiPieno,
            [18] = EgId.RilevataManomissioneTamper,
            [19] = EgId.RilevataManomissioneTamper,
            [20] = EgId.ConnessioneLocale,
            [21] = EgId.ConfigurationChanged,
            [22] = EgId.ConfigurationChanged,
            [23] = EgId.ConfigurationChanged,
            [24] = EgId.SincroClockOK,
            [25] = EgId.MaximumCounterReached,
            [26] = EgId.ConfigurationChanged,
            [27] = EgId.FattoreConversioneGasSopraValoreSogliaMaxProgrammata,
            [28] = EgId.UpstreamPressureLine1_AlarmThresholdLow,
            [29] = EgId.UpstreamPressureLine1_AlarmThresholdHigh,
            [30] = EgId.UpstreamPressureLine1_AlarmThresholdLowLow,
            [31] = EgId.UpstreamPressureLine1_AlarmThresholdHighHigh,
            [32] = EgId.UpstreamPressureLine2_AlarmThresholdLow,
            [33] = EgId.UpstreamPressureLine2_AlarmThresholdHigh,
            [34] = EgId.UpstreamPressureLine2_AlarmThresholdLowLow,
            [35] = EgId.UpstreamPressureLine2_AlarmThresholdHighHigh,
            [36] = EgId.TemperaturaGasFuoriRange,
            [37] = EgId.FlowRateOutOfRange,
            [38] = EgId.FlowRateOutOfRange,
            [39] = EgId.HourlyConsumptionOutOfRange,
            [40] = EgId.HourlyConsumptionOutOfRange,
            [41] = EgId.HourlyConsumptionOutOfRange,
            [42] = EgId.ValueOutOfRange,
            [43] = EgId.HourlyEnergyOutOfRange,
            [44] = EgId.HourlyEnergyOutOfRange,
            [45] = EgId.HourlyEnergyOutOfRange,
            [46] = EgId.ValueOutOfRange,
            [47] = EgId.ValueOutOfRange,
            [48] = EgId.ValueOutOfRange,
            [49] = EgId.ValueOutOfRange,
            [50] = EgId.ValueOutOfRange,
            [51] = EgId.ValueOutOfRange,
            [52] = EgId.ErroreGenerico,
            [53] = EgId.ErroreGenerico,
            [54] = EgId.StartCalibration,
            [55] = EgId.CambioStatoIngressoDigitale1,
            [56] = EgId.CambioStatoIngressoDigitale2,
            [57] = EgId.CambioStatoIngressoDigitale3,
            [58] = EgId.CambioStatoIngressoDigitale4,
            [59] = EgId.CambioStatoIngressoDigitale5,
            [60] = EgId.CambioStatoIngressoDigitale6,
            [61] = EgId.CambioStatoIngressoDigitale7,
            [62] = EgId.CambioStatoIngressoDigitale8,
            [63] = EgId.FlussoInversoGas,
            [64] = EgId.CambioStatoIngressoDigitale1,
            [65] = EgId.CambioStatoIngressoDigitale2,
            [66] = EgId.CambioStatoIngressoDigitale3,
            [67] = EgId.CambioStatoIngressoDigitale4,
            [68] = EgId.CambioStatoIngressoDigitale5,
            [69] = EgId.CambioStatoIngressoDigitale6,
            [70] = EgId.CambioStatoIngressoDigitale7,
            [71] = EgId.CambioStatoIngressoDigitale8,
            [72] = EgId.ErroreGenerico,
        };

        //Non credo si facciano distinzioni su questo apparato (1 = Metrologici)
        private static readonly int EVENTS_QUEUE = (int)LogSource.metrological;

        #endregion Dizionari mappature per Egid


        #endregion Estrazione eventi dalla ZD Table


        #region Creazione delle Trace con DataRetention

        /// <summary>
        /// Gestisce i RegisteredData memorizzati nelle InternalInfo
        /// </summary>
        /// <param name="sr">IStrategyResult in cui salvare</param>
        /// <param name="useDataRetention">Flag che stabilisce se usare la DataRetention per costruire le curve. Settato a true di default</param>
        public void CollectMeasureDescriptors(IStrategyResult sr, bool useDataRetention, bool useInnerResults)
        {
            //Se non ci sono RegisteredData estratti, allora non serve fare niente
            if (!((Gm3ExtraInfo)sr.InternalInfo).MeasureDescriptorsForDataRetention.Any())
                return;

            List<MeterTrace> Traces = new List<MeterTrace>();
            OutType[] PossibleTypes = new OutType[] { OutType.Qb_h, OutType.Qm_1h, OutType.T_h, OutType.P_h };    //Ci saranno altri tipi??

            foreach (KeyValuePair<string, List<MeasureDescriptor>> Item in ((Gm3ExtraInfo)sr.InternalInfo).MeasureDescriptorsForDataRetention)
            {
                if (!useDataRetention)
                {
                    //Se chiamo con false, significa che sto cercando di estrarre una Trace singola, perchè si sono esplicitamente chiesti i dati al meter
                    //Dunque si procede ricostruendo una Trace direttamente prelevando i campioni

                    //Costruisco le traces per le misura orarie: PLUM prevede che sia il meter a specificare nel campione il tipo (se misurato o calcolato)
                    //Per questo si è costretti a raggruppare su vari tipi ed eventualmente provare a costruire una Trace
                    foreach (OutType ot in PossibleTypes)
                    {
                        List<MeasureDescriptor> SingleMeasuresList = Item.Value.Where(md => md.Grandezza == ot).OrderBy(Md => Md.Timestamp_R).ToList();
                        try
                        {
                            if (SingleMeasuresList.Any())
                                Traces.Add(BuildSingleHourlyTrace(SingleMeasuresList, ot));
                        }
                        catch (Exception e)
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} - Exception building Trace of type {ot} for SN {Item.Key}: {e}");
                        }
                    }
                }
                else
                {   //in questo caso si usa la DataRetention (di solito per i registered data spontanei mandati dal meter)
                    //Inserimento di tutti i MeasureDescriptor nel DataRetention
                    //Devo istanziare un DataRetention ad ogni ciclo, perchè la chiave (IDTLT) sarà diversa (nel caso in cui
                    //si stia usando questo codice per un add-on)
                    //DataStore = new DataRetention(Item.Key, 2, TimeZoneHelper, BuildDataTraces, SacApplication.Current.GetDataStore());
                    SetStandardDataRetention(Item.Key);
                    foreach (MeasureDescriptor Md in Item.Value)
                    {
                        DataStore.Insert(Md);
                    }

                    //Cerchiamo di estrarre una o più Trace e le aggiungiamo alla InnerStrategy
                    foreach (OutType ot in PossibleTypes)
                        Traces.AddRange(DataStore.BuildTrace(ot, false));
                }

                //Se non ci sono eccezioni (ho creato la curva -o più di una- correttamente) allora si aggiunge alla InnerResult
                //oppure alla IStrategyResult normale, dipende dai casi
                if (useInnerResults)
                    sr.InnerResultsAdapter.AddRangeInnerResultMeterTrace(Item.Key, sr.CommunicationStartTime, Traces);
                else
                    sr.Trace.AddRange(Traces);

                //Comodo in Debug, lo rimuoveri in un secondo momento
                foreach (MeterTrace trace in Traces)
                    LoggerManager.Debug($"ID {sr.IDTLT} - Stored Trace for {trace.PhysicalQuantity} with reference date {trace.ReferenceDate}");
            }
        }

        /// <summary>
        /// Costruisce una singola Trace oraria
        /// </summary>
        /// <param name="singleMeasuresList">Elenco ordinato per timestamp dei singoli campioni</param>
        /// <returns>Una MeterTrace</returns>
        /// <exception cref="ArgumentException"></exception>
        private MeterTrace BuildSingleHourlyTrace(List<MeasureDescriptor> singleMeasuresList, OutType grandezza)
        {
            if (singleMeasuresList.Count <= 23 || singleMeasuresList.Count >= 25)
            {
                throw new ArgumentException($"Number of samples is {singleMeasuresList.Count} instead of [23;25] for a single HourlyMeterTrace");
            }

            MeterTrace Trace = new MeterTrace()
            {
                Values = new double[25],
                Check = new ValidityCheck[25]
            };

            //Inizializza titti i valori a null
            for (int i = 0; i < 25; i++)
            {
                Trace.Check[i] = ValidityCheck.Null;
            }

            //Inserimento dei singoli valori nella trace
            for (int i = 0; i < singleMeasuresList.Count; i++)
            {
                Trace.Values[i] = singleMeasuresList[i].Valore;
                Trace.Check[i] = singleMeasuresList[i].Check;
            }

            //La data di riferimento è quella del primo campione della curva
            Trace.ReferenceDate = singleMeasuresList[0].Timestamp_R.Date;
            Trace.Period = 1;
            Trace.TraceReadingTime = DateTime.Now;
            Trace.PhysicalQuantity = grandezza;

            return Trace;
        }

        #endregion Creazione delle Trace con DataRetention



        #endregion Metodi di estrazione delle varie strutture


        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            throw new NotImplementedException();
        }

    }
}
