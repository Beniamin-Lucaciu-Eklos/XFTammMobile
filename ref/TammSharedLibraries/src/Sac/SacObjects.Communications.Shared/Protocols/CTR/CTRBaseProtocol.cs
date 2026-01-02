using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Linq;
using System.Security.Cryptography;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    //Questa classe mi serve per trattare un CTRPacket come un pacchetto NACK una volta che ho stabilito che nella risposta arrivata
    //c'è effettivamente un NACK. Per recuperare il codice del NACK dalla risposta avrei potuto semplicemente prendere il primo byte
    //dell'array packetData contenuto nella risposta. Funzionava benissimo ma era decisamente poco elegante, soprattutto perchè nelle 
    //strategy avrei dovuto andare ad aprire il pacchetto dati ed usare delle conoscenze tipiche del DataManager o del protocollo.
    //Avevo provato a creare la classe AckNackPacket im modo che derivasse dalla classe CTRPacket, in questo modo tentavo di trattare 
    //la risposta (che è un CTRPacket) come un AckNackPacket, ma quando tentavo la seguente istruzione:
    //AckNackPacket nackPacket = answPacket as AckNackPacket
    //ottenevo un nackPacket nullo. Credo che dipendesse dal fatto che CTRPacket non ha un costruttore che ne valorizzi i campi.
    //Ho pensato allora di scrivere il costruttore della AckNackPacket in modo che facesse la copia dei campi del CTRPacket (versione
    //commentata poco sopra), ma in questo modo facevo una inutile copia del pacchetto.
    //Alla fine ho scritto questa versione con cui ottengo lo stesso risultato ma non faccio la copia del pacchetto.
    public class AckNackPacket
    {
        public AckNackPacket(CtrPacket ctrPkt)
        {
            CtrPacket = ctrPkt;
        }

        private readonly CtrPacket CtrPacket;

        public uint Address { get { return CtrPacket.Address; } set { CtrPacket.Address = value; } }
        public byte ByProfi { get { return CtrPacket.ByProfi; } set { CtrPacket.ByProfi = value; } }
        public byte ByFunct { get { return CtrPacket.ByFunct; } set { CtrPacket.ByFunct = value; } }
        public byte ByStruct { get { return CtrPacket.ByStruct; } set { CtrPacket.ByStruct = value; } }
        public byte ByChan { get { return CtrPacket.ByChan; } set { CtrPacket.ByChan = value; } }
        public byte[] PacketData { get { return CtrPacket.PacketData; } set { CtrPacket.PacketData = value; } }
        public byte[] Cpa { get { return CtrPacket.Cpa; } set { CtrPacket.Cpa = value; } }


        public byte ByAckNackCode { get { return CtrPacket.PacketData[0]; } set { CtrPacket.PacketData[0] = value; } }
        public byte ByFncCode { get { return CtrPacket.PacketData[1]; } set { CtrPacket.PacketData[1] = value; } }

        public CtrAckNackCodes AckNackCode { get { return (CtrAckNackCodes)CtrPacket.PacketData[0]; } set { CtrPacket.PacketData[0] = (byte)value; } }
    }


    //N.B. E' diventato identico a quello NoSpare Chiarire se e' giusto
    public class AuxForCPA : GeneralPacket
    {

        public AuxForCPA()
            : base(140)
        {
        }

        public byte Add0 { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte Add1 { get { return GetByte(1); } set { SetByte(value, 1); } }
        public byte ByProfi { get { return GetByte(2); } set { SetByte(value, 2); } }
        public byte ByFunct { get { return GetByte(3); } set { SetByte(value, 3); } }
        public byte ByStruct { get { return GetByte(4); } set { SetByte(value, 4); } }
        public byte ByChan { get { return GetByte(5); } set { SetByte(value, 5); } }

        public byte[] PacketData { get { return GetByteArray(6, 128); } set { SetByteArray(value, 6, 128); } }
        //public byte[] Spare { /* get { return getByteArray(134, 6); } */ set { setByteArray(value, 134, 6); } }
    }

    public class AuxForCPANoSpare : GeneralPacket
    {

        public AuxForCPANoSpare()
            : base(134)
        {
        }

        public byte Add0 { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte Add1 { get { return GetByte(1); } set { SetByte(value, 1); } }
        public byte ByProfi { get { return GetByte(2); } set { SetByte(value, 2); } }
        public byte ByFunct { get { return GetByte(3); } set { SetByte(value, 3); } }
        public byte ByStruct { get { return GetByte(4); } set { SetByte(value, 4); } }
        public byte ByChan { get { return GetByte(5); } set { SetByte(value, 5); } }

        public byte[] PacketData { get { return GetByteArray(6, 128); } set { SetByteArray(value, 6, 128); } }
    }

    public class AuxForCPANoSpareTL : GeneralPacket
    {

        public AuxForCPANoSpareTL()
            : base(1018)
        {
        }

        public byte Add0 { get { return GetByte(0); } set { SetByte(value, 0); } }
        public byte Add1 { get { return GetByte(1); } set { SetByte(value, 1); } }
        public byte ByProfi { get { return GetByte(2); } set { SetByte(value, 2); } }
        public byte ByFunct { get { return GetByte(3); } set { SetByte(value, 3); } }
        public byte ByStruct { get { return GetByte(4); } set { SetByte(value, 4); } }
        public byte ByChan { get { return GetByte(5); } set { SetByte(value, 5); } }

        public byte[] PacketData { get { return GetByteArray(6, 1012); } set { SetByteArray(value, 6, 1012); } }
    }


    /// <summary>
    /// Metodi comuni ai vari mezzi di comunicazione per il protocollo CTR
    /// </summary>
    public abstract class CtrBaseProtocol : BaseProtocol, ICtrBaseProtocol
    {
        public const byte BEGFRAME = 0x0A;     // carattere di inizio trama
        public const byte ENDFRAME = 0x0D;     // carattere di fine trama

        public const uint BROADCASTADDRESS = 0xFFFFFFFF;
        public CtrPacket identificationAnswer;

        //protected AES_CMAC aes = new AES_CMAC();
        protected AES_CMAC AesCmac;
        protected AesCryptoSource AesCtr;

        public void SetEncryptionKey(byte[] key)
        {
            AesCtr = new AesCryptoSource(key, new byte[16], CipherMode.ECB, PaddingMode.None);
            AesCmac = new AES_CMAC(key);
        }

        protected const int AnswerTimeout = 60000;

        protected CtrBaseProtocol(IBaseDevice device)
            : base(device) { }

        /// <summary>
        /// Impacchetta opportunamente le informazioni da trasmettere, in base alla
        /// specifica variante di protocollo implementata, e trasmette i dati
        /// </summary>
        /// <param name="packetInfo">Struttura con i dati da inserire nel pacchetto</param>
        /// <param name="bCrittografiaOn">true se il pacchetto va criptato</param>
        public abstract void PackSend(CtrPacket packetInfo, bool bCrittografiaOn);

        //Non ho dichiarato questo metodo astratto altrimenti avrei dovuto metterene una impementazione 
        //in ogni classe di protocollo e almeno per il momento non e' necessario,
        //TODO: Vedere se spostare nella V8 e mettere astratta
        public virtual void PackSendTramaLunga(CtrPacket packetInfo, bool bCrittografiaOn)
        {
            LoggerManager.Warn($"ID {_device.sHeaderLog} Base method was called");
        }

        public int packetSize = 142;
        /// <summary>
        /// Riceve un pacchetto del protocollo, lo valida in base alla specifica variante
        /// di protocollo implementata e ne estrae e ritorna i dati
        /// </summary>
        /// <param name="packetInfo">Struttura in cui vengono ritornati i dati ricevuti</param>
        /// <param name="timeOut">Massimo tempo di attesa (mSec, 0 = infinito)</param>
        /// <returns>numero di byte ricevuti, se minore di 0 codice di errore</returns>
        public virtual int ReceiveUnpack(out CtrPacket packetInfo, int timeOut)
        {
            packetInfo = null;
            byte[] packedData;

            // riceve il pacchetto
            int nRxBytes = _device.Receive(out packedData, packetSize, timeOut);

            //Timeout scaduto
            if (nRxBytes < 0)
            {
                return -7;
            }

            //Il remoto ha chiuso la connessione
            if (nRxBytes == 0)
            {
                return -6;
            }

            // verifica se sono stati ricevuti tutti i byte attesi
            //Gestisco questo tipo di pacchetto non valido come gli altri restituendo un valore minore di 0.
            if (nRxBytes != packetSize)
                return -5;

            // controlla i caratteri di inizio/fine trama
            if (packedData[0] != BEGFRAME || packedData[packetSize - 1] != ENDFRAME)
                return -1;

            // controlla il CRC del pacchetto
            if (!VerifyChecksum(packedData, packetSize))
                return -2;

            //Incremento il contatore di bytes ricevuti
            IncrementMessageReceivedCounter(nRxBytes);

            bool encryptionOn = IsEncrypted(packedData);
            if (encryptionOn)
            {
                PacketDecrypt(packedData);
            }

            return CreateCtrPacketFromBytes(out packetInfo, packedData, encryptionOn);
        }

        #region metodi usati nella ReceiveUnpack

        protected abstract bool VerifyChecksum(byte[] packedData, int packetSize);
        protected abstract bool IsEncrypted(byte[] packedData);
        protected abstract void PacketDecrypt(byte[] packedData);
        protected abstract int CreateCtrPacketFromBytes(out CtrPacket packetInfo, byte[] packedData, bool encryptionOn);

        #endregion metodi usati nella ReceiveUnpack


        public byte GetNextSessionWriteDataBlock()
        {
            ISacRedis redis = SacApplication.Current.GetRedis();
            return redis.GetNextWriteDataBlock(anagrafica.IDTLT);
        }

        public virtual CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.StructToByteArray());
            Type dataType = genPkt.GetType();
            LoggerManager.Debug($"ID {_device.sHeaderLog} Data type is {dataType}");

            if (dataType == typeof(CtrV2AckNackData))
            {
                packet.ByFunct = (byte)(CtrFunctions.APP_ACK);
                packet.ByStruct = (byte)(CtrStructs.NONE);
            }
            //if(dataType == typeof(CtrRegisterData)
            if (dataType == typeof(CtrV2RegisterData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY);
                packet.ByStruct = (byte)(CtrStructs.REGISTER);
            }
            if (dataType == typeof(CtrV2WriteRegisterData))
            {
                packet.ByFunct = (byte)(CtrFunctions.WRITE);
                packet.ByStruct = (byte)(CtrStructs.REGISTER);
            }
            //if(dataType == typeof(CtrTraceData)
            if (dataType == typeof(CtrV2TraceData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY);
                packet.ByStruct = (byte)(CtrStructs.TRACE);
            }
            //if(dataType == typeof(CtrTracePacket)
            //if(dataType == typeof(CtrV8TracePacket)
            //if(dataType == typeof(CtrTraceCData)
            if (dataType == typeof(CtrV2TraceCData))
            {
                packet.ByFunct = (byte)(CtrFunctions.QUERY);
                packet.ByStruct = (byte)(CtrStructs.TRACE_C);
            }
            //if(dataType == typeof(CtrTableData)
            //if(dataType == typeof(CtrV2TableData)
            //if(dataType == typeof(CtrArrayEventData)
            //if(dataType == typeof(CtrV2WriteRegisterData)
            //if(dataType == typeof(CtrWriteRegisterData)

            if (dataType == typeof(CtrV2ExecuteData))
                packet.ByFunct = (byte)(CtrFunctions.EXECUTE);

            //if(dataType == typeof(CtrExecuteData)
            //if (dataType == typeof(CtrDownloadDataTC))
            //if(dataType == typeof(CtrDownloadDataTL)

            return packet;
        }






        /// <summary>
        /// Effettua una validazione formale di base sul pacchetto ricevuto, controllando
        /// l'esito della ricezione (lunghezza pacchetto, CRC, etc) e i campi byFunct (in
        /// un range di possibili valori) e byStruct del pacchetto.
        /// In caso di errore logga un messaggio appropriato di categoria Fatal
        /// </summary>
        /// <param name="answPack">Pacchetto ricevuto</param>
        /// <param name="nRx">Valore ritornato da ReceiveUnpack()</param>
        /// <param name="codFnc">Codici Funzione (tipo pacchetto) attesi</param>
        /// <param name="codStruct">Codice Struttura atteso</param>
        /// <returns></returns>
        public StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CtrFunctions[] codFnc, CtrStructs codStruct)
        {
            CtrFunctions returnedFunction = (CtrFunctions)answPack.ByFunct;

            if (returnedFunction == CtrFunctions.APP_NACK || returnedFunction == CtrFunctions.APP_NACK_V8)
            {
                LoggerManager.Warn($"ID {_device.sHeaderLog} Received NACK packet");
                return StatoPacchetto.Pacchetto_NACK;
            }

            if (codStruct != CtrStructs.S_IGNORE && answPack.ByStruct != (byte)codStruct)
            {
                LoggerManager.Debug($"ID {_device.sHeaderLog} Received packet with struct 0x{answPack.ByStruct:x2} instead of 0x{(byte)codStruct:x2}");
                return StatoPacchetto.Pacchetto_inatteso;
            }

            if (codFnc.Contains(CtrFunctions.F_IGNORE) || codFnc.Contains(returnedFunction))
            {
                LoggerManager.Debug($"ID {_device?.sHeaderLog} Received expected packet of type 0x{answPack.ByFunct:x2}");
                return StatoPacchetto.Pacchetto_atteso;
            }

            LoggerManager.Debug($"ID {_device.sHeaderLog} Received unexpected packet of type 0x{answPack.ByFunct:x2}");
            return StatoPacchetto.Pacchetto_inatteso;
        }


        /// <summary>
        /// Effettua una validazione formale di base sul pacchetto ricevuto, controllando
        /// l'esito della ricezione (lunghezza pacchetto, CRC, etc) e i campi byFunct e
        /// byStruct del pacchetto.
        /// In caso di errore logga un messaggio appropriato di categoria Fatal
        /// </summary>
        /// <param name="answPack">Pacchetto ricevuto</param>
        /// <param name="nRx">Valore ritornato da ReceiveUnpack()</param>
        /// <param name="codFnc">Codice Funzione (tipo pacchetto) atteso</param>
        /// <param name="codStruct">Codice Struttura atteso</param>
        /// <returns></returns>
        public StatoPacchetto ValidaPacchettoRx(CtrPacket answPack, CtrFunctions codFnc, CtrStructs codStruct)
        {
            CtrFunctions[] codF = new CtrFunctions[] { codFnc };
            return ValidaPacchettoRx(answPack, codF, codStruct);
        }

        private MeterCommunicationResult SendReceivePacket(CtrPacket packet, out CtrPacket answPack)
        {
            MeterCommunicationResult comRes = MeterCommunicationResult.OK_OK;
            PackSend(packet, true);
            LoggerManager.Debug($"ID {_device.sHeaderLog}: Message sent. Waiting for answer");
            int nRx = ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx < 0)
            {
                comRes = MapReceiveError(nRx);
            }
            return comRes;
        }


        public virtual MeterCommunicationResult SendReceivePacket(CtrPacket packet, out StatoPacchetto pktStatus)
        {
            CtrPacket answPack;
            MeterCommunicationResult comRes = SendReceivePacket(packet, out answPack);
            if (comRes == MeterCommunicationResult.OK_OK)
            {
                pktStatus = ValidaPacchettoRx(answPack, new CtrFunctions[] { CtrFunctions.APP_ACK, CtrFunctions.APP_ACK_V8 }, CtrStructs.NONE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {_device.sHeaderLog}: Received ACK packet");
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.Debug($"ID {_device.sHeaderLog}: Received NACK packet");
                }
                else
                {
                    LoggerManager.Warn($"ID {_device.sHeaderLog}: received packet that is neither ACK nor NACK");
                }
            }
            else
            {
                pktStatus = StatoPacchetto.Pacchetto_NACK;
            }
            return comRes;
        }


        /// <summary>
        /// Calcola il valore del campo CPA (Codice Protezione Aggiuntivo), applicando
        /// l'algoritmo AES 128 in modo CMAC su un'area di lavoro costituita dai campi
        /// Profi, Funct, Struct, Chan e Dati seguiti da 12 byte spare a 0 per ottene-
        /// re nove blocchi da 16 byte.
        /// Il CPA e' costituito dagli ultimi 4 byte della codifica dell'ultimo blocco.
        /// </summary>
        /// <param name="packetInfo">Contenuto dei campi da utilizzare</param>
        /// <returns>Array di 4 byte contenenti il CPA</returns>
        public virtual byte[] CalcolaCPA(CtrPacket packetInfo)
        {
            AuxForCPA work = new AuxForCPA();

            // valorizza la struttura di lavoro per il calcolo del CPA
            work.Add0 = (byte)((packetInfo.Address & 0xff00) >> 8);
            work.Add1 = (byte)(packetInfo.Address & 0xff);
            work.ByProfi = packetInfo.ByProfi;
            work.ByFunct = packetInfo.ByFunct;
            work.ByStruct = packetInfo.ByStruct;
            work.ByChan = packetInfo.ByChan;
            work.PacketData = packetInfo.PacketData;

            byte[] workArea = work.StructToByteArray();

            // calcola AES 128 in modo CMAC sull'area di lavoro (utilizzando la chiave KEY_MANAGEMENT e 
            // aggiustando la lunghezza dell'area di lavoro per ottenere 9 blocchi da 16 byte 
            // con un padding secondo le regole di AES-CMAC)
            //il CPA è costituito di primi 4 byte dell'array risultato

            return AesCmac.CalcolaAesCmac(workArea).Take(4).ToArray();
        }

        /// <summary>
        /// Calcola il codice VIS (Verifica Identita' Server) in base al PUK
        /// (sequenza pseudocasuale di byte generata dal Client) e alla KEY
        /// corrispondente al profilo da cui proviene la richiesta
        /// </summary>
        /// <param name="puk">array di 16 byte pseudo casuali</param>
        /// <param name="key">chiave corrisp. al profilo (8 byte)</param>
        /// <returns>VIS calcolato (4 byte)</returns>
        public byte[] CalcolaVIS(byte[] puk, byte[] key)
        {
            byte[] vis = new byte[4];
            byte[] a = new byte[8];
            int ix;

            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)(puk[ix] ^ key[ix]);
            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)((puk[ix + 8] + a[ix]) & 0xff);
            for (ix = 0; ix < 8; ++ix)
                a[ix] = (byte)(a[ix] ^ key[ix]);
            for (ix = 0; ix < 4; ++ix)
                vis[ix] = (byte)(a[ix] ^ a[ix + 4]);

            return vis;
        }

        public MeterCommunicationResult MapReceiveError(int nRx, bool forIdentification = false)
        {
            LoggerManager.Warn($"ID {_device.sHeaderLog} ReceiveUnpack returned {nRx}");
            switch (nRx)
            {
                case -7:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Timeout elapsed");
                    return MeterCommunicationResult.NOK_HostNotResponding;

                case -6:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Connection closed from remote");
                    return MeterCommunicationResult.NOK_HostNotResponding;

                case -5:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Too short packet");
                    return forIdentification ? MeterCommunicationResult.NOK_MalformedPacket : MeterCommunicationResult.NOK_HostNotResponding;

                case -4:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Invalid packet");
                    return MeterCommunicationResult.NOK_MalformedPacket;

                case -3:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Wrong CPA");
                    return MeterCommunicationResult.KO_SecurityError;

                case -2:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Wrong CRC");
                    return MeterCommunicationResult.NOK_MalformedPacket;

                default:
                    LoggerManager.Debug($"ID {_device.sHeaderLog} Generic reception error");
                    return MeterCommunicationResult.NOK_MalformedPacket;
            }
        }

        //Il caso CTRAckNackCodes.O_S_INCOMP: non è correttissimo in V8 perchè il tale versione assume significato solo per il download.
        //Per l'uso che attualmente faccio di questo metodo (chiamato solo nella traceC) questa cosa non crea problemi, ad ogni modo 
        //ridefinisco il metodo nel protocollo V8 in modo da non considerare il caso O_S_INCOMP
        public virtual bool IsATemporaryNack(CtrAckNackCodes nackCode)
        {
            bool retVal = false;

            switch (nackCode)
            {
                case CtrAckNackCodes.OVERFLOW: //Numero di informazioni richieste superiore al massimo consentito
                //case CTRAckNackCodes.DATA_ERR: //Campo dati errato nel pacchetto ricevuto
                case CtrAckNackCodes.O_S_INCOMP: //Incoerenza oggetto struttura
                case CtrAckNackCodes.UNAVAIL: //Indisponibilità temporanea
                    retVal = true;
                    break;
            }

            return retVal;
        }

        public virtual Costruttore? GetCostruttoreByIdentificationAnswer(byte[] allPA)
        {
            byte ix = 0;
            //asciiOnly(ref byObjsInfo, ix, 12 + 5 + 4 + 6 + 3 + 4);
            string CCODE = System.Text.Encoding.ASCII.GetString(allPA, ix, 12).Replace('\0', ' ').Trim();
            ix += 12;
            string CIA = System.Text.Encoding.ASCII.GetString(allPA, ix, 5).Replace('\0', ' ').Trim();
            ix += 5;
            string CCA = System.Text.Encoding.ASCII.GetString(allPA, ix, 4).Replace('\0', ' ').Trim();
            ix += 4;
            string VF = System.Text.Encoding.ASCII.GetString(allPA, ix, 6).Replace('\0', ' ').Trim();
            ix += 6;
            string CAP = System.Text.Encoding.ASCII.GetString(allPA, ix, 3).Replace('\0', ' ').Trim();
            ix += 3;
            string VS_PRO = System.Text.Encoding.ASCII.GetString(allPA, ix, 4).Replace('\0', ' ').Trim();
            //ix += 4;
            //byte SYNCT = allPA[ix++];

            LoggerManager.Info($"ID {_device.sHeaderLog}: CCODE:\"{CCODE}\" CIA:\"{CIA}\" CCA:\"{CCA}\" VF:\"{VF}\" CAP:\"{CAP}\" VS_PRO:\"{VS_PRO}\"");


            //Metto tutte la verifiche nel metodo del CTRBaseProtocol perchè altrimenti dovrei duplicare il codice tra  protocollo SMS e socket
            //al limite potrei fare unna classe base per ogni versione (ad es. CTRV8BaseProtocol in cui mettere questo metodo, ed eventuali altre 
            //cose a comune, da cui derivano tutti i protocolli CTRV8.

            Costruttore? foundConstructor = CtrCostruttoreFinder.GetCostruttore(CIA, CCA);
            LoggerManager.Info($"Costruttore: {foundConstructor}");
            return foundConstructor;
        }


        #region Metodi astratti di costruzione pacchetti

        public abstract CtrBaseWriteRegisterData PrepareWriteRegisterData(byte messageNumber = 0);


        #endregion Metodi astratti di costruzione pacchetti

    }

    public static class CtrKeyHelper
    {
        public static string GetEncryptionKey(StrategyRegistryEnhanced anagrafica)
        {
            return anagrafica?.KEY_MANAGEMENT ?? string.Empty;
        }

        public static string GetMacKey(StrategyRegistryEnhanced anagrafica)
        {
            return anagrafica?.KEY_GARANTE ?? string.Empty;
        }

        /// <summary>
        /// Recupera la password di profilo.
        /// </summary>
        /// <param name="anagrafica">L'anagrafica che contiene le password</param>
        /// <param name="profilo">Il profilo di cui si richiede la password.</param>
        /// <returns>Se il profilo è 0 recupera PSW0 altrimenti PSW1</returns>
        public static string GetPassword(StrategyRegistryEnhanced anagrafica, byte profilo)
        {
            if (anagrafica == null)
                return string.Empty;

            if (profilo == 0)
                return anagrafica.PSW0;

            return anagrafica.PSW1;
        }

        /// <summary>
        /// Rimappo a funzione di PDRCAche chiedendo sempre il canale 0
        /// </summary>
        /// <param name="numTel"></param>
        /// <param name="pdrByAnagr"></param>
        /// <param name="encKey"></param>
        /// <param name="macKey"></param>
        /// <param name="passw"></param>
        /// <returns></returns>
        public static bool GetKeysByNumTel(string numTel, out string pdrByAnagr, out byte[] encKey, out byte[] macKey, out byte[] passw)
        {
            return PDRCache.GetKeysByNumTel(numTel, out pdrByAnagr, out encKey, out macKey, out passw);
        }
    }

    public enum CtrConfigurationChange
    {
        ValidaPrimaConfigurazione = 1,  //SD.val 0 -> 1
        DaNormaleAManutenzione = 0x12,  //SD.val 1 -> 2
        DaManutenzioneANormale = 0x21   //SD.val 2 -> 1
    };

    public enum CtrFcallMode : byte
    {
        Dce = 1,      //Il server attiva DCE indicato da .val(DCE) per ricevere chiamate dati o SMS per il tempo di 5’
        Inbound = 2,  //Il server attiva la funzione INBOUND così come configurata.
    };
}
