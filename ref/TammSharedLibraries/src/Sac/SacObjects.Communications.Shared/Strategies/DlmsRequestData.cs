using PersistentStore;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    /// <summary>
    /// Contenitore per la decodifica dei Comandi in messaggi (Attributi e Metodi) da spedire al dispositivo
    /// <remarks>TODO: Simone - Sarebbe opportuno spostare questa definizione in una classe base delle strategie che la utilizzano</remarks>
    /// </summary>
    public class DlmsRequestData : DlmsBaseRequestData
    {
        public DlmsRequestData(DlmsObjectId objectId)
        {
            ObjectId = objectId;
            lParamList = new List<DlmsDataParameter>();
            GoOn = false;
        }

        public DlmsRequestData(DlmsObjectId objectId, List<DlmsDataParameter> value)
        {
            ObjectId = objectId;
            lParamList = value;
            GoOn = false;
        }

        public DlmsRequestData(DlmsObjectId objectId, string value)
        {
            ObjectId = objectId;
            lParamList = new List<DlmsDataParameter>
            {
                new DlmsDataParameter(DlmsDataType.DontCare, value)
            };
            GoOn = false;
        }

        public void AddParameter(DlmsDataType dType, string valore)
        {
            lParamList.Add(new DlmsDataParameter(dType, valore));
        }

        public virtual StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            return StatoComando.Ko;
        }

        public virtual StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            return StatoComando.Ko;
        }

        private DlmsObjectId ParseObjectIdstring(string objetIdString)
        {
            string[] byteDecimalValuesAsStrings = objetIdString.Split(';', '.');

            if (byteDecimalValuesAsStrings.Length != 6)
                throw new FormatException(string.Format("Command key {0}: wrong format", objetIdString));

            ulong objectIdValue = 0;

            for (int i = 0; i < byteDecimalValuesAsStrings.Length; i++)
            {
                ulong digit = byte.Parse(byteDecimalValuesAsStrings[i]);
                objectIdValue = (objectIdValue << 8) | digit;
            }

            return (DlmsObjectId)Enum.ToObject(typeof(DlmsObjectId), objectIdValue);
        }

        public DlmsResult Result { get; protected set; }
    }

    //-----------------------------------------------------------------------------------------------------------------
    //Set degli attributi base ----------------------------------------------------------------------------------------
    public abstract class DlmsSetRequestDataBase : DlmsRequestData  //Classe astratta per supporto alla derivata di Elster
    {
        public DlmsAttributeId Attrib { get; set; }
        public DlmsSetRequestDataBase(DlmsObjectId objectId, DlmsAttributeId Attr, List<DlmsDataParameter> value)
            : base(objectId, value)
        {
            Attrib = Attr;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            //Nel caso di un solo parametro di tipo DontCare eseguo il metodo delegato per il recupero delle info sul tipo da dichiarare
            if (lParamList.Count == 1 && lParamList[0].type == DlmsDataType.DontCare)
            {
                lParamList[0].type = strategy.GetDlmsFullObjectForActualDevice(ObjectId).oProperty.GetAttributeDataType(Attrib);
            }
            Result = strategy.SendSetRequest(ObjectId, Attrib, lParamList);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout; //Serebbe meglio 'StatoComando.Pending' così da renderlo annullabile ma potrei perdere i progressi fatti nel trasferimento immagine FW
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            //Nel caso di un solo parametro di tipo DontCare eseguo il metodo delegato per il recupero delle info sul tipo da dichiarare
            if (lParamList.Count == 1 && lParamList[0].type == DlmsDataType.DontCare)
            {
                lParamList[0].type = strategy.GetDlmsFullObjectForActualDevice(ObjectId).oProperty.GetAttributeDataType(Attrib);
            }
            Result = strategy.SendSetRequest(ObjectId, Attrib, lParamList);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout; //Serebbe meglio 'StatoComando.Pending' così da renderlo annullabile ma potrei perdere i progressi fatti nel trasferimento immagine FW
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override string ToString()
        {
            return string.Format("SetRequest({0}:{1})", ObjectId, Attrib);
        }
    }
    //Set degli attributi standard ------------------------------------------------------------------------------------
    public class DlmsSetRequestData : DlmsSetRequestDataBase
    {
        public DlmsSetRequestData(DlmsObjectId objectId, DlmsAttributeId Attr, List<DlmsDataParameter> value)
            : base(objectId, Attr, value) { }
        public DlmsSetRequestData(DlmsObjectId objectId, DlmsAttributeId Attr, string value)
            : base(objectId, Attr, new List<DlmsDataParameter>())
        {
            DlmsDataType dataType = DlmsDataType.DontCare;
            lParamList.Add(new DlmsDataParameter(dataType, value));
        }
    }
    /// <summary>
    /// Nel caso il set dovesse fallire verrebbero comunque eseguiti i comandi successivi
    /// </summary>
    public class DlmsSetRequestDataNoStop : DlmsSetRequestData
    {
        public DlmsSetRequestDataNoStop(DlmsObjectId objectId, DlmsAttributeId Attr, List<DlmsDataParameter> value)
            : base(objectId, Attr, value)
        {
            GoOn = true;
        }
        public DlmsSetRequestDataNoStop(DlmsObjectId objectId, DlmsAttributeId Attr, string value)
            : base(objectId, Attr, value)
        {
            GoOn = true;
        }
    }
    //-----------------------------------------------------------------------------------------------------------------
    //Esecuzione dei metodi -------------------------------------------------------------------------------------------
    public class DlmsActionRequestData : DlmsRequestData
    {
        public DlmsMethodId Method { get; protected set; }
        public DlmsActionRequestData(DlmsObjectId objectId, DlmsMethodId Meth, List<DlmsDataParameter> value)
            : base(objectId, value)
        {
            Method = Meth;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            Result = strategy.MethodInvoke(ObjectId, Method, lParamList);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout; //Serebbe meglio 'StatoComando.Pending' così da renderlo annullabile ma potrei perdere i progressi fatti nel trasferimento immagine FW
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            Result = strategy.MethodInvoke(ObjectId, Method, lParamList).DlmsResult;
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout; //Serebbe meglio 'StatoComando.Pending' così da renderlo annullabile ma potrei perdere i progressi fatti nel trasferimento immagine FW
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override string ToString()
        {
            return string.Format("ActionRequest({0}:{1})", ObjectId, Method);
        }
    }

    //-----------------------------------------------------------------------------------------------------------------
    //Get degli attributi (per ora non viene usata) -------------------------------------------------------------------
    public class DlmsGetRequestData : DlmsRequestData
    {
        public DlmsAttributeId Attrib { get; set; }
        public DlmsGetRequestData(DlmsObjectId objectId, DlmsAttributeId Attr, List<DlmsDataParameter> value)
            : base(objectId, value)
        {
            Attrib = Attr;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            return StatoComando.Ko;
        }

        public virtual StatoComando PerformRequest(IStrategyResult sr, DlmsBaseStrategy strategy)
        {
            Result = strategy.SendGetRequest(sr, ObjectId, Attrib);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public virtual StatoComando PerformRequest(IStrategyResult sr, DlmsBaseStrategyTnv strategy)
        {
            Result = strategy.SendGetRequest(sr, ObjectId, Attrib);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override string ToString()
        {
            return string.Format("GetRequest({0}:{1})", ObjectId, Attrib);
        }

        /// <summary>
        /// Metodo equivalente alla PerformRequest, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="strategy"></param>
        /// <returns></returns>
        public virtual StatoComando PreprotectedForPerformRequest(IStrategyResult sr, DlmsBaseStrategyTnv strategy)
        {
            //TODO: Non dovrebbe ritornare sempre OK? Alla fine non si attende la risposta, quindi che senso ha?
            //Opppure farlo direttamente void
            strategy.executeResult = strategy.PreprotectedForSendGetRequest(ObjectId, Attrib);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }
    }

    //-----------------------------------------------------------------------------------------------------------------
    //Download del firmware -------------------------------------------------------------------------------------------
    public class DlmsFirmwareDownloadData : DlmsRequestData
    {
        public DlmsFirmwareDownloadData(string sFileName, string RealSize, string sSignature, DateTime ActivationDate)
            : base(DlmsObjectId.DUMMY, new List<DlmsDataParameter>())
        {
            lParamList.Add(new DlmsDataParameter(DlmsDataType.OctetString, sFileName));
            lParamList.Add(new DlmsDataParameter(DlmsDataType.OctetString, sSignature));
            lParamList.Add(new DlmsDataParameter(DlmsDataType.DateTime, SACObjects.Communications.DataManagers.Dlms_DataManager.DateTimeToCosemString(ActivationDate)));
            lParamList.Add(new DlmsDataParameter(DlmsDataType.OctetString, RealSize)); //E'la grandezza utile del firmware che va comunicata con la initiate (non sempre coincide con la grandezza del file .bin)
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            return strategy.ImageTransfer(sID, lParamList);
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            return strategy.ImageTransfer(sID, lParamList);
        }

        public override string ToString()
        {
            return $"Download firmware({lParamList[0].value}/{lParamList[1].value})";
        }
    }

    //-----------------------------------------------------------------------------------------------------------------
    //Firmware broadcast    -------------------------------------------------------------------------------------------
    public class DlmsFirmwareBroadcast : DlmsRequestData
    {
        readonly BroadcastInfoFirmware Info;
        public DlmsFirmwareBroadcast(UInt16 ChannelAccessInfo,
            uint StartTimeUnix,
            UInt16 ResolutionMs,
            UInt16 NumberOfFramesInWindow,
            UInt16 NumberOfFramesInDrift,
            UInt16 Repeat,
            UInt16 WindowsRepeatPeriod,
            UInt16[] Offsets,
            string FirmwareId,
            string Disco,
            int LoadRate,
            int LoadSize,
            int FirmwarePackets,
            int Alreadytrasferred)
            : base(DlmsObjectId.DUMMY, new List<DlmsDataParameter>())
        {
            Info = new BroadcastInfoFirmware();
            Info.ChannelAccessInfo = ChannelAccessInfo;
            Info.StartTimeUnix = StartTimeUnix;
            Info.ResolutionMs = ResolutionMs;
            Info.NumberOfFramesInWindow = NumberOfFramesInWindow;
            Info.NumberOfFramesInDrift = NumberOfFramesInDrift;
            Info.Repeat = Repeat;
            Info.Offsets = Offsets;
            Info.LoadRate = LoadRate;
            Info.LoadSize = LoadSize;
            Info.Total_Frames = FirmwarePackets;
            Info.Delivered_Frames = Alreadytrasferred;
            Info.FirmwareId = FirmwareId;
            Info.Disco = Disco;
            Info.TimeBeetweenRepeat = WindowsRepeatPeriod;
        }

        public DlmsFirmwareBroadcast(BroadcastInfoFirmware info) : base(DlmsObjectId.DUMMY, new List<DlmsDataParameter>())
        {
            this.Info = info;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            return ((NMS_UNITSpp3_Strategy)strategy).LoadTransfer(Info);
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            return ((NmsUniTspp3StrategyTnv)strategy).LoadTransfer(Info);
        }

        public override string ToString()
        {
            return string.Format("Download firmware({0}/{1})", Info.Delivered_Frames, Info.Total_Frames);
        }
    }

    //-----------------------------------------------------------------------------------------------------------------
    //Special Request   -----------------------------------------------------------------------------------------------
    public class DlmsEventGetRequest : DlmsGetRequestData
    {
        readonly DlmsObjectId SelectorId;
        readonly UInt16 BeginFrom;
        readonly UInt16 EndTo;

        public DlmsEventGetRequest(DlmsObjectId ObjectId, DlmsAttributeId Attr, DlmsObjectId SelectorId, UInt16 BeginFrom, UInt16 EndTo)
            : base(ObjectId, Attr, new List<DlmsDataParameter>())
        {
            this.SelectorId = SelectorId;
            this.BeginFrom = BeginFrom;
            this.EndTo = EndTo;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategy strategy)
        {
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(string sID, DlmsBaseStrategyTnv strategy)
        {
            return StatoComando.Ko;
        }

        /// <summary>
        /// Metodo equivalente alla PerformRequest, ma usato per i preprotetti perchè non aspetta la risposta.
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="strategy"></param>
        /// <returns></returns>
        public override StatoComando PreprotectedForPerformRequest(IStrategyResult sr, DlmsBaseStrategyTnv strategy)
        {
            //TODO: Non dovrebbe ritornare sempre OK? Alla fine non si attende la risposta, quindi che senso ha?
            //Opppure farlo direttamente void
            strategy.executeResult = strategy.PreprotectedForRangedSelectiveAccess(ObjectId, SelectorId, Attrib, BeginFrom, EndTo);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(IStrategyResult sr, DlmsBaseStrategy strategy)
        {
            Result = strategy.SendEventsGetRequest(sr, ObjectId, Attrib, SelectorId, BeginFrom, EndTo);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }

        public override StatoComando PerformRequest(IStrategyResult sr, DlmsBaseStrategyTnv strategy)
        {
            Result = strategy.SendEventsGetRequest(sr, ObjectId, Attrib, SelectorId, BeginFrom, EndTo);
            if (strategy.executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                return StatoComando.Timeout;
            if (Result == DlmsResult.Success)
                return StatoComando.Ok;
            return StatoComando.Ko;
        }


        public override string ToString()
        {
            return $"Read events {BeginFrom}-{EndTo} from {ObjectId}";
        }
    }

}
