using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.DataManagers.GM3;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;
using static SACObjects.Communications.Protocols.Gm3Protocol;

namespace SACObjects.Communications.Protocols
{
    public class Gm3Protocol : BaseProtocol, IPacketIdentifier
    {
        protected LowerLayer lowerLayer;

        private DpTableIndex dpTableIndex;

        protected HeaderInfo currHeaderInfo;
        private List<byte[]> currGm3Frames;
        private byte[] LocalGm3Address = new byte[] { 0x00, 0x00 };
        private byte[] RemoteGm3Address = new byte[] { 0x00, 0x01 };

        public PlumDeviceType PlumDeviceType = PlumDeviceType.unknown;

        /// <summary>
        /// True nei seguanti casi:
        /// -) L'header è del tipo EwebTel
        /// -) L'header è Http e siamo su connessione TCP
        /// </summary>
        public bool NeedAckForAsync { get { return ((lowerLayer is HttpLowerLayer h && h.TransportProtocol == TransportProtocol.TCP) || currHeaderInfo.HeaderType == Gm3HeaderType.Ewebtel); } }

        public bool ProcessReceivedPacket(byte[] packet)
        {
            lowerLayer.ProcessReceivedPacket(packet);

            if (currHeaderInfo == null || currHeaderInfo.HeaderType != Gm3HeaderType.NoHeader)
                currHeaderInfo = lowerLayer.GetReceivedHeaderInfo();

            if (currHeaderInfo == null)
                return false;

            //Prendo il PlumDeviceType che servirà per decidere la tabella
            if (currHeaderInfo.plumDeviceType != PlumDeviceType.unknown)
            {
                PlumDeviceType = currHeaderInfo.plumDeviceType;
                dpTableIndex = GetDpTableIndexFromDevType();
            }

            //Prendo il Remote Address per l'invio dei pacchetti
            currGm3Frames = ExtractGm3FramesFromPacket(packet);
            if (currGm3Frames.Count > 0)
                Array.Copy(currGm3Frames[0], 5, RemoteGm3Address, 0, 2);

            return true;
        }

        private DpTableIndex GetDpTableIndexFromDevType()
        {
            switch (PlumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    return new MacR6IoTDpTableIndex();

                case PlumDeviceType.MacR6_Z0:
                    return new MacR6Z0DpTableIndex();

                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    return new MacBat5_3653_DpTableIndex();
            }
            return null;
        }

        public Gm3Protocol(IBaseDevice device) : base(device)
        {
            protoc = Protocolli.GM3;
            cmod = StrategyMode.NBIoT;
        }


        private bool CreateLowerLayerAndCheckIfFormallyCorrect(byte[] packet)
        {
            TransportProtocol TransportProtocol = this.GetType() == typeof(Gm3TcpProtocol) ? TransportProtocol.TCP : TransportProtocol.UDP;
            lowerLayer = new HttpLowerLayer(TransportProtocol);
            if (lowerLayer.IsFormallyCorrect(packet))
                return true;

            lowerLayer = new EwebtelLowerLayer();
            if (lowerLayer.IsFormallyCorrect(packet))
                return true;

            lowerLayer = new NoLowerLayer();
            if (lowerLayer.IsFormallyCorrect(packet))
                return true;

            lowerLayer = null;
            return false;
        }

        public enum TransportProtocol
        {
            TCP,
            UDP,
        }

        private List<byte[]> ExtractGm3Frames(byte[] bytes)
        {
            if ((bytes[0] != 0x68) || (bytes[bytes.Length - 1] != 0x16))
                return null;

            List<byte[]> frames = new List<byte[]>();


            int index = 0;
            int startIndex = 0;
            while (startIndex < bytes.Length)
            {
                ushort usLength;
                index = startIndex + 1;
                if (!ValueExtractionHelper.EstraiValoreLe(bytes, ref index, out usLength))
                {
                    LoggerManager.Warn("Error in extracting GM3 frames from payload");
                    break;
                }

                ushort frameLength = (ushort)(usLength + 6);// i 6 sono: STX, L0, L1, CRC0, CRC1, ETX

                byte[] frame = new byte[frameLength];

                Array.Copy(bytes, startIndex, frame, 0, frameLength);
                if ((frame[0] != 0x68) || (frame[frame.Length - 1] != 0x16))
                {
                    LoggerManager.Warn("Error in extracting GM3 frames from payload");
                    break;
                }

                frames.Add(frame);
                startIndex += frameLength;
            }

            return frames;
        }


        #region Implementazione della IPacketIdentifier

        public NewSessionManagement CanStartNewSession(byte[] packet)
        {
            byte[] gm3Payload = lowerLayer.ExtractGm3Payload(packet);

            //Devo lasciare passare pacchetti composti dal solo header
            if (gm3Payload.Length == 0)
                return NewSessionManagement.DoNotStartNewSession;

            List<byte[]> gm3Frames = ExtractGm3Frames(gm3Payload);

            //Nel caso di NoHeader posso aprire la sessione solo con il pacchetto di identification
            //e devo restituire StartNewSession. Apertura forzata della sessione, perchè nel caso
            //NoHeader non è arrivato nessun pacchetto che sia in grado di fare l'identificazione e
            //quindi di far aprire la sessione.
            if (lowerLayer is NoLowerLayer)
            {
                if (gm3Frames.Any(gm3 => GetGm3MessageType(gm3) == Gm3MessageType.IdentificationAnswer))
                {
                    LoggerManager.Info($"ID {RemoteAddress} - Received Identification packet in a session with no header: forcing opening of a new session");
                    return NewSessionManagement.StartNewSession;
                }
                return NewSessionManagement.DoNotStartNewSession;
            }


            //Qui ci sono due pacchetti che potrebbero iniziale la sessione, ma uno dei due potrebbe
            //arrivare anche a sessione già iniziata, anzi, se richiedo il formato della DP table
            //durante una comunicazione ambedue i pacchetti potrebbero arrivare anche durante la 
            //sessione aperta. Se il pacchetto ricevuto è uno di questi due restituisco
            //NewSessionManagement.StartNewSessionIfNotPresent che indica al DataDistributor di aprire iuna nuova sessione
            //solo se non ce ne è una già aperta. Se ce ne fosse una già aperta invia il pacchetto alla sessione i corso.
            Gm3MessageType gm3MessageType = GetGm3MessageType(gm3Frames[0]);
            if ((gm3MessageType == Gm3MessageType.DpTableStructAnswer) || (gm3MessageType == Gm3MessageType.CurrentValuesAnswer))
                return NewSessionManagement.StartNewSessionIfNotPresent;
            return NewSessionManagement.DoNotStartNewSession;
        }

        public string GetPacketIdtlt(byte[] packet)
        {
            return lowerLayer.GetPacketIdtlt(packet);
        }

        public bool IsFormallyCorrect(byte[] packet)
        {
            if (!CreateLowerLayerAndCheckIfFormallyCorrect(packet))
                return false;

            //Qui il lowerLayer è già stato creato e non è null
            byte[] gm3Payload = lowerLayer.ExtractGm3Payload(packet);

            //Nel caso di Ewebtel, (ma credo anche nel caso di header HTTP) potrebbe arrivare un frame con un paylod GM3 vuoto.
            //Dobbiamo lasciarlo passare perchè arriva dopo il pacchetto cosiddetto di identification.
            if (gm3Payload.Length == 0)
                return true;

            List<byte[]> gm3Frames = ExtractGm3Frames(gm3Payload);
            if (gm3Frames == null)
                return false;

            //Supponiamo che in un solo pacchetto HTTP o EwebTel che sia ci siano più di un frame GM3.
            //Bisogna ritornare true se almeno uno è corretto, altrimenti lo scartiamo anche se è corretto.
            //A maggior ragione se n-1 sono corretti e uno soltanto è errato: non possiamo scartali tutti
            return gm3Frames.Any(g => IsGm3FormallyCorrect(g));
        }

        /// <summary>
        /// Controlla la sintassi del Gm3
        /// </summary>
        /// <param name="gm3Frame">Frame gm3 da controllare</param>
        /// <returns>True se il pacchetto inizia con 0x68 e finice con 0x16</returns>
        protected bool IsGm3FormallyCorrect(byte[] gm3Frame)
        {
            //Aggiungere un controllo che la lunghezza sia uguale a quella indicata ne pacchetto

            //Questo controllo viene già eseguito nella ExtractGm3Frames
            return ((gm3Frame[0] == 0x68) && (gm3Frame[gm3Frame.Length - 1] == 0x16));
        }

        #endregion Implementazione della IPacketIdentifier


        #region Implementazione dei metodi astratti di BaseProtocol

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        #endregion Implementazione dei metodi astratti di BaseProtocol


        #region Metodi di ausilio per la strategia

        public HeaderInfo ParseHeader(byte[] receivedPacket)
        {
            return lowerLayer.ParseHeader(receivedPacket);
        }

        public HeaderInfo GetReceivedHeaderInfo()
        {
            return currHeaderInfo;
        }

        public List<byte[]> ExtractGm3FramesFromPacket(byte[] receivedPacket)
        {
            byte[] gm3Payload = lowerLayer.ExtractGm3Payload(receivedPacket);

            if (gm3Payload.Length == 0)
                return new List<byte[]>();

            return ExtractGm3Frames(gm3Payload);
        }

        public bool CheckGm3Crc(byte[] gm3Frame)
        {
            byte[] CrcCalculated = Gm3CrcCalculate(gm3Frame);
            byte[] CrcReceived = gm3Frame.Skip(gm3Frame.Length - 3).Take(2).ToArray();
            bool crcOk = Enumerable.SequenceEqual(CrcCalculated, CrcReceived);

            if (!crcOk)
            {
                LoggerManager.Warn($"CRC error: Received: 0x{StringByteHelper.ByteArrayToString(CrcReceived)}, Expected: 0x{StringByteHelper.ByteArrayToString(CrcCalculated)}");
            }
            return crcOk;
        }

        public static byte[] Gm3CrcCalculate(byte[] gm3Frame)
        {
            UInt16 crc = CRC16_CCITT_MSB.Crc.Calculate(gm3Frame, 1, gm3Frame.Length - 4);

            byte[] crcBytes = BitConverter.GetBytes(crc);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(crcBytes); //Il CRC è in formato big-endian, quindi devo invertire i byte

            return crcBytes;
        }

        #endregion Metodi di ausilio per la strategia


        #region Metodi di costruzione dei pacchetti

        public byte[] BuildAsyncPhaseAckPacket()
        {
            return lowerLayer.CreateAsynkPhaseAckPacket();
        }

        public byte[] BuildPacket(Gm3MessageType messageType, byte[] data)
        {
            byte[] gm3Frame = CreateGm3Frame(messageType, data);
            return lowerLayer.CreateLowerLayerFrame(gm3Frame);
        }

        public byte[] BuildSetClockPacket(DateTime dt)
        {
            //////323032342E30362E30372030383A31393A313120467269
            //////2024.06.07 08:19:11 Fri
            //////yyyy.MM.dd HH:mm:ss ddd
            ////String dtString = dt.ToString("yyyy.MM.dd HH:mm:ss ddd", CultureInfo.GetCultureInfo("en-US"));
            ////byte[] dateBa = Encoding.UTF8.GetBytes(dtString);

            ////int index = dpTableIndex.GetTableIndexFor(Gm3ObjectId.DateTime);

            byte[] dateBa = new byte[6];
            dateBa[0] = (byte)dt.Second;
            dateBa[1] = (byte)dt.Minute;
            dateBa[2] = (byte)dt.Hour;
            dateBa[3] = (byte)dt.Day;
            dateBa[4] = (byte)dt.Month;
            dateBa[5] = (byte)(dt.Year - 2000);

            return BuildPacket(Gm3MessageType.ClockModificationOrder, dateBa);
        }

        public byte[] BuildAuthRequiredPacket(string userId, string password)
        {
            //Creo una lista di bytes con la stringa contenente lo username
            List<byte> bytesList = new List<byte>(Encoding.UTF8.GetBytes(userId));

            //Aggiungo il terminatore
            bytesList.Add(0x00);

            //Aggiungo la password
            bytesList.AddRange(Encoding.UTF8.GetBytes(password));

            //Aggiungo il terminatore
            bytesList.Add(0x00);

            //Creo l'array di bytes
            byte[] pwdBa = bytesList.ToArray();


            return BuildPacket(Gm3MessageType.AutorizationRequest, pwdBa);
        }

        ////public byte[] BuildSetIpAddressPacket(string ipAddress, string port, string user, string password)
        ////{
        ////    //Mi creo l'array di bytes
        ////    string ipAndPort = $"{ipAddress};{port}";
        ////    byte[] ipandPortBa = Encoding.UTF8.GetBytes(ipAddress);

        ////    //Cerco l'indice nella tabella DP pe la variabile che contiene l'indirizzo IP e la porta
        ////    ushort indexInDpTable = (ushort)dpTableIndex.GetTableIndexFor(Gm3ObjectId.SacReference);

        ////    //Creo il ParameterDescriptor
        ////    ParameterDescriptor pd = new ParameterDescriptor(indexInDpTable, ipandPortBa);

        ////    //Creo il BlockDescriptor ed aggiungo il packet descriptor
        ////    BlockDescriptor bd = new BlockDescriptor();
        ////    bd.Add(pd);

        ////    //Creo il DataFieldDescriptor
        ////    DataFieldDescriptor dfd = new DataFieldDescriptor(0, user, password, new BlockDescriptor[] { bd });

        ////    //Serializzo per ottenere l'array di bytes
        ////    byte[] parametersBa = dfd.ToByteArray();


        ////    return BuildPacket(Gm3MessageType.ParametersChangeRequest, parametersBa);
        ////}

        public byte[] BuildChangeParametersPacket(BlockDescriptor[] blocks, string userId, string password, int transactionNumber)
        {
            DataFieldDescriptor dfd = new DataFieldDescriptor((ushort)transactionNumber, userId, password, blocks);

            //Serializzo per ottenere l'array di bytes
            byte[] parametersBa = dfd.ToByteArray();

            return BuildPacket(Gm3MessageType.ParametersChangeRequest, parametersBa);
        }

        public byte[] BuildEndOfSessionPacket()
        {
            return lowerLayer.CreateEndOfSessionPacket();
        }

        #region Metodo di creazione del frame

        private byte[] CreateGm3Frame(Gm3MessageType messageType, byte[] data)
        {
            //68 Length DestAddress, SouceAddress, function, data, CRC, 16
            //Il pacchetto è lungo 11 bytes più di data

            ushort Length = (ushort)(data.Length + 5); //Dati + function + i due indirizzi
            byte[] lengthBa = BitConverter.GetBytes(Length);

            byte[] gm3Frame = new byte[data.Length + 11];
            gm3Frame[0] = 0x68;
            int index = 1;
            Array.Copy(lengthBa, 0, gm3Frame, index, lengthBa.Length);
            index += lengthBa.Length;

            Array.Copy(RemoteGm3Address, 0, gm3Frame, index, RemoteGm3Address.Length);
            index += RemoteGm3Address.Length;

            Array.Copy(LocalGm3Address, 0, gm3Frame, index, LocalGm3Address.Length);
            index += LocalGm3Address.Length;

            gm3Frame[index++] = (byte)messageType;

            Array.Copy(data, 0, gm3Frame, index, data.Length);
            index += data.Length;

            //Calcolo il CRC del pacchetto così composto
            byte[] crc = Gm3CrcCalculate(gm3Frame);
            Array.Copy(crc, 0, gm3Frame, index, crc.Length);
            //index += crc.Length;

            gm3Frame[gm3Frame.Length - 1] = 0x16;

            return gm3Frame;
        }


        /// <summary>
        /// Crea un pacchetto per richiesta dell'indice del campione ad una Data/ora precisa
        /// </summary>
        /// <param name="firstDay">Timestamp della richiesta</param>
        /// <returns>I byte da spedire</returns>
        internal byte[] BuildLookForRegisteredDataPacket(DateTime firstDay)
        {
            byte[] Date = GetBytesForDateTime(firstDay);
            return BuildPacket(Gm3MessageType.RegisteredDataQuery, Date);
        }

        /// <summary>
        /// Ritorna una data codificata in un byte array, secondo specifica, fino al minuto
        /// </summary>
        /// <param name="firstDay">Data da codificare</param>
        /// <returns>I bytes della codifica</returns>
        private byte[] GetBytesForDateTime(DateTime firstDay)
        {
            byte[] DateTimeArray = new byte[5];
            DateTimeArray[0] = (byte)firstDay.Minute;
            DateTimeArray[1] = (byte)firstDay.Hour;
            DateTimeArray[2] = (byte)firstDay.Day;
            DateTimeArray[3] = (byte)firstDay.Month;
            DateTimeArray[4] = (byte)(firstDay.Year - 2000);

            return DateTimeArray;
        }

        /// <summary>
        /// Costruisce un pacchetto di richiesta di dati
        /// </summary>
        /// <param name="gm3Object">Oggetto da richiedere</param>
        /// <param name="sampleIndex">Indice di partenza dei campioni da richiedere</param>
        /// <param name="numOfSamples">Numero di campioni da richiedere</param>
        /// <returns>Il pacchetto da inviare al dispositivo</returns>
        internal byte[] BuildRequestRegisteredDataPacket(Gm3ObjectId gm3Object, uint sampleIndex, byte numOfSamples)
        {
            //Numero di sample da inviare (su 1 byte); Indice degli oggetti da inviare (su 2 byte); Indice del campione di partenza (su 4 byte)
            byte[] Selector = new byte[7];

            ushort DptableIndex = (ushort)dpTableIndex.GetTableIndexFor(gm3Object);
            byte[] DpTableIndexArr = BitConverter.GetBytes(DptableIndex);
            byte[] SampleIndexArr = BitConverter.GetBytes(sampleIndex);

            //Adesso si copiano i valoi nel byte[] che comporrà il pacchetto
            Selector[0] = numOfSamples;
            Array.Copy(DpTableIndexArr, 0, Selector, 1, 2);
            Array.Copy(SampleIndexArr, 0, Selector, 3, 4);

            return BuildPacket(Gm3MessageType.RegisteredDataNextQuery, Selector);
        }

        /// <summary>
        /// Costruisce un pacchetto di richiesta eventi
        /// </summary>
        /// <param name="startEventIndex">Indice da cui far partire la richiesta</param>
        /// <param name="howMany">Quantità di eventi da richiedere</param>
        /// <returns>Il pacchetto da inviare al dispositivo</returns>
        internal byte[] BuildEventRequestPacket(uint startEventIndex, byte howMany)
        {
            //Numero di eventi da inviare (su 1 byte), inidice statico di partenza (su 4 byte)
            byte[] Selector = new byte[6];

            byte[] StartEventIndexArr = BitConverter.GetBytes(startEventIndex);

            Selector[0] = howMany;
            Array.Copy(StartEventIndexArr, 0, Selector, 1, 4);

            return BuildPacket(Gm3MessageType.CurrentEventsRequest, Selector);
        }

        /// <summary>
        /// Costruisce un pacchetto per la richiesta della struttura di una delle tabelle tra DP e ZD
        /// </summary>
        /// <param name="quantity">Quantità di righe da chiedere (max 255)</param>
        /// <param name="startIndex">Indice di partenza da richiedere</param>
        /// <param name="reqTableStruct">Tabella di cui richiedere la struttura</param>
        /// <returns>Il pacchetto da inviare al dispositivo</returns>
        internal byte[] BuildRequestForTableStructPacket(byte quantity, ushort startIndex, Gm3MessageType reqTableStruct)
        {
            byte[] Selector = new byte[3];
            Selector[0] = quantity;
            byte[] Bytes = BitConverter.GetBytes(startIndex);
            Array.Copy(Bytes, 0, Selector, 1, Bytes.Length);
            return BuildPacket(reqTableStruct, Selector);
        }

        /// <summary>
        /// Invia una richiesta di ulteriori dati (0xE5)
        /// </summary>
        /// <returns>Il pacchetto da inviare al dispositivo</returns>
        internal byte[] BuildRequestForIter()
        {
            return BuildPacket(Gm3MessageType.ModificationAccepted, new byte[0] { });
        }

        //internal byte[] BuildRequestForZDTableStructPacket(byte quantity, ushort startIndex)
        //{
        //    byte[] Selector = new byte[3];
        //    Selector[0] = quantity;
        //    byte[] Bytes = BitConverter.GetBytes(startIndex);
        //    Array.Copy(Bytes, 0, Selector, 1, Bytes.Length);
        //    return BuildPacket(Gm3MessageType.ZdTableStructQuery, Selector);
        //}

        #endregion Metodo di creazione del frame

        #endregion Metodi di costruzione dei pacchetti

    }

    public abstract class LowerLayer
    {
        protected LowerLayer()
        {
        }

        /// <summary>
        /// Definisce se un frame è formalmente corretto secondo il protocollo e il suo header
        /// </summary>
        /// <param name="packet">Datagram ricevuto</param>
        /// <returns>True se è corretto</returns>
        public abstract bool IsFormallyCorrect(byte[] packet);

        /// <summary>
        /// Estrae da un datagramma la porzione di Gm3 contenuta, ripulendolo dall'header
        /// </summary>
        /// <param name="packet">Datagram ricevuto</param>
        /// <returns>I byte che compongono l'informazione GM3</returns>
        public abstract byte[] ExtractGm3Payload(byte[] packet);

        public abstract string GetPacketIdtlt(byte[] packet);

        public abstract void ProcessReceivedPacket(byte[] packet);

        public abstract HeaderInfo ParseHeader(byte[] packet);

        public abstract HeaderInfo GetReceivedHeaderInfo();

        public abstract byte[] CreateAsynkPhaseAckPacket();

        public abstract byte[] CreateEndOfSessionPacket();

        public abstract byte[] CreateLowerLayerFrame(byte[] packet);

        #region Per il TCP

        protected readonly IBaseDevice device;

        protected LowerLayer(IBaseDevice device)
        {
            this.device = device;
        }


        public virtual int ReceivePacket(out byte[] packet, int timeOut)
        {
            int expectedLen = 4;
            packet = new byte[0];
            //Dovrebbe essere null
            //packet = null;
            int nRx = device.Receive(out byte[] fourBytes, expectedLen, timeOut);
            if (nRx < 0)
            {
                return nRx;
            }

            if (nRx != expectedLen)
            {
                return -2;
            }

            return CompletePacketReception(fourBytes, out packet, timeOut);
        }

        public abstract int CompletePacketReception(byte[] fourBytes, out byte[] packet, int timeOut);

        #endregion  Per il TCP
    }

    public class HeaderInfo
    {
        public string SerialNumber { get; set; }
        public Gm3HeaderType headerType { get; set; } = Gm3HeaderType.Unknown;
        public PlumDeviceType plumDeviceType { get; set; } = PlumDeviceType.unknown;

        public static PlumDeviceType GetDeviceTypeFromString(string devType)
        {
            switch (devType)
            {
                case "MacR6-IoT":
                    return PlumDeviceType.MacR6_IoT;

                case "MacR6-Z0":
                    return PlumDeviceType.MacR6_Z0;

                case "MacBAT5":
                case "MacBAT 5":
                    return PlumDeviceType.MacBat5;
            }
            return PlumDeviceType.unknown;
        }

        public Gm3HeaderType HeaderType
        {
            get { return headerType; }
            set
            {
                if (value != Gm3HeaderType.Unknown)
                    headerType = value;
            }
        }

        public override string ToString()
        {
            return $"Gm3HeaderType:{headerType} SerialNumber:{SerialNumber} DeviceType:{plumDeviceType}";
        }
    }

    public enum Gm3HeaderType
    {
        Unknown = 0,
        Http = 1,
        Ewebtel = 2,
        NoHeader = 3,
    }

    #region Classi per scrittura di parametri

    public class ParameterDescriptor
    {
        public readonly ushort IndexInTable;
        public readonly byte[] Value;

        public ParameterDescriptor(ushort indexInTable, byte[] value)
        {
            IndexInTable = indexInTable;
            Value = value;
        }

        public byte[] ToByteArray()
        {
            //Forse è meglio fare una copia? 
            return Value;
        }
    }

    public class BlockDescriptor
    {
        private List<ParameterDescriptor> Parameters;

        public ushort IndexOfFirstParameter
        {
            get
            {
                if (Parameters?.Count == 0)
                    return ushort.MaxValue;
                return Parameters.Min(p => p.IndexInTable);
            }
        }

        public byte NumbOfParameter
        {
            get
            {
                if (Parameters is null || Parameters.Count == 0)
                    return byte.MaxValue;
                return (byte)Parameters.Count;
            }
        }


        public BlockDescriptor(List<ParameterDescriptor> parameters)
        {
            Parameters = parameters;
        }

        public BlockDescriptor()
        {
            Parameters = new List<ParameterDescriptor>();
        }

        public void Add(ParameterDescriptor pd)
        {
            Parameters.Add(pd);
        }

        public byte[] ToByteArray()
        {
            ParameterDescriptor[] tmp = Parameters.OrderBy(p => p.IndexInTable).ToArray();
            MemoryStream ms = new MemoryStream();

            //Aggiungo il numero di parametri nel blocco
            ms.WriteByte((byte)Parameters.Count);

            //Aggiungo l'indice del primo parametro del blocco
            //prendo tmp[0] perchè sono ordinati per index
            byte[] indexBa = BitConverter.GetBytes(tmp[0].IndexInTable);
            ms.Write(indexBa, 0, indexBa.Length);

            //Aggiungo i blocchi
            foreach (ParameterDescriptor pd in tmp)
            {
                byte[] pdBa = pd.ToByteArray();
                ms.Write(pdBa, 0, pdBa.Length);
            }

            return ms.ToArray();
        }
    }

    public static class ParametersSplitter
    {
        public static BlockDescriptor[] SplitParameters(ParameterDescriptor[] parameters)
        {
            if (parameters?.Length == 0)
                return new BlockDescriptor[0];

            ParameterDescriptor[] tmp = parameters.OrderBy(p => p.IndexInTable).ToArray();

            List<BlockDescriptor> BlockDescList = new List<BlockDescriptor>();
            BlockDescriptor bd = new BlockDescriptor();
            BlockDescList.Add(bd);
            bd.Add(tmp[0]);

            for (int i = 1; i < tmp.Length; i++)
            {
                if (tmp[i].IndexInTable != tmp[i - 1].IndexInTable + 1)
                {
                    bd = new BlockDescriptor();
                    BlockDescList.Add(bd);
                }
                bd.Add(tmp[i]);
            }

            return BlockDescList.OrderBy(bdi => bdi.IndexOfFirstParameter).ToArray();
        }
    }

    public class DataFieldDescriptor
    {
        public readonly ushort TransactionNumber;
        public readonly string UserIdentifier;
        public readonly string Password;
        public readonly BlockDescriptor[] Blocks;

        public DataFieldDescriptor(ushort transactionNumber, string userIdentifier, string password, BlockDescriptor[] blocks)
        {
            TransactionNumber = transactionNumber;
            UserIdentifier = userIdentifier;
            Password = password;
            Blocks = blocks;
        }

        /// <summary>
        /// Produce l'array di bytes da inserire nel pacchetto leggendo i dati memorizzati nel DataFieldDescriptor
        /// </summary>
        /// <returns></returns>
        public byte[] ToByteArray()
        {
            MemoryStream ms = new MemoryStream();

            //Aggiungo le informazione generali
            AddDataFieldInfo(ms);

            AddParameterBlocks(ms);

            return ms.ToArray();
        }

        private void AddDataFieldInfo(MemoryStream ms)
        {
            //////Inizio con la funzione di modifica parametro
            ////ms.WriteByte((byte)Gm3MessageType.ParametersChangeRequest);

            //TransactionNumber
            byte[] tnBa = BitConverter.GetBytes(TransactionNumber);
            ms.Write(tnBa, 0, tnBa.Length);

            //User identifier
            byte[] uiBa = Encoding.UTF8.GetBytes(UserIdentifier);
            ms.Write(uiBa, 0, uiBa.Length);

            //Terminatore dello user identifier
            ms.WriteByte(0x00);

            //Aggiungo la password
            byte[] pwdBa = Encoding.UTF8.GetBytes(Password);
            ms.Write(pwdBa, 0, pwdBa.Length);

            //Terminatore della password
            ms.WriteByte(0x00);
        }

        private void AddParameterBlocks(MemoryStream ms)
        {
            //Aggiungo il numero di blocchi
            ms.WriteByte((byte)Blocks.Length);

            byte[] bdBa;
            foreach (BlockDescriptor bd in Blocks)
            {
                bdBa = bd.ToByteArray();
                ms.Write(bdBa, 0, bdBa.Length);
            }
        }
    }

    #endregion Classi per scrittura di parametri


    #region Http Header 

    public class HttpLowerLayer : LowerLayer
    {
        private HttpHeaderInfo ReceivedHeaderInfo;

        //GET e PUT hanno lo spazio perchè devono essere cofrontate con i primi quattro bytes del pacchetto ricevuto
        private static string[] httpRequests = new string[] { "GET ", "POST", "PUT ", "HEAD", "DELETE", "PATCH", "OPTIONS", "CONNECT", "TRACE", };

        /// <summary>
        /// Identifica il protocollo di trasporto. Al lower layer serve per capire come costruire i pacchetti.
        /// In caso di HTTP su TCP deve incapsulare nell'header le ripsoste 200 OK. In caso di HTTP su UDP, allora deve mandare solo il GM3
        /// </summary>
        internal TransportProtocol TransportProtocol;

        #region Implementazione dei metodi della classe astratta

        public HttpLowerLayer() : base()
        {
        }

        public static bool IsPacketWithHttpHeader(byte[] fourBytes)
        {
            return httpRequests.Any(s => s.Substring(0, 4) == Encoding.UTF8.GetString(fourBytes).ToUpper());
        }

        public override bool IsFormallyCorrect(byte[] packet)
        {
            //Verifico che il pacchetto inizi per "POST" (504F5354)
            //Il post termina con la sequenza 0D0A0D0A
            //Subito dopo la sequenza 0D0A0D0A inizia il pacchetto GM3 quindi ho 0x68
            //Il frame può contenere più di un messaggio GM3 ma di sicuto termina con 0x16
            byte[] pattern = new byte[] { 0x50, 0x4F, 0x53, 0x54 };
            if (ByteArrayHelper.FirstIndexOf(packet, pattern) != 0)
                return false;

            pattern = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };
            int index = ByteArrayHelper.FirstIndexOf(packet, pattern);
            if (index == -1)
                return false;

            return true;
        }

        public override byte[] ExtractGm3Payload(byte[] packet)
        {
            byte[] pattern = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };
            int index = ByteArrayHelper.FirstIndexOf(packet, pattern);
            if (index == -1)
                return null;

            return packet.Skip(index + pattern.Length).ToArray();
        }

        public override string GetPacketIdtlt(byte[] packet)
        {
            HttpHeaderInfo httpHeaderInfo = (HttpHeaderInfo)ParseHeader(packet);
            if (httpHeaderInfo == null)
                return null;

            return httpHeaderInfo.SerialNumber;
        }

        /// <summary>
        /// Questo metodo serve a fare in modo che il loweweLayer abbia la headerInfo dell'ultimo pacchetto ricevuto.
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public override void ProcessReceivedPacket(byte[] packet)
        {
            ReceivedHeaderInfo = (HttpHeaderInfo)ParseHeader(packet);
        }


        //private HttpHeaderInfo ParseHeader(byte[] packet)
        public override HeaderInfo ParseHeader(byte[] packet)
        {
            string headerString = HttpHeaderToString(packet);
            if (string.IsNullOrEmpty(headerString))
                return null;

            return ParseHeader(headerString);
        }

        public override HeaderInfo GetReceivedHeaderInfo()
        {
            return ReceivedHeaderInfo;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public override byte[] CreateLowerLayerFrame(byte[] packet)
        {
            //Nel caso di Header Http non è necessario inserire alcun header nei pacchetti in uscita.
            return packet;
        }

        #region Per il TCP

        public HttpLowerLayer(IBaseDevice device) : base(device)
        {
        }

        public HttpLowerLayer(TransportProtocol transportProtocol)
        {
            TransportProtocol = transportProtocol;
        }

        public override int CompletePacketReception(byte[] fourBytes, out byte[] packet, int timeOut)
        {
            packet = new byte[0];
            byte[] pattern = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };

            //Ricevo tutto l'header
            int ReceivedBytes = ((ISocketDevice)device).ReceiveByteArrayDelimiter(out byte[] remainingHeader, new byte[0], pattern, timeOut);
            if (ReceivedBytes < 0)
            {
                return ReceivedBytes;
            }

            //Una volta ricevuto l'header, posso trasformarlo in stringa e capire quanto è lungo il GM3 che segue questo header
            byte[] CompleteHeader = new byte[remainingHeader.Length + 4];
            Array.Copy(fourBytes, 0, CompleteHeader, 0, 4);
            Array.Copy(remainingHeader, 0, CompleteHeader, 4, remainingHeader.Length);

            string headerString = Encoding.ASCII.GetString(CompleteHeader);
            string[] HeaderStringSeparated = headerString.Split(new string[] { "Length: ", new string(new char[] { '\r', '\n', '\r', '\n' }) }, StringSplitOptions.RemoveEmptyEntries);
            bool GetLength = int.TryParse(HeaderStringSeparated.Last(), out int Gm3Length);

            ReceivedBytes = device.Receive(out byte[] Gm3Bytes, Gm3Length, timeOut);
            if (ReceivedBytes < 0)
            {
                return ReceivedBytes;
            }

            if (ReceivedBytes != Gm3Length)
            {
                return -2;
            }

            MemoryStream ms = new MemoryStream();
            ms.Write(fourBytes, 0, fourBytes.Length);
            ms.Write(remainingHeader, 0, remainingHeader.Length);
            ms.Write(Gm3Bytes, 0, ReceivedBytes);


            packet = ms.ToArray();

            LoggerManager.Info($"ID {device.sHeaderLog} - Received {packet.Length} bytes packet {LogHelper.HexFormat(packet)}");
            return packet.Length;
        }

        #endregion  Per il TCP

        #endregion Implementazione dei metodi della classe astratta


        #region Metodi ausiliari

        private HttpHeaderInfo ParseHeader(string headerString)
        {
            StringReader sr = new StringReader(headerString);

            List<string> lines = new List<string>();
            string line;
            while (!string.IsNullOrEmpty(line = sr.ReadLine()))
            {
                lines.Add(line);
            }

            string hostLine = lines.First(l => l.StartsWith("Host:")).Replace(" ", string.Empty);
            string host = hostLine.Substring(hostLine.IndexOf(":") + 1);

            string httpRequestLine = lines.First(l => httpRequests.Any(s => s.Substring(0, 4) == l.Substring(0, 4)));
            string httpRequestType = httpRequestLine.Substring(0, httpRequestLine.IndexOf(" "));

            string userAgentLine = lines.First(l => l.StartsWith("User-Agent:")).Replace(" ", string.Empty);
            string userAgent = userAgentLine.Substring(userAgentLine.IndexOf(":") + 1);

            //il numero di pacchetto è in questo formato: [...];<C=3>
            int indexA, indexB;
            indexA = userAgentLine.LastIndexOf('<') + 3;
            indexB = userAgentLine.LastIndexOf('>');
            string PacketNumberStrig = userAgentLine.Substring(indexA, indexB - indexA);
            ushort PacketNumber = ushort.Parse(PacketNumberStrig);

            //headerString = headerString.Replace(" ", string.Empty);
            //headerString = headerString.Replace("\r\n", string.Empty);
            //int start = headerString.IndexOf("Host:") + 5;
            //int length = headerString.IndexOf("User-Agent:") - start;
            //string host = headerString.Substring(start, length);

            //start = headerString.IndexOf("User-Agent:") + 11;
            //length = headerString.IndexOf("<") - start;
            //string userAgent = headerString.Substring(start, length);

            string[] userAgentFields = userAgent.Split(';');

            //Abbiamo notato che il seriale può arrivare nel formato NF1001229281, ma si censiscono gli apparati eliminando 
            //le lettere e utilizzzando solamente l'ultima parte (1001229281)
            string Idtlt = StringByteHelper.TrimNonDecimalStart(userAgentFields[1]);


            HttpHeaderInfo httpHeaderInfo = new HttpHeaderInfo()
            {
                HeaderType = Gm3HeaderType.Http,
                Host = host,
                HttpRequestType = httpRequestType,
                DeviceType = userAgentFields[0],
                SerialNumber = Idtlt,
                DpTableVersion = userAgentFields[userAgentFields.Length - 5],
                ZdTableVersion = userAgentFields[userAgentFields.Length - 4],
                PacketNumber = PacketNumber,
            };

            return httpHeaderInfo;
        }


        private byte[] GetHttpHeader(byte[] packet)
        {
            byte[] pattern = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };
            int index = ByteArrayHelper.FirstIndexOf(packet, pattern);
            if (index == -1)
                return null;

            byte[] header = packet.Take(index).ToArray();
            return header;
        }

        private string HttpHeaderToString(byte[] packet)
        {
            byte[] header = GetHttpHeader(packet);
            if (header == null)
            {
                LoggerManager.Warn($"Can't find Http header on packet {StringByteHelper.ByteArrayToString(packet)}");
                return string.Empty;
            }

            return Encoding.ASCII.GetString(header);
        }

        #endregion Metodi ausiliari


        #region Metodi di creazaione degli header

        public override byte[] CreateAsynkPhaseAckPacket()
        {
            //Con header HTTP su UDP il SAC non deve mandare indietro un pacchetto di ACK ai dati ricevuti
            //durante la fase asincrona
            if (TransportProtocol == TransportProtocol.UDP)
                return null;

            //Se invece il livello trasporto usa TCP, si deve inviare indietro una risposta con codice 200 OK
            return CreateHttpOkResponse();
        }

        private byte[] CreateHttpOkResponse()
        {
            StringBuilder Sb = new StringBuilder();
            Sb.AppendLine("HTTP/1.1 200 OK");
            Sb.AppendLine("Server: TnvSAC");
            Sb.AppendLine($"Date: {DateTime.UtcNow.ToString("ddd, dd MMM yy HH:mm:ss", CultureInfo.InvariantCulture)} GMT");
            Sb.AppendLine("Content-Type: text/html; charset=utf-8");
            Sb.AppendLine("Content-Length: 0");
            Sb.AppendLine();

            string Response = Sb.ToString();
            return Encoding.UTF8.GetBytes(Response);
        }

        public override byte[] CreateEndOfSessionPacket()
        {
            return null;
        }

        #endregion Metodi di creazaione degli header

    }


    #region HttpHeaderInfo 

    public class HttpHeaderInfo : HeaderInfo
    {
        public string Host { get; set; }

        public string HttpRequestType { get; set; }

        private string deviceType;
        public string DeviceType
        {
            get { return deviceType; }
            set
            {
                deviceType = value;
                plumDeviceType = GetDeviceTypeFromString(value);
            }
        }
        public string DpTableVersion { get; set; }
        public string ZdTableVersion { get; set; }
        public ushort PacketNumber { get; internal set; }

        public override string ToString()
        {
            return $"Host: {Host} DeviceType: {DeviceType} SerialNumber: {SerialNumber} DpTableVersion: {DpTableVersion} ZdTableVersione {ZdTableVersion}";
        }
    }



    #endregion HttpHeaderInfo

    #endregion Http Header 


    #region E-WebTel header

    public class EwebtelLowerLayer : LowerLayer
    {
        private EWebTelHeaderInfo ReceivedHeaderInfo;

        private static readonly byte START_BYTE = 0xAA;
        private static readonly EWebtelFlags?[] Flags = new EWebtelFlags?[]
        {
            EWebtelFlags.SynchronousMode,   //b0
            EWebtelFlags.EndSession,        //b1
            EWebtelFlags.Encryption,        //b2
            EWebtelFlags.Installation,      //b3
            null,                           //b4 - reserved
            null,                           //b5 - reserved
            null,                           //b6 - reserved
            EWebtelFlags.ConfirmationReq    //b7
        };

        private byte PacketCounter = 1;


        #region Implementazione dei metodi della classe astratta
        public EwebtelLowerLayer() : base()
        {
        }

        public static bool IsPacketWithEwebtelHeader(byte[] fourBytes)
        {
            return fourBytes[0] == START_BYTE;
        }

        public override bool IsFormallyCorrect(byte[] packet)
        {
            int Length = packet.Length;

            if (packet[0] != START_BYTE)
                return false;

            List<byte[]> Packets = SplitEwebTelPackets(packet);
            if (Packets.Count > 1)
                LoggerManager.Warn($"[EwebTelLowerLayer] - Found {Packets.Count} EwebTelPacket in one single UDP Datagram");

            //Controllo del CRC del pacchetto EWebTel.
            //NOTA: è diverso dal CRC del Gm3, contenuto direttamente nel layer interno.
            bool Correct = true;
            foreach (byte[] item in Packets)
            {
                Correct = Correct && CheckEwebtelCrC(item);
            }
            return Correct;
        }


        /// <summary>
        /// Divide un pacchetto in frame EwebTel separati, se ce ne sono più di uno concatenati
        /// </summary>
        /// <param name="packet">Datagram ricevuto</param>
        /// <returns>Una lista di frame EwebTel</returns>
        private List<byte[]> SplitEwebTelPackets(byte[] packet)
        {
            List<byte[]> RetVal = new List<byte[]>();
            while (packet.Length > 0)
            {
                ushort Len = BitConverter.ToUInt16(packet, 1); //Il primo byte è AA
                Len += 5; //Vaano aggiunti quelli del CRC, della lunghezza e lo 0xAA iniziale

                byte[] P = packet.Take(Len).ToArray();
                RetVal.Add(P);
                packet = packet.Skip(Len).ToArray();
            }
            return RetVal;
        }

        public override byte[] ExtractGm3Payload(byte[] packet)
        {
            List<byte[]> MultiPackets = SplitEwebTelPackets(packet);

            List<byte> ConcatGm3Frames = new List<byte>();

            foreach (byte[] item in MultiPackets)
            {
                //I bytes del Gm3 iniziano al byte indicato, a partire però dalla posizione dell'offset
                byte Gm3DataOffset = (byte)(item[3] + 3 + 1);

                byte[] Gm3Bytes = item.Skip(Gm3DataOffset).ToArray();

                //Devo levare i due bytes del CRC dell'EWebTel
                ConcatGm3Frames.AddRange(ByteArrayHelper.RemoveLastBytes(Gm3Bytes, 2));
            }

            return ConcatGm3Frames.ToArray();
        }

        public override string GetPacketIdtlt(byte[] packet)
        {
            EWebTelHeaderInfo httpHeaderInfo = (EWebTelHeaderInfo)ParseHeader(packet);
            return httpHeaderInfo.SerialNumber;
        }

        /// <summary>
        /// Questo metodo serve a fare in modo che il loweweLayer abbia la headerInfo dell'ultimo pacchetto ricevuto.
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public override void ProcessReceivedPacket(byte[] packet)
        {
            ReceivedHeaderInfo = (EWebTelHeaderInfo)ParseHeader(packet);
        }

        public override HeaderInfo ParseHeader(byte[] packet)
        {
            //Il pacchetto può contenere diversi Segmenti di informazioni. Siccome sono opzionali e conosciamo la struttura
            //solamente dei segmenti S0,S1,S2, proviamo ad estrarre solo questi. In ogni caso preparo tutte le variabili per estrarvi i vari campi
            byte? FieldP = null;
            byte[] IdBytes = new byte[4];
            ushort? SoftwareVersion = null;
            ushort? HardwareVersion = null;
            ushort? MacBatMask = null;
            string DeviceName = null;

            int SegmentIndex = 6;
            if (packet[SegmentIndex] == 0x00)
                SegmentIndex += packet[7];  //somma la lunghezza del segmento S0

            //Eventuale estrazione segmento 01 (dovrebbe essere sempre presente)
            if (packet[SegmentIndex] == 0x01)
            {
                SegmentIndex += 2;

                FieldP = packet[SegmentIndex];
                SegmentIndex += 1;

                Array.Copy(packet, SegmentIndex, IdBytes, 0, 4);
                SegmentIndex += 4;
            }

            //Eventuale estrazione segmento 01 (dovrebbe essere presente solo nel primo pacchetto)
            if (packet[SegmentIndex] == 0x02)
            {
                SegmentIndex += 1;

                byte SegmentLength = packet[SegmentIndex];
                SegmentIndex += 1;

                SoftwareVersion = BitConverter.ToUInt16(packet, SegmentIndex);
                SegmentIndex += 2;

                HardwareVersion = BitConverter.ToUInt16(packet, SegmentIndex);
                SegmentIndex += 2;

                MacBatMask = BitConverter.ToUInt16(packet, SegmentIndex);
                SegmentIndex += 2;

                byte[] DevNameBytes = new byte[SegmentLength - 7];
                Array.Copy(packet, SegmentIndex, DevNameBytes, 0, SegmentLength - 7);
                DeviceName = Encoding.UTF8.GetString(DevNameBytes);
            }

            EWebTelHeaderInfo HeaderInfo = new EWebTelHeaderInfo()
            {
                HeaderType = Gm3HeaderType.Ewebtel,
                FlagsAsByte = packet[4],
                ActiveFlags = StringBitHelper.BitmappedFlagsToList(packet[4], Flags),
                PackageNumber = packet[5],
                DataProtocol = MapDataProtocolType(FieldP),
                SerialNumber = $"{BitConverter.ToUInt32(IdBytes, 0)}",
                HardwareVersion = HardwareVersion,
                SoftwareVersion = SoftwareVersion,
                MacBatMask = MacBatMask,
                DeviceName = DeviceName,
                plumDeviceType = PlumDeviceType.MacR6_IoT,
            };

            return HeaderInfo;
        }

        public override HeaderInfo GetReceivedHeaderInfo()
        {
            return ReceivedHeaderInfo;
        }

        public override byte[] CreateLowerLayerFrame(byte[] packet)
        {
            //Data length(all bytes after this field without CRC) L = O + F + N + S1 + ...+Sn + D
            //Il dataLength è pari a 3 più il segmento 1 più la lunghezza dei dati
            //il segmento 1 è di 7 bytes quindi dataLengt è pari alla lunghezza dei dati più 10
            //Attenzine!! il SAC non manda segmenti, quindi DataLength è pari alla linghezza dei bytes più 3 
            ushort dataLength = (ushort)(packet.Length + 3);
            byte[] dataLengthBa = BitConverter.GetBytes(dataLength);

            //Visto che il packet counter è un byte utilizzo il WDB del CTR
            //byte packetCounter = redis.GetNextWriteDataBlock(ReceivedHeaderInfo.DeviceName);
            byte packetCounter = PacketCounter++;


            //Il pacchetto è lungo quanto i dati più 8 bytes
            //AA DataLength Offset Flags package number data CRC
            byte[] WrappedPacket = new byte[packet.Length + 8];
            int index = 0;

            //Start
            WrappedPacket[index++] = 0xAA;

            //Data Lengtl
            Array.Copy(dataLengthBa, 0, WrappedPacket, index, dataLengthBa.Length);
            index += dataLengthBa.Length;

            //Offset: L'offset è sempre pari a 2 perchè nell'header non ci sono altri segmenti
            WrappedPacket[index++] = 0x02;

            //Flags: I flags sono sempre 0x01 perchè siamo in fase sincrona
            WrappedPacket[index++] = 0x01;

            //Packet counter
            WrappedPacket[index++] = packetCounter;

            //Campo dati
            Array.Copy(packet, 0, WrappedPacket, index, packet.Length);
            index += packet.Length;

            //CRC
            byte[] crcAsBa = CalcolaEwebtelCrcAsBa(WrappedPacket);
            Array.Copy(crcAsBa, 0, WrappedPacket, index, crcAsBa.Length);

            return WrappedPacket;
        }

        #region Per il TCP

        public EwebtelLowerLayer(IBaseDevice device) : base(device)
        {
        }

        public override int CompletePacketReception(byte[] fourBytes, out byte[] packet, int timeOut)
        {
            //data length (all bytes after this field without CRC) L = O + F + N + S1 + ...+Sn + D
            //La lunghezza totale del pacchetto è pari a DataLengt + 5 (AA, is dataLength ed il CRC)
            //Estraggo il dataLength dai primi quattro bytes che ho già letto
            ushort dataLength = BitConverter.ToUInt16(fourBytes, 1);

            //La lunghezza totale del pacchetto è DataLength + 5, ma di questi ne ho già letti 4
            //quindi restano da leggere dataLength +1 bytes
            int bytesToRead = dataLength + 1;

            packet = new byte[0];
            int nRx = device.Receive(out byte[] remainingBytes, bytesToRead, timeOut);
            if (nRx < 0)
            {
                return nRx;
            }

            if (nRx != bytesToRead)
            {
                return -2;
            }

            packet = new byte[bytesToRead + 4];
            //packet = new byte[remainingBytes.Length + fourBytes.Length];

            Array.Copy(fourBytes, 0, packet, 0, 4);
            Array.Copy(remainingBytes, 0, packet, 4, bytesToRead);

            LoggerManager.Info($"ID {device.sHeaderLog} - Received {packet.Length} bytes packet {LogHelper.HexFormat(packet)}");
            return packet.Length;
        }

        #endregion  Per il TCP

        #endregion Implementazione dei metodi della classe astratta

        #region Metodi di creazione degli header

        public override byte[] CreateAsynkPhaseAckPacket()
        {
            byte[] packet = new byte[] { 0xAA, 0x03, 0x00, 0x02, ReceivedHeaderInfo.FlagsAsByte, ReceivedHeaderInfo.PackageNumber, 0x00, 0x00 };
            byte[] crcAsBa = CalcolaEwebtelCrcAsBa(packet);
            Array.Copy(crcAsBa, 0, packet, packet.Length - 2, 2);

            //Prima di uscire inizializzo il packet counter
            PacketCounter = 1;
            return packet;
        }

        public override byte[] CreateEndOfSessionPacket()
        {
            byte[] EndPacket = new byte[] { 0xAA, 0x03, 0x00, 0x02, 0x03, PacketCounter++, 0x00, 0x00 };
            byte[] Crc = CalcolaEwebtelCrcAsBa(EndPacket);
            Array.Copy(Crc, 0, EndPacket, EndPacket.Length - 2, 2);
            return EndPacket;
        }

        #endregion Metodi di creazione degli header

        #region Metodi di utilità

        private byte[] CalcolaEwebtelCrcAsBa(byte[] packet)
        {
            ushort usCrc = CalculateEwebtelCrc(packet);
            byte[] baCrc = BitConverter.GetBytes(usCrc);
            return baCrc;
        }

        private ushort CalculateEwebtelCrc(byte[] packet)
        {
            //Dal calcolo del CRC sono esclusi il byte di start 0xAA e gli ultimi 2 bytes che sono il CRC stesso
            byte[] BytesForCRC = new byte[packet.Length - 3];
            Array.Copy(packet, 1, BytesForCRC, 0, packet.Length - 3);
            ushort CalculatedCrc = CRC16_CCITT_MSB.Crc.Calculate(BytesForCRC);
            CalculatedCrc = UintHelper.SwapUshort(CalculatedCrc);
            return CalculatedCrc;
        }

        private bool CheckEwebtelCrC(byte[] packet)
        {
            ushort EwebtelCrc = BitConverter.ToUInt16(packet, packet.Length - 2);
            ushort CalculatedCrc = CalculateEwebtelCrc(packet);

            bool match = (EwebtelCrc == CalculatedCrc);
            if (!match)
                LoggerManager.Warn($"Error in checking Ewebtel CRC: expected 0x{CalculatedCrc:X2} received: 0x{EwebtelCrc:X2}");
            return match;
        }


        private DataProtocolType MapDataProtocolType(byte? fieldP)
        {
            if (fieldP == 0x00)
                return DataProtocolType.GazModem3;
            else if (fieldP == 0x01)
                return DataProtocolType.SmartGaz;

            return DataProtocolType.Unknown;
        }

        #endregion Metodi di utilità
    }

    #region E-WebTel HeaderInfo

    public enum EWebtelFlags
    {
        SynchronousMode,
        EndSession,
        Encryption,
        Installation,
        Riservato2,
        Riservato3,
        Riservato4,
        ConfirmationReq
    }

    public enum DataProtocolType
    {
        GazModem3 = 0,
        SmartGaz = 1,
        Unknown
    }

    public class EWebTelHeaderInfo : HeaderInfo
    {
        public byte FlagsAsByte;

        //Lista dei flag EWebtel attivi
        public List<EWebtelFlags> ActiveFlags = new List<EWebtelFlags>();

        public byte PackageNumber;

        //Segment 01
        public DataProtocolType DataProtocol = DataProtocolType.Unknown;

        //Segment 02
        public ushort? SoftwareVersion;
        public ushort? HardwareVersion;
        public ushort? MacBatMask;
        private string deviceName;

        public string DeviceName
        {
            get { return deviceName; }
            set
            {
                deviceName = value;
                plumDeviceType = GetDeviceTypeFromString(value);
            }
        }

        public override string ToString()
        {
            StringBuilder Sb = new StringBuilder(base.ToString());
            Sb.Append($" Packet n.{PackageNumber},");
            Sb.Append(" ActiveFlags[");
            foreach (EWebtelFlags flag in ActiveFlags)
                Sb.Append($"{flag},");
            Sb.Append("],");

            Sb.Append($" DataProtocol:{DataProtocol}, DeviceName:{DeviceName}, SoftwareVersion:{SoftwareVersion:X4}, HardwareVersion:{HardwareVersion:X4}, MacBatMask:{MacBatMask:X4}");
            return Sb.ToString();
        }
    }

    #endregion E-WebTel HeaderInfo

    #endregion E-WebTel header



    #region No Header 

    public class NoLowerLayer : LowerLayer
    {
        private List<byte[]> TempStoredPackets = new List<byte[]>();

        private HeaderInfo ReceivedHeaderInfo;


        #region Implementazione dei metodi della classe astratta

        public NoLowerLayer() : base()
        {
        }

        public static bool IsPacketWithNoHeader(byte[] fourBytes)
        {
            return fourBytes[0] == 0x68;
        }

        public override bool IsFormallyCorrect(byte[] packet)
        {
            return packet[0] == 0x68 && packet[packet.Length - 1] == 0x16;

            //Direi di aggiungere un controllo sul CRC. Per ora facciamo le cose facili
        }

        public override byte[] ExtractGm3Payload(byte[] packet)
        {
            //è solo Gm3, ma è astratto, lo devo ritornare così come è
            return packet;
        }

        public override string GetPacketIdtlt(byte[] packet)
        {
            Gm3MessageType gm3MessageType = GetGm3MessageType(packet);

            if (gm3MessageType != Gm3MessageType.IdentificationAnswer)
                return "[GM3 No Header Device]";

            ReceivedHeaderInfo = GetHeaderInfoFromGm3Frame89(packet);

            return ReceivedHeaderInfo.SerialNumber;
        }

        /// <summary>
        /// Questo metodo serve a fare in modo che il lowerLayer abbia la headerInfo dell'ultimo pacchetto ricevuto.
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public override void ProcessReceivedPacket(byte[] packet)
        {
            //Nel caso No header UDP L'headerinfo viene popolato nel metodo GetPacketIdtlt e non deve essere più sovrascritto
            if (ReceivedHeaderInfo == null)
                ReceivedHeaderInfo = (HeaderInfo)ParseHeader(packet);
        }


        public override HeaderInfo ParseHeader(byte[] packet)
        {
            Gm3MessageType gm3MessageType = GetGm3MessageType(packet);

            if (gm3MessageType != Gm3MessageType.IdentificationAnswer)
                return new HeaderInfo() { HeaderType = Gm3HeaderType.NoHeader };

            return GetHeaderInfoFromGm3Frame89(packet);
        }

        public override HeaderInfo GetReceivedHeaderInfo()
        {
            //return new HeaderInfo() { HeaderType = Gm3HeaderType.NoHeader };
            return ReceivedHeaderInfo;
        }

        /// <summary>
        /// Nel caso di NoHeader non è necessario inserire alcun header nei pacchetti in uscita
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public override byte[] CreateLowerLayerFrame(byte[] packet)
        {
            return packet;
        }

        private HeaderInfo GetHeaderInfoFromGm3Frame89(byte[] gm3Frame)
        {
            byte[] payload = gm3Frame.Skip(8).Take(gm3Frame.Length - 11).ToArray();
            List<byte[]> splitted = ByteArrayHelper.SplitByteArray(payload, 0);

            string DeviceType = Encoding.UTF8.GetString(splitted[1]);

            string IDTLT = Encoding.UTF8.GetString(splitted[2]);

            PlumDeviceType plumDeviceType = HeaderInfo.GetDeviceTypeFromString(DeviceType);

            HeaderInfo retVal = new HeaderInfo()
            {
                SerialNumber = IDTLT,
                headerType = Gm3HeaderType.NoHeader,
                plumDeviceType = plumDeviceType
            };

            return retVal;
        }

        #region Per il TCP

        public NoLowerLayer(IBaseDevice device) : base(device)
        {
        }

        public override int CompletePacketReception(byte[] fourBytes, out byte[] packet, int timeOut)
        {
            packet = new byte[0];

            //Ricevo tutto il Gm3: la lunghezza descritta, -1 byte per  DA0 che ho già ricevuto nei primi 4, +3 per gli ultimi 2 del CRC e il 16h
            ushort expectedLen = BitConverter.ToUInt16(fourBytes, 1);
            expectedLen = (ushort)(expectedLen + 2);

            int ReceivedBytes = ((ISocketDevice)device).Receive(out byte[] remainingGm3, expectedLen, timeOut);
            if (ReceivedBytes < 0)
            {
                return ReceivedBytes;
            }

            if (ReceivedBytes != expectedLen)
            {
                return -2;
            }

            MemoryStream ms = new MemoryStream();
            ms.Write(fourBytes, 0, fourBytes.Length);
            ms.Write(remainingGm3, 0, remainingGm3.Length);


            packet = ms.ToArray();

            LoggerManager.Info($"ID {device.sHeaderLog} - Received {packet.Length} bytes packet {LogHelper.HexFormat(packet)}");
            return packet.Length;
        }

        #endregion  Per il TCP

        #endregion Implementazione dei metodi della classe astratta


        #region Metodi ausiliari



        private byte[] GetHttpHeader(byte[] packet)
        {
            byte[] pattern = new byte[] { 0x0D, 0x0A, 0x0D, 0x0A };
            int index = ByteArrayHelper.FirstIndexOf(packet, pattern);
            if (index == -1)
                return null;

            byte[] header = packet.Take(index).ToArray();
            return header;
        }



        #endregion Metodi ausiliari


        #region Metodi di creazaione degli header

        //Con header di nessun tipo il SAC non deve mandare indietro un pacchetto di ACK ai dati ricevuti
        //durante la fase asincrona
        public override byte[] CreateAsynkPhaseAckPacket()
        {
            return null;
        }

        public override byte[] CreateEndOfSessionPacket()
        {
            return null;
        }

        #endregion Metodi di creazaione degli header

    }

    #endregion No Header 
}
