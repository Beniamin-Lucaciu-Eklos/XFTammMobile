using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using SlimCryptoLib2;
using System;
using System.IO;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public abstract class DlmsBaseProtocolTnv : BaseProtocol
    {
        protected static readonly TimeSpan DEFAULT_TIMEOUT_WAITING_HDLC = TimeSpan.FromSeconds(25);
        protected static readonly TimeSpan DEFAULT_TIMEOUT_WAITING_TCP_HEADER = TimeSpan.FromSeconds(20); //Aumentato per consentire l'associazione da parte dei MeterItalia (29/6/16)
        protected static readonly TimeSpan DEFAULT_TIMEOUT_WAITING_TCP_BODY = TimeSpan.FromSeconds(10); //Aumentato 5->10 per evidenza su alcuni vecchi GdM quando ritornano numerosi blocchi(10/11/20)

        protected UInt16 SERVER_SAP_PHYSICALDEVICE = 0x00;
        protected UInt16 SERVER_SAP_LOGICALDEVICE = 0x01;
        protected UInt16 CLIENT_SAP_PUBLIC_PROFILE = 0x10;
        protected const byte CLIENT_SAP_MANAGEMENT_PROFILE = 0x01;

        public string ErrorResult { get { return wrapper.sErrorResult; } }
        public int MAX_TRIES = 3;
        public int ReTry { get; protected set; }

        //Portati qui dal DlmsProtocol
        protected SecurityMaterial sm = null;
        public readonly static byte[] UNITS_MANAGEMENT_SYSTEM_TITLE = Encoding.ASCII.GetBytes("SACSACSA");

        //Portati qui dal DlmsProtocol
        public virtual uint? online_frame_counter { get; protected set; }
        public uint? offline_frame_counter { get; protected set; }

        public class Timeouts
        {
            public TimeSpan WaitingHeader { get { return TimeSpan.FromMilliseconds(WAITING_HEADER); } set { WAITING_HEADER = (int)value.TotalMilliseconds; } }
            public TimeSpan WaitingBody { get { return TimeSpan.FromMilliseconds(WAITING_BODY); } set { WAITING_BODY = (int)value.TotalMilliseconds; } }

            public int WAITING_HEADER { get; protected set; }
            public int WAITING_BODY { get; protected set; }
            public Timeouts(TimeSpan HeaderTimeout, TimeSpan BodyTimeout)
            {
                this.WaitingHeader = HeaderTimeout;
                this.WaitingBody = BodyTimeout;
            }
        }

        public Timeouts InactivityTimeouts { get { return wrapper.ActualTimeouts; } set { wrapper.ActualTimeouts = value; } }


        //---------------------------------------------------------------------------------------------------------------------
        /// <summary>
        /// Protocollo base che si occupa di spedire e ricevere pacchetti (di byte) con il dispositivo.
        /// </summary>
        /// <param name="bd">Device di comunicazione aperto in precedenza</param>
        /// <param name="connector">Parametri per la configurazione delle comunicazioni</param>
        protected DlmsBaseProtocolTnv(IBaseDevice bd, WrapperConnector connector)
            : base(bd)
        {
            if (bd == null) //Il protocollo può essere invocato senza Device per test: inutile instanziare il wrapper.
                return;
            switch (connector.TipoDelWrapper)
            {
                case WrapperType.TCP:
                    wrapper = new TCP_Wrapper(bd, traficMeter, connector);
                    break;
                case WrapperType.HDLC:
                    wrapper = new HDLC_Wrapper(bd, traficMeter, connector);
                    MAX_TRIES = 1;  // HDLC wrapper has an internal retry mechanism
                    break;
                case WrapperType.NULL:
                    wrapper = new NULL_Wrapper(bd, traficMeter, connector);
                    break;
                case WrapperType.TCP_ForTest:
                    wrapper = new TCP_WrapperForTest(bd, traficMeter, connector);
                    break;
                default:
                    throw new ArgumentException("Wrapper DLMS sconosciuto");
            }
        }


        /// <summary>
        /// Metodo per consentire di modificare i parametri di comunicazione dei Wrapper.
        /// </summary>
        /// <param name="connParams">Parametri di comunicazione (attenzione che siano conformi al Wrapper in uso)</param>
        /// <remarks>Reso pubblico per consentirne l'uso nelle strategie</remarks>
        public void WrapperConfig(WrapperConnector connParams)
        {
            if (connParams.TipoDelWrapper != wrapper.TipoDelWrapper)
                throw new ArgumentException("Tentativo di impostazione di parametri di configurazione di un wrapper diverso");
            wrapper.connectionParams = connParams;
        }

        /// <summary>
        /// Terminazione della sessione e rilascio delle connessioni stabilite
        /// </summary>
        /// <param name="waitForAnswer">Richiesta di attesa che la disconnessione sia riconosciuta del device remoto</param>
        public override void EndSession(bool waitForAnswer)
        {
            wrapper.Disconnect();
            LoggerManager.Info("ID {0} - Closing Dlms connection: {1} packet sent, {2} packet received", base._device.sHeaderLog, traficMeter.Tx, traficMeter.Rx);
            CloseCommunication();
        }

        //- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        /// <summary>
        /// Metodo base per lo scambio di PDU verso il device
        /// </summary>
        /// <param name="pduRequest">Sequenza di byte da spedire</param>
        /// <param name="pduResponse">Sequenza di byte ricevuti</param>
        /// <returns>Esito della comunicazione</returns>
        public virtual MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
        {
            return SendReceive(pduRequest, out pduResponse, false);
        }

        /// <summary>
        /// Metodo base per lo scambio di PDU verso il device
        /// </summary>
        /// <param name="pduRequest">Sequenza di byte da spedire</param>
        /// <param name="pduResponse">Sequenza di byte ricevuti</param>
        /// <param name="SkipFirstSend">Parametro per indicare se effettuare anche la prima trasmissione regolare (utile in caso di retry per fallimenti di InvokeId)</param>
        /// <returns>Esito della comunicazione</returns>
        protected virtual MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse, bool SkipFirstSend)
        {
            //In caso di errore di timeout effettuo MAX_TRIES tentativi di ritrasmissione
            for (ReTry = 0; ReTry < MAX_TRIES; ReTry++)
            {
                MeterCommunicationResult crEsito = wrapper.SendReceive((SkipFirstSend && ReTry == 0) ? null : pduRequest, out pduResponse);
                if (crEsito != MeterCommunicationResult.NOK_HostNotResponding)
                    return crEsito;
                LoggerManager.Warn($"ID {base._device.sHeaderLog} - Communication error: attempt #{ReTry + 1} failed");
            }
            LoggerManager.Error($"ID {RemoteID} - Definitive communication error: give up attempting");
            pduResponse = null;
            return MeterCommunicationResult.NOK_HostNotResponding;
        }

        /// <summary>
        /// Predisposizione degli estremi della connessione (mittente, destinatario)
        /// </summary>
        /// <param name="usClient"></param>
        /// <param name="usServer"></param>
        protected void SetupEndPoints(ushort usClient, uint uiServer)
        {
            wrapper.SetupEndPoints(usClient, uiServer);
        }


        #region SecurityMaterial        

        public uint SetupSecurityMaterial(ProfileEntry Profile, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        {
            byte[] encKey, autKey;
            encKey = StringByteHelper.StringToByteArray(Profile.KEY_MANAGEMENT);
            //Presunzione: se viene passato il RemoteSystemTitle sto usando una associazione prestabilita UNI/TS quindi Chiave di Cifratura e di Autentica sono uguali
            autKey = (RemoteSysT == null) ? StringByteHelper.StringToByteArray(Profile.KEY_GARANTE) : encKey;
            return SetupSecurityMaterial(encKey, autKey, Counter, LocalSysT, RemoteSysT);
        }

        protected virtual uint SetupSecurityMaterial(byte[] encryptionKey, byte[] authenticationKey, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        {
            sm = BuildSecurityMaterial(encryptionKey, authenticationKey, Counter, LocalSysT, RemoteSysT);
            return sm.localFrameCounter;
        }

        public static SecurityMaterial BuildSecurityMaterial(byte[] encryptionKey, byte[] authenticationKey, uint Counter, byte[] LocalSysT, byte[] RemoteSysT)
        {
            try
            {
                SecurityMaterial tmpSecurity = new SecurityMaterial();
                //Counter
                tmpSecurity.localFrameCounter = Counter;
                //System titles
                tmpSecurity.localSystemTitle = LocalSysT ?? UNITS_MANAGEMENT_SYSTEM_TITLE;
                tmpSecurity.remoteSystemTitle = RemoteSysT;
                //Keys
                tmpSecurity.globalEncryptionKey = encryptionKey;
                tmpSecurity.authenticationKey = authenticationKey;
                tmpSecurity.createNewDedicatedKey();
                //Methods
                tmpSecurity.encrypt = SlimCryptoLibInterface.GCM.SimpleEncrypt;
                tmpSecurity.decrypt = SlimCryptoLibInterface.GCM.SimpleDecrypt;
                return tmpSecurity;
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
                return null;
            }
        }

        //Portata qui per DlmsUniTsPM1ItronStrategy
        public static byte[] GetSysT(string LDN)
        {
            return UNITSHelper.GetSysT(LDN) ?? new byte[8] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        }

        /// <summary>
        /// Calcola il Sistem Title in BigEndian (Serve solo per gli ITRON 169 vecchia versione)
        /// </summary>
        /// <param name="LDN"></param>
        /// <returns></returns>
        /// //Portata qui per DlmsUniTsPM1ItronStrategy
        public static byte[] GetSysT_BigEndian(string LDN)
        {
            byte[] result = GetSysT(LDN);
            //Manufacturer id SWAP (2 byte)
            (result[0], result[1]) = (result[1], result[0]);
            //Serial SWAP (4 byte)
            (result[2], result[3], result[4], result[5]) = (result[5], result[4], result[3], result[2]);
            //Version remain (1 byte only)
            //Type remain (1 byte only)
            return result;
        }

        #endregion SecurityMaterial




        #region Communication Wrappers
        public enum WrapperType
        {
            TCP,
            HDLC,
            NULL,
            TCP_ForTest,
        }


        /// <summary>
        /// Classe di supporto che si occupa di incapsulare la trama da spedire nel giusto protocollo
        /// </summary>
        protected Wrapper wrapper;

        //---------------------------------------------------------------------------------------------------------------------

        // Wrappers di comunicazione ------------------------------------------------------------------------------------------

        //protected bool ConnectWrapper()
        //{
        //    return wrapper.Connect();
        //}

        //protected bool ConnectWrapper(WrapperConnectParams connParams)
        //{
        //    wrapper.connectionParams = connParams;
        //    return wrapper.Connect();
        //}

        //--------------------------------------------------------------------------------------------

        /// <summary>
        /// Il device passato deve essere stato aperto e predisposto alla comunicazione prima di utilizzare il wrapper; la chiusura del device deve essere effettuata dopo avere terminato di usare il wrapper
        /// Il wrapper NON agisce sulle operazioni di apertura/chiusura del device
        /// </summary>
        protected abstract class Wrapper
        {
            public WrapperType TipoDelWrapper { get; protected set; }
            protected IBaseDevice WrapperDevice;
            public bool bConnected { get; /*protected*/ set; }
            //protected ushort usClient = ClientSAP_PublicClient;      //Valori di default
            //protected ushort usServer = ServerSAP_ManagementDevice;
            public WrapperConnector connectionParams;

            public string sErrorResult { get; protected set; }
            protected TraficMeter protocolTraficMeter;

            public Timeouts ActualTimeouts;
            protected Wrapper(IBaseDevice baseDevice, TraficMeter tm, WrapperConnector wc)
            {
                WrapperDevice = baseDevice;
                protocolTraficMeter = tm;
                connectionParams = wc;
            }

            public abstract void SetupEndPoints(ushort usClient, uint uiServer);
            public virtual bool Connect()
            {
                bConnected = true;
                return true;
            }
            public virtual void Disconnect()
            {
                bConnected = false;
            }
            public abstract MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse);

            public MeterCommunicationResult SendPreprotected(byte[] bytes)
            {
                return SendReceive(bytes, out byte[] pduResponse);
            }
        }

        /// <summary>
        /// Incapsulating into TCP frame
        /// </summary>
        protected class TCP_Wrapper : Wrapper
        {
            public TCP_Wrapper(IBaseDevice baseDevice, TraficMeter tm, WrapperConnector wc)
                : base(baseDevice, tm, wc)
            {
                base.TipoDelWrapper = WrapperType.TCP;
                ActualTimeouts = new Timeouts(DEFAULT_TIMEOUT_WAITING_TCP_HEADER, DEFAULT_TIMEOUT_WAITING_TCP_BODY);
            }

            public override void SetupEndPoints(ushort usClient, uint uiServer)
            {
                //Ignoro la serverAddrSize. Mi serve solo in HDLC
                connectionParams.usClient = usClient;
                connectionParams.uiServer = uiServer;
                if ((uiServer & 0xFFFF) != 0)
                {
                    LoggerManager.Warn("ID {0} - Physical server address {1} not used in TCP Wrapper", WrapperDevice.sHeaderLog, uiServer & 0xFFFF);
                    //Potrei lanciare una eccezione.
                }
            }

            public override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
            {
                if (pduRequest != null)
                {
                    Send(pduRequest);
                    protocolTraficMeter.Tx.Increment(1, pduRequest.Length + 8);
                }
                MeterCommunicationResult cr = Receive(out pduResponse);
                if (cr == MeterCommunicationResult.OK_OK)
                    protocolTraficMeter.Rx.Increment(1, pduResponse.Length + 8);
                return cr;
            }

            public void Send(byte[] pduRequest)
            {
                if (pduRequest != null)
                {
                    byte[] hdmlHeader = new byte[]
                    {
                    0x00, 0x01,                                                                                            //Versione
                    (byte)((connectionParams.usClient >> 8) & 0xff), (byte)(connectionParams.usClient & 0xff),             //Source                (Client)
                    (byte)((connectionParams.uiServer >> 24) & 0xff), (byte)(connectionParams.uiServer >> 16 & 0xff),      //Logical Destination   (Server)
                    (byte)((pduRequest.Length >> 8) & 0xff), (byte)(pduRequest.Length & 0xff)                              //Length
                    };

                    //if (pduRequest.Length + hdmlHeader.Length > NegotiatedMaxPduSize)
                    //    throw new Exception("Superata la dimensione massima negoziata della PDU");

                    byte[] pduFinalRequest = new byte[hdmlHeader.Length + pduRequest.Length];
                    Array.Copy(hdmlHeader, pduFinalRequest, hdmlHeader.Length);
                    Array.Copy(pduRequest, 0, pduFinalRequest, hdmlHeader.Length, pduRequest.Length);

                    //LoggerManager.Debug("ID {0} - Message being transmitted Header: {1} PDU: {2}", WrapperDevice.sHeaderLog, LogHelper.HexFormat(hdmlHeader), LogHelper.HexFormat(pduRequest));

                    WrapperDevice.Send(pduFinalRequest);
                }
            }
            public MeterCommunicationResult Receive(out byte[] byResponse)
            {
                int dlmsResponseLength;
                dlmsResponseLength = ReceiveTCPheader();
                if (dlmsResponseLength < 0)
                {
                    LoggerManager.Warn($"ID {WrapperDevice.sHeaderLog} - Timeout waiting answer");
                    sErrorResult = "Timeout waiting answer";
                    byResponse = null;
                    return MeterCommunicationResult.NOK_HostNotResponding;
                }
                if (dlmsResponseLength == 0)
                {
                    LoggerManager.Warn($"ID {WrapperDevice.sHeaderLog} - Disconnected from remote");
                    sErrorResult = "Disconnected from remote";
                    byResponse = null;
                    return MeterCommunicationResult.NOK_HostDisconnected; //§§1
                }

                byte[] dlmsResponseBuffer;
                int nRx;
                nRx = WrapperDevice.Receive(out dlmsResponseBuffer, dlmsResponseLength, ActualTimeouts.WAITING_BODY);

                if (nRx < dlmsResponseLength)
                {
                    LoggerManager.Warn($"ID {WrapperDevice.sHeaderLog} - Response length too small");
                    sErrorResult = "Response length too small";
                    byResponse = null;
                    return MeterCommunicationResult.NOK_HostNotResponding; //Era un malformed ma solitamente questa anomalia è dovuta ad un T.O.
                }

                byResponse = dlmsResponseBuffer;
                return MeterCommunicationResult.OK_OK;
            }
            private int ReceiveTCPheader()
            {
                const int TCPheaderLength = 8;
                int n;
                byte[] byTCPheader;
                n = WrapperDevice.Receive(out byTCPheader, TCPheaderLength, ActualTimeouts.WAITING_HEADER);
                if (n <= 0)
                    return n;
                int Version = GetVersion(byTCPheader);
                LoggerManager.Debug("ID {0} - Received TCP header: Version {1}, Source {2}, Destination {3}, Length {4}",
                                                                WrapperDevice.sHeaderLog,
                                                                Version,
                                                                (byTCPheader[2] << 8) + byTCPheader[3],
                                                                (byTCPheader[4] << 8) + byTCPheader[5],
                                                                (byTCPheader[6] << 8) + byTCPheader[7]);
                //La versione 256 (0x0101) è una introduzione Custom per consentire al NMRT di passare al RS l'indirizzo reale del dispositivo (rimuovibile con il PES5)
                if (Version != 1 && Version != 257)
                {
                    LoggerManager.Warn($"ID {WrapperDevice.sHeaderLog} - Unsupported TCP Wrapper structure");
                    return -1;
                }
                return (byTCPheader[TCPheaderLength - 2] << 8) + byTCPheader[TCPheaderLength - 1];
            }

            public static int GetVersion(byte[] data)
            {
                return (data[0] << 8) + data[1];
            }
        }

        protected class TCP_WrapperForTest : TCP_Wrapper
        {
            public TCP_WrapperForTest(IBaseDevice baseDevice, TraficMeter tm, WrapperConnector wc)
                : base(baseDevice, tm, wc) { }

            public MeterCommunicationResult ReceiveFT(out byte[] pduReceived)
            {
                MeterCommunicationResult cr = Receive(out pduReceived);
                if (cr == MeterCommunicationResult.OK_OK)
                    protocolTraficMeter.Rx.Increment(1, pduReceived.Length + 8);
                return cr;
            }

            public void SendFT(byte[] pduToSend)
            {
                Send(pduToSend);
                protocolTraficMeter.Tx.Increment(1, pduToSend.Length + 8);
            }

            public bool SetActualTimeouts(int ReceiveTimeout)
            {
                try
                {
                    ActualTimeouts = new Timeouts(TimeSpan.FromSeconds(ReceiveTimeout), TimeSpan.FromSeconds(ReceiveTimeout));
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Implementation of the HDLC protocol
        /// </summary>
        protected class HDLC_Wrapper : Wrapper
        {
            #region Accessori

            /// <summary>
            /// HDLC protocol states.
            /// </summary>
            public enum HDLCProtocolState
            {
                /// <summary>Normal Disconnected Mode.</summary>
                NDM,
                /// <summary>Normal Response Mode.</summary>
                NRM
            }

            /// <summary>
            /// Implementation of the HDLC frame.
            /// </summary>
            public class HDLCFrame
            {
                #region Constants

                const byte HDLCFrameFlag = (0x7E);
                const byte FrameTypeMask = (0xF0);
                const byte FrameTypeValue = (0xA0);
                const byte SegmentationMask = (0x8);
                const byte LengthMask = (0x7);

                #endregion

                #region Properties

                /// <summary>Frame kind.</summary>
                public FrameKind Kind { get; set; }

                /// <summary>Frame segmented.</summary>
                public bool Segmented { get; set; }

                /// <summary>Source address.</summary>
                public FrameAddress SrcAddress { get; set; }

                /// <summary>Destination address.</summary>
                public FrameAddress DstAddress { get; set; }

                /// <summary>Reply sequence number.</summary>
                public byte RSequenceNr { get; set; }

                /// <summary>Send sequence numbers.</summary>
                public byte SSequenceNr { get; set; }

                /// <summary>Final poll.</summary>
                public bool PollFinal { get; set; }

                /// <summary>Frame data.</summary>
                public MemoryStream Data { get; set; }

                #endregion

                #region Static data and helper methods

                static FrameAddress NullFrameAddress = new FrameAddress();

                static bool odd(int x)
                {
                    return ((x & 1) != 0);
                }

                static FrameAddress FrameBytesToFrameAddress(byte[] pduBytes, ref int index)
                {
                    FrameAddress _result;
                    _result.Size = 1;
                    while (!odd(pduBytes[index + _result.Size - 1]))
                        _result.Size++;
                    _result.Upper = 0;
                    _result.Lower = 0;
                    switch (_result.Size)
                    {
                        case 1:
                            _result.Upper = (ushort)(pduBytes[index] >> 1);
                            break;

                        case 2:
                            _result.Upper = (ushort)(pduBytes[index] >> 1);
                            _result.Lower = (ushort)(pduBytes[index + 1] >> 1);
                            break;

                        case 4:
                            _result.Upper = (ushort)(((pduBytes[index] >> 1) << 7) | (pduBytes[index + 1] >> 1));
                            _result.Lower = (ushort)(((pduBytes[index + 2] >> 1) << 7) | (pduBytes[index + 3] >> 1));
                            break;
                    }
                    index += _result.Size;
                    return _result;
                }

                static byte[] FrameAddressToByteStr(FrameAddress _frameAddress)
                {
                    byte[] _result = null;
                    switch (_frameAddress.Size)
                    {
                        case 1:
                            _result = new byte[] {
                            (byte)((_frameAddress.Upper << 1) | 1)
                        };
                            break;

                        case 2:
                            _result = new byte[] {
                            (byte)(_frameAddress.Upper << 1),
                            (byte)((_frameAddress.Lower << 1) | 1)
                        };
                            break;

                        case 4:
                            _result = new byte[] {
                            (byte)((_frameAddress.Upper >> 7) << 1),
                            (byte)((_frameAddress.Upper & 0x7F) << 1),
                            (byte)((_frameAddress.Lower >> 7) << 1),
                            (byte)(((_frameAddress.Lower & 0x7F) << 1) | 1)
                        };
                            break;
                        default:
                            break;
                    }
                    return _result;
                }

                #endregion

                #region Constructor

                /// <summary>
                /// Constructor.
                /// </summary>
                public HDLCFrame()
                {
                    Kind = FrameKind.Unknown;
                    Segmented = false;
                    SrcAddress = NullFrameAddress;
                    DstAddress = NullFrameAddress;
                    RSequenceNr = 0;
                    SSequenceNr = 0;
                    PollFinal = false;
                    Data = null;
                }

                #endregion

                #region Public methods

                /// <summary>
                /// Sets frame data members from a byte stream.
                /// </summary>
                /// <param name="pduBytes">The byte stream to unpack.</param>
                /// <exception cref="EzHdlcException">Thrown for any detected error.</exception>
                public void SetFromPduByteStr(byte[] pduBytes)
                {
                    int _index;
                    uint _length;
                    byte _control;
                    ushort _computedHCS, _frameHCS;

                    if (pduBytes.Length < 3)
                        this.ThrowFrameException("Illegal length " + pduBytes.Length.ToString());

                    if (pduBytes[0] != HDLCFrameFlag)
                        this.ThrowFrameException("Illegal opening flag");

                    if ((pduBytes[1] & FrameTypeMask) != FrameTypeValue)
                        this.ThrowFrameException("Illegal frame type");

                    this.Segmented = ((pduBytes[1] & SegmentationMask) == SegmentationMask);
                    _length = (uint)(((pduBytes[1]) & LengthMask) * 256 + pduBytes[2]);

                    if (_length != (pduBytes.Length - 2))
                        ThrowFrameException("Illegal length " + _length.ToString());

                    _index = 3;
                    this.DstAddress = HDLCFrame.FrameBytesToFrameAddress(pduBytes, ref _index);
                    this.SrcAddress = HDLCFrame.FrameBytesToFrameAddress(pduBytes, ref _index);

                    _control = pduBytes[_index++];
                    if ((_control & 1) == 0)
                    {
                        this.Kind = FrameKind.I;
                        this.SSequenceNr = (byte)((_control >> 1) & 7);
                        this.RSequenceNr = (byte)((_control >> 5) & 7);
                    }
                    else
                    {
                        switch (_control & 0xF)
                        {
                            case 1:
                                this.Kind = FrameKind.RR;
                                this.RSequenceNr = (byte)((_control >> 5) & 7);
                                break;

                            case 5:
                                this.Kind = FrameKind.RNR;
                                this.RSequenceNr = (byte)((_control >> 5) & 7);
                                break;

                            default:
                                switch (_control & 0xEF)
                                {
                                    case 0x83:
                                        this.Kind = FrameKind.SNRM;
                                        break;

                                    case 0x43:
                                        this.Kind = FrameKind.DISC;
                                        break;

                                    case 0x63:
                                        this.Kind = FrameKind.UA;
                                        break;

                                    case 0xF:
                                        this.Kind = FrameKind.DM;
                                        break;

                                    case 0x87:
                                        this.Kind = FrameKind.FRMR;
                                        break;

                                    case 0x3:
                                        this.Kind = FrameKind.UI;
                                        break;

                                    default:
                                        this.ThrowFrameException("Illegal frame kind");
                                        break;
                                }
                                break;
                        }
                    }

                    this.PollFinal = (_control & 0x10) != 0;

                    _computedHCS = CRC16_HDLC.Crc.Calculate(pduBytes, 1, _index - 1);
                    _frameHCS = (ushort)((pduBytes[_index + 1] << 8) | pduBytes[_index]);

                    if (_computedHCS != _frameHCS)
                        this.ThrowFrameException("Illegal HCS");

                    _index += 2;

                    // Do we have data
                    if (pduBytes.Length > (_index + 2))
                    {
                        // Yes
                        //Data = PduByteStr.substr(Index, PduByteStr.Length - Index - 3);
                        this.Data = new MemoryStream();
                        this.Data.Write(pduBytes, _index, pduBytes.Length - _index - 3);

                        _index += (int)this.Data.Length;
                        _computedHCS = CRC16_HDLC.Crc.Calculate(pduBytes, 1, pduBytes.Length - 4);
                        _frameHCS = (ushort)((pduBytes[_index + 1] << 8) | pduBytes[_index]);
                        if (_computedHCS != _frameHCS)
                            this.ThrowFrameException("Illegal FCS");
                        _index += 2;
                    }
                    else
                    {
                        this.Data = null;
                    }
                    if (pduBytes[_index] != HDLCFrameFlag)
                        this.ThrowFrameException("Illegal closing flag");
                }

                /// <summary>
                /// Gets a byte stream for the frame.
                /// </summary>
                /// <returns>The byte stream of the packed frame.</returns>
                /// <exception cref="EzHdlcException">Thrown for any detected error.</exception>
                public byte[] GetPDUByteStream()
                {
                    MemoryStream _result = new MemoryStream();
                    byte[] _srcAddrStr = null;
                    byte[] _dstAddrStr = null;
                    byte _control = 0;
                    ushort _formatField, w;

                    _result.WriteByte(HDLCFrameFlag);                    // aru

                    _srcAddrStr = HDLCFrame.FrameAddressToByteStr(SrcAddress);
                    _dstAddrStr = HDLCFrame.FrameAddressToByteStr(DstAddress);
                    _formatField = HDLCFrame.FrameTypeValue << 8;
                    if (Segmented)
                        _formatField += (HDLCFrame.SegmentationMask << 8);
                    if (Data != null)
                        _formatField |= (ushort)((_srcAddrStr.Length + _dstAddrStr.Length + this.Data.Length + 7) & 0x7FF);
                    else
                        _formatField |= (ushort)((_srcAddrStr.Length + _dstAddrStr.Length + 5) & 0x7FF);
                    switch (Kind)
                    {
                        case FrameKind.I:
                            _control = (byte)((this.RSequenceNr << 5) + (this.SSequenceNr << 1));
                            break;

                        case FrameKind.RR:
                            _control = (byte)((this.RSequenceNr << 5) + 1);
                            break;

                        case FrameKind.RNR:
                            _control = (byte)((this.RSequenceNr << 5) + 5);
                            break;

                        case FrameKind.SNRM:
                            _control = 0x83;
                            break;

                        case FrameKind.DISC:
                            _control = 0x43;
                            break;

                        case FrameKind.UA:
                            _control = 0x63;
                            break;

                        case FrameKind.DM:
                            _control = 0xF;
                            break;

                        case FrameKind.FRMR:
                            _control = 0x87;
                            break;

                        case FrameKind.UI:
                            _control = 0x3;
                            break;

                    }
                    if (PollFinal)
                        _control |= 0x10;

                    _result.WriteByte((byte)(_formatField >> 8));
                    _result.WriteByte((byte)(_formatField & 0xff));

                    _result.Write(_dstAddrStr, 0, _dstAddrStr.Length);
                    _result.Write(_srcAddrStr, 0, _srcAddrStr.Length);
                    _result.WriteByte(_control);

                    //w = HDLCFrame.GetChecksum(_result.GetBuffer(), 1, (int)_result.Length - 1);       // aru '1' because HDLCFrameFlag 
                    //_result.WriteByte((byte)(w >> 8));
                    //_result.WriteByte((byte)(w & 0xff));
                    w = CRC16_HDLC.Crc.Calculate(_result.GetBuffer(), 1, (int)_result.Length - 1);       // aru '1' because HDLCFrameFlag 
                    _result.WriteByte((byte)(w & 0xff));
                    _result.WriteByte((byte)(w >> 8));
                    if (this.Data != null)
                    {
                        _result.Write(this.Data.GetBuffer(), 0, (int)this.Data.Length);
                        //w = GetChecksum(_result.GetBuffer(), 1, (int)_result.Length - 1);   // aru '1' because HDLCFrameFlag 
                        //_result.WriteByte((byte)(w >> 8));
                        //_result.WriteByte((byte)(w & 0xff));
                        w = CRC16_HDLC.Crc.Calculate(_result.GetBuffer(), 1, (int)_result.Length - 1);   // aru '1' because HDLCFrameFlag 
                        _result.WriteByte((byte)(w & 0xff));
                        _result.WriteByte((byte)(w >> 8));
                    }
                    //Result = char(HDLCFrameFlag) + Result + char(HDLCFrameFlag);      // aru HDLCFrameFlag allready in stream
                    _result.WriteByte(HDLCFrameFlag);


                    return _result.ToArray();
                }

                #endregion

                #region Private methods

                /// <summary>
                /// Throw a EzHdlcException.
                /// </summary>
                /// <param name="message"></param>
                void ThrowFrameException(string message)
                {
                    //throw new EzHdlcException(message, EzHdlcExceptionKind.Frame);
                    throw new FormatException(message);
                }

                #endregion

                #region Auxilliary types

                /// <summary>
                /// Frame address structure.
                /// </summary>
                public struct FrameAddress
                {
                    /// <summary>Upper address.</summary>
                    public ushort Upper;

                    /// <summary>Lower address.</summary>
                    public ushort Lower;

                    /// <summary>Address size.</summary>
                    public int Size;

                    /// <summary>
                    /// Initialize a FrameAddress structure.
                    /// </summary>
                    /// <param name="upper">Upper address.</param>
                    /// <param name="lower">Lower address.</param>
                    /// <param name="size">Address size.</param>
                    public FrameAddress(ushort upper, ushort lower, int size)
                    {
                        Upper = upper;
                        Lower = lower;
                        Size = size;
                    }

                    public override string ToString()
                    {
                        return string.Format("Upper: 0x{0:x4}, Lower: 0x{1:x4}, Size: {2}", Upper, Lower, Size);
                    }
                }

                /// <summary>
                /// Frame kinds.
                /// </summary>
                public enum FrameKind
                {
                    /// <summary>Unknown frame.</summary>
                    Unknown,
                    /// <summary>Numbered information (I) frame.</summary>
                    I,
                    /// <summary>Receive not ready (RNR) command and response.</summary>
                    RNR,
                    /// <summary>Receive ready (RR) command and response.</summary>
                    RR,
                    /// <summary>Disconnect (DISC) command.</summary>
                    DISC,
                    /// <summary>Disconnected mode (DM) response.</summary>
                    DM,
                    /// <summary>Frame reject (FRMR) response.</summary>
                    FRMR,
                    /// <summary>Set normal response mode (SNRM) command.</summary>
                    SNRM,
                    /// <summary>Unnumbered acknowledge (UA) response.</summary>
                    UA,
                    /// <summary>Unnumbered information (UI) command and response.</summary>
                    UI
                }


                #endregion
            }

            /// <summary>
            /// Delegate for sent/received stream callback.
            /// </summary>
            /// <param name="stream">Stream sent/received.</param>
            /// <remarks>The object type of stream is 'byte[]' for binary stream which is the normal case;
            /// and 'string' for informational messages.
            /// </remarks> 
            /// <example>
            /// Implementation example:
            /// <code>
            ///     protected void OnSentStream(object stream)
            ///     {
            ///         if (stream.GetType() == typeof(byte[]))
            ///             Console.WriteLine("CB_S: " + ICube.EzHdlc.Utils.BytesToHexString((byte[])stream));
            ///         else
            ///             Console.WriteLine("CB_S: " + (string)stream);
            ///     }
            /// </code>
            /// </example>
            public delegate void SentReceivedStreamDelegate(object stream);

            /// <summary>
            /// Delegate for protocol state change callback.
            /// </summary>
            /// <param name="state">The new state.</param>
            public delegate void StateChangeDelegate(HDLCProtocolState state);

            #endregion

            #region Constants

            const long TicksToMilliSeconds = 10000L; // a tick is expressed in 100-nanosocond units
            //protected const int DefaultResponseTimeout = 1500;
            const int DefaultInterFrameTimeOut = 40;
            const int DefaultWindowSize = 1;
            const int DefaultInfoFieldLength = 128;
            //const int DefaultInactivityTimeout = 4000; // ms

            #endregion

            #region Properties

            /// <summary>
            /// IChannel used for the communication with the Server.
            /// </summary>
            //public BaseDevice Channel { get; private set; } //TODO (Simone) Privato non sarebbe meglio????

            ///// <summary>
            ///// Returns the channel ID. (i.e. COM1, TCP:192.168.1.2:1001, ...)
            ///// </summary>
            //public string ChannelID
            //{
            //    //get { return this.Channel.Address; }
            //    get { return base.baseDevice.Address; }
            //}

            /// <summary>
            /// Callback called when a frame is received from the server.
            /// </summary>
            public SentReceivedStreamDelegate OnReceivedStream { get; set; }

            /// <summary>
            /// Callback called when the HDLC state changes from NDM (Normal Disconnected Mode)
            /// to NRM (Normal Response Mode) and vice versa.
            /// </summary>
            public StateChangeDelegate OnStateChanged { get; set; }

            /// <summary>
            /// Delay in ms that the client-HDLC layer waits for the server's response after having sent
            /// a frame to the server
            /// </summary>
            //public int ResponseTimeout { get; set; }

            /// <summary>
            /// Period in ms with which the HDLC layer polls the server in order to keep the connection alive.
            /// </summary>
            //public int InactivityTimeout { get; set; }

            /// <summary>
            /// Period in ms between the sending of a DISC frame and the transition to the Normal Disconnect Mode state.
            /// </summary>
            public int DISCToNDMTimeout { get; set; }

            /// <summary>
            /// Client address.
            /// </summary>
            private HDLCFrame.FrameAddress LocalAddress { get; set; }

            /// <summary>
            /// Server, meter address.
            /// </summary>
            private HDLCFrame.FrameAddress RemoteAddress { get; set; }

            /// <summary>
            /// HDLC state.
            /// </summary>
            public HDLCProtocolState State
            {
                get { return state_; }
                private set
                {
                    if (state_ != value)
                    {
                        state_ = value;
                        if (state_ == HDLCProtocolState.NDM)
                            Thread.Sleep(DISCToNDMTimeout);
                        if (OnStateChanged != null)
                            OnStateChanged(state_);
                    }
                }
            }

            private uint maxAttempts = 3;
            public uint MaxAttempts
            {
                set
                {
                    if (value == maxAttempts)
                    {
                        LoggerManager.Debug("Device at {0} - Confirming HDLC retransmissions number [{1}]", WrapperDevice.sHeaderLog, maxAttempts);
                    }
                    else
                    {
                        LoggerManager.Debug("Device at {0} - Changing HDLC retransmissions number from [{1}] to [{2}]", WrapperDevice.sHeaderLog, maxAttempts, value);
                        maxAttempts = value;
                    }
                }
            }

            #endregion

            #region Private data members

            private HDLCProtocolState state_;
            //private string channelID_;

            //private Thread pollingThread_;
            //private bool pollingThreadTerminate_;
            private long lastSendTick_;
            private object criticalSection_;

            private uint maxInfoFieldLengthTransmit_, maxInfoFieldLengthReceive_;
            private uint windowSizeTransmit_, windowSizeReceive_;
            private byte SSN_, RSN_;

            private byte[] LLCRequestPrefix_ = new byte[] { 0xE6, 0xE6, 0xFF }; // FF will be replaced by null
            private byte[] LLCResponsePrefix_ = new byte[] { 0xE6, 0xE7, 0x0 };

            #endregion

            #region Constructors

            /// <summary>
            /// Creates a new instance of the HDLProtocol class.
            /// </summary>
            /// <param name="channel">The channel for the communication with the meter.</param>
            /// <param name="hdlcParameters">HDLC parameters to use.</param>
            public HDLC_Wrapper(IBaseDevice baseDevice, TraficMeter tm, WrapperConnector wc)
                : base(baseDevice, tm, wc)
            {
                ActualTimeouts = new Timeouts(DEFAULT_TIMEOUT_WAITING_HDLC, DEFAULT_TIMEOUT_WAITING_HDLC);
                base.TipoDelWrapper = WrapperType.HDLC;
                this.state_ = HDLCProtocolState.NDM;

                this.criticalSection_ = new object();

                UpdateEndPoints(connectionParams.usClient, connectionParams.uiServer);

                this.DISCToNDMTimeout = 0;
                MaxAttempts = ((HDLC_Connector)connectionParams).hdlcMaxAttempts;
            }

            #endregion

            #region Public methods

            /// <summary>
            /// Il cambio degli estremi della connessione provovca la chiusura della connessione eventualmente aperta e la sua successiva riapertura
            /// </summary>
            /// <remarks>
            /// Forse era meglio semplicemente segnalare errore il tentativo di cambio estremi a connessione aperta
            /// </remarks>
            /// <param name="usClient">Sorce</param>
            /// <param name="usServer">Destination</param>
            public override void SetupEndPoints(ushort usClient, uint uiServer)
            {
                if (connectionParams.usClient == usClient && connectionParams.uiServer == uiServer)
                    return;
                bool bReopenRequired = false;
                if (bConnected)
                {
                    Disconnect();
                    bReopenRequired = true;
                }
                UpdateEndPoints(usClient, uiServer);
                if (bReopenRequired)
                    Connect();
            }

            private void UpdateEndPoints(ushort usClient, uint uiServer)
            {
                HDLCFrame.FrameAddress tmp;

                //Client
                if (connectionParams.usClient != usClient || this.LocalAddress.Size == 0)
                {
                    tmp = this.LocalAddress;
                    this.LocalAddress = new HDLCFrame.FrameAddress(usClient, 0, 1);  //Lower part unused with 1 byte addressing
                    LoggerManager.Debug("Device at {0} - Changing HDLC Local Address  from [{1}] to [{2}]", WrapperDevice.sHeaderLog, tmp, LocalAddress);
                    connectionParams.usClient = usClient;
                }
                else
                    LoggerManager.Debug("Device at {0} - No change in HDLC  Local Address  [{1}]", WrapperDevice.sHeaderLog, LocalAddress);

                //Server
                if (connectionParams.uiServer != uiServer || this.RemoteAddress.Size == 0)
                {
                    ushort usUpperServer = 0;
                    ushort usLowerServer = 0;

                    switch (((HDLC_Connector)connectionParams).serverAddrSize)
                    {
                        case 1:
                            if ((uiServer >> 24) != 0)
                                LoggerManager.Error("Id {0} - Server logical device address truncated to 8 bit");
                            if ((uiServer & 0xFFFF) != 0)
                                LoggerManager.Warn("Id {0} - Server physical device address not used in 1 byte size addressing");
                            usUpperServer = (byte)(uiServer >> 16);
                            usLowerServer = 0;
                            break;
                        case 2:
                            if ((uiServer >> 24) != 0)
                                LoggerManager.Error("Id {0} - Server logical device address truncated to 8 bit");
                            if ((uiServer & 0xFF00) != 0)
                                LoggerManager.Error("Id {0} - Server physical device address truncated to 8 bit");
                            //usUpperServer = (ushort)uiServer;
                            //usLowerServer = 0;
                            usUpperServer = (ushort)((uiServer & 0x00FF0000) >> 16);
                            usLowerServer = (ushort)(uiServer & 0x000000FF);
                            break;
                        case 4:
                            usUpperServer = (ushort)((uiServer & 0xFFFF0000) >> 16);
                            usLowerServer = (ushort)(uiServer & 0x0000FFFF);
                            break;
                        default:
                            LoggerManager.Error("Invalid address size {0}", ((HDLC_Connector)connectionParams).serverAddrSize);
                            //Potrei lanciare una eccezione
                            break;
                    }
                    tmp = this.RemoteAddress;
                    this.RemoteAddress = new HDLCFrame.FrameAddress(usUpperServer, usLowerServer, ((HDLC_Connector)connectionParams).serverAddrSize);
                    LoggerManager.Debug("Device at {0} - Changing HDLC Remote Address from [{1}] to [{2}]", WrapperDevice.sHeaderLog, tmp, RemoteAddress);
                    connectionParams.uiServer = uiServer;
                }
                else
                    LoggerManager.Debug("Device at {0} - No change in HDLC Remote Address  [{1}]", WrapperDevice.sHeaderLog, RemoteAddress);
            }

            /// <summary>
            /// Connects the HDLC channel to the server.
            /// </summary>
            /// <remarks>The channel is opened; if it is provided, it should be open.</remarks>
            /// <exception cref="EzHdlcException">Thrown for any detected error.</exception>
            public override bool Connect()
            {
                LoggerManager.Debug("ID {0} - Connecting HDLC", WrapperDevice.sHeaderLog);

                HDLCFrame _frame = new HDLCFrame();
                MemoryStream _response = new MemoryStream();

                // Build a SNRM frame
                _frame.Kind = HDLCFrame.FrameKind.SNRM;
                _frame.SrcAddress = LocalAddress;
                _frame.DstAddress = RemoteAddress;
                _frame.PollFinal = true; // poll

                //Devo riempire lo stream Data con i valori ricevuti nella connect
                if (connectionParams != null)
                {
                    fillSNRMFrameData(ref _frame, (HDLC_Connector)connectionParams);
                }
                lock (this.criticalSection_)
                {
                    bool b = false;
                    for (int i = 0; i < 2; i++)
                    {
                        b = this.SendReceiveBytes(_frame.GetPDUByteStream(), _response);
                        if (b || _response.Length > 0)
                        {
                            break;
                        }
                    }
                    if (!b)
                    {
                        sErrorResult = "invalid response to SNRM";
                        return false;
                    }
                    if (_response.Length == 0)
                    {
                        //this.ThrowHDLCException("No response to SNRM");
                        sErrorResult = "No response to SNRM";
                        return false;
                    }
                    _frame.SetFromPduByteStr(_response.GetBuffer());

                    if (_frame.Kind == HDLCFrame.FrameKind.UA)
                    {
                        this.maxInfoFieldLengthTransmit_ = DefaultInfoFieldLength;
                        this.maxInfoFieldLengthReceive_ = DefaultInfoFieldLength;
                        this.windowSizeTransmit_ = DefaultWindowSize;
                        this.windowSizeReceive_ = DefaultWindowSize;
                        if (_frame.Data != null)
                        {
                            // Extract the negotiable parameters
                            _frame.Data.Position = 3; // Skip Format identifier, group identifier and group length
                            while (_frame.Data.Position < _frame.Data.Length)
                            {
                                switch (_frame.Data.ReadByte())
                                {
                                    case 5:
                                        this.maxInfoFieldLengthReceive_ = this.ReadDataInteger(_frame.Data);
                                        break;

                                    case 6:
                                        this.maxInfoFieldLengthTransmit_ = this.ReadDataInteger(_frame.Data);
                                        break;

                                    case 7:
                                        this.windowSizeReceive_ = this.ReadDataInteger(_frame.Data);
                                        break;

                                    case 8:
                                        this.windowSizeTransmit_ = this.ReadDataInteger(_frame.Data);
                                        break;

                                    default:
                                        //this.ThrowHDLCException("Illegal UA data");
                                        sErrorResult = "Illegal UA data";
                                        return false;
                                }
                            }
                        }
                        this.RSN_ = 0;
                        this.SSN_ = 0;
                        this.State = HDLCProtocolState.NRM;
                    }
                    else
                    {
                        //this.ThrowHDLCException("Unexpected response to SNRM frame");
                        sErrorResult = "Unexpected response to SNRM frame";
                        return false;
                    }
                    bConnected = true;
                } // lock
                //if (this.InactivityTimeout != 0)
                //{
                //    this.StartPollingThread();
                //}
                LoggerManager.Debug("ID {0} - Connecting success", WrapperDevice.sHeaderLog);
                return true;
            }

            /// <summary>
            /// Disconnects the HDLC channel from the server.
            /// <exception cref="EzHdlcException">Thrown for any detected error.</exception>
            /// </summary>
            public override void Disconnect()
            {
                if (bConnected == false)
                    return;
                LoggerManager.Debug("ID {0} - Disconnecting HDLC", WrapperDevice.sHeaderLog);
                //if (this.pollingThread_ != null)
                //{
                //    this.StopPollingThread();
                //}

                //TODO (Simone) questa condizione è necessaria se si desidera implementare la Dispose. Se la EndSession è stata regolarmente 
                //effettuata NON deve essere inviato nuovamente il Frame di disconnessione [Credo :-)]
                //if (this.Channel.IsOpen)
                {
                    HDLCFrame _frame = new HDLCFrame();
                    MemoryStream _response = new MemoryStream();


                    // Build a DISC frame
                    _frame.Kind = HDLCFrame.FrameKind.DISC;
                    _frame.SrcAddress = LocalAddress;
                    _frame.DstAddress = RemoteAddress;
                    _frame.PollFinal = true; // poll

                    lock (this.criticalSection_)
                    {
                        this.SendReceiveBytes(_frame.GetPDUByteStream(), _response);
                        this.State = HDLCProtocolState.NDM;
                    }
                }
                bConnected = false;
            }

            /// <summary>
            /// Sends bytes to the server and then receives bytes from the server. 
            /// </summary>
            /// <param name="pduRequest">Byte stream to be send to the server. </param>
            /// <param name="pduResponse">MemoryStream for the received bytes. </param>
            /// <exception cref="EzHdlcException">Thrown for any detected error.</exception>
            public override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
            {
                pduResponse = null;
                MemoryStream msTempData = new MemoryStream();
                int _sentQty;
                HDLCFrame _outFrame = new HDLCFrame();
                HDLCFrame _inFrame = new HDLCFrame();
                bool _remoteReady, _done;
                MemoryStream _response = new MemoryStream();
                int maxNumOfConsecutiveRR = 0;

                _sentQty = 0;
                _remoteReady = true;
                _done = false;
                bool bSendResult = false;
                lock (this.criticalSection_)
                {
                    do
                    {
                        // SEND
                        // We either send an I or RR frame
                        // Is the remote station ready?
                        if (_remoteReady)
                        {
                            // Yes
                            // Do we have more data to send?

                            //Modifica per consentire il riascolto in caso di ricezione di un pacchetto indesiderato (non devo spedire nulla di nuovo)
                            if (pduRequest != null)
                            {
                                if (_sentQty < pduRequest.Length)
                                {
                                    maxNumOfConsecutiveRR = 0;
                                    _outFrame.Kind = HDLCFrame.FrameKind.I;
                                    _outFrame.SrcAddress = LocalAddress;
                                    _outFrame.DstAddress = RemoteAddress;
                                    _outFrame.RSequenceNr = RSN_;
                                    _outFrame.SSequenceNr = SSN_;
                                    _outFrame.PollFinal = true;
                                    if (_sentQty == 0)
                                    {   // It is the first frame, put out the LLC prefix
                                        _outFrame.Data = new MemoryStream();
                                        _outFrame.Data.Write(LLCRequestPrefix_, 0, LLCRequestPrefix_.Length);
                                        _outFrame.Data.GetBuffer()[2] = 0; // Replace 0xFF by 0x00
                                    }
                                    else
                                    {
                                        _outFrame.Data.SetLength(0);
                                    }

                                    while ((_sentQty < pduRequest.Length) &&
                                      (_outFrame.Data.Length < maxInfoFieldLengthTransmit_))
                                    {
                                        _outFrame.Data.WriteByte(pduRequest[_sentQty++]);
                                    }

                                    _outFrame.Segmented = (pduRequest.Length - _sentQty) > 0;
                                    if (SSN_ == 7)
                                        SSN_ = 0;
                                    else
                                        SSN_++;
                                    //Spostata sotto
                                    //bSendResult = SendReceiveBytes(_outFrame.GetPDUByteStream(), _response);
                                }
                                else
                                {
                                    _outFrame.Kind = HDLCFrame.FrameKind.RR;
                                    _outFrame.Segmented = false;
                                    _outFrame.SrcAddress = LocalAddress;
                                    _outFrame.DstAddress = RemoteAddress;
                                    _outFrame.RSequenceNr = RSN_;
                                    _outFrame.SSequenceNr = SSN_;
                                    _outFrame.PollFinal = true;
                                    _outFrame.Data = null;
                                    //Spostata sotto
                                    //bSendResult = SendReceiveBytes(_outFrame.GetPDUByteStream(), _response);
                                    maxNumOfConsecutiveRR++;
                                    if (maxNumOfConsecutiveRR >= 5)
                                    {
                                        _done = true;
                                    }
                                }
                            }
                        }
                        else
                        {
                            // No, wait for it
                            _outFrame.Kind = HDLCFrame.FrameKind.RR;
                            _outFrame.Segmented = false;
                            _outFrame.SrcAddress = LocalAddress;
                            _outFrame.DstAddress = RemoteAddress;
                            _outFrame.RSequenceNr = RSN_;
                            _outFrame.SSequenceNr = SSN_;
                            _outFrame.PollFinal = true;
                            _outFrame.Data = null;
                            //Spostata sotto
                            //bSendResult = SendReceiveBytes(_outFrame.GetPDUByteStream(), _response);
                        }
                        // RECEIVE
                        //Modifica inserita il 24/10/13 per permettere alcune retry nell'invio del RR. Non dovrebbe creare problemi nella ritrasmissione degli I
                        for (int i = 1; i <= maxAttempts; i++)
                        {
                            bSendResult = SendReceiveBytes(_outFrame.GetPDUByteStream(), _response);
                            if (_response.Length != 0 && bSendResult)
                                break;
                            LoggerManager.Debug("ID {0} - Error in frame n.{1} - Failed try {2} of {3}", WrapperDevice.sHeaderLog, RSN_, i, maxAttempts);
                            PourOutDevice();
                        }
                        //Se dopo 3 tentativi ancora le cose non sono a posto genero l'errore definitivo ed esco dal metodo
                        //Fine modifiche
                        // Which answer did we get?
                        if (_response.Length == 0)
                        {
                            //ThrowHDLCException("no response");
                            sErrorResult = "no response";
                            return MeterCommunicationResult.NOK_HostNotResponding;
                        }
                        if (bSendResult == false)
                        {
                            //ThrowHDLCException("no response");
                            sErrorResult = "invalid packet";
                            return MeterCommunicationResult.NOK_MalformedPacket;
                        }
                        // See what kind of response we got.
                        // Set the frame fields with the received data
                        _inFrame.SetFromPduByteStr(_response.GetBuffer());

                        switch (_inFrame.Kind)
                        {
                            case HDLCFrame.FrameKind.I:
                                // We receive an I, it is only allowed if we had sent everything we had to.
                                if (pduRequest != null && _sentQty < pduRequest.Length)
                                {
                                    //ThrowHDLCException("unexpected I frame");
                                    sErrorResult = "unexpected I frame";
                                    return MeterCommunicationResult.NOK_MalformedPacket;
                                }
                                if (_inFrame.SSequenceNr != RSN_)
                                {
                                    //ThrowHDLCException("IS synch lost");
                                    sErrorResult = "IS synch lost";
                                    return MeterCommunicationResult.NOK_MalformedPacket;
                                }
                                if (_inFrame.RSequenceNr != SSN_)
                                {
                                    //ThrowHDLCException("IR synch lost");
                                    sErrorResult = "IR synch lost";
                                    return MeterCommunicationResult.NOK_MalformedPacket;
                                }
                                if (RSN_ == 7)
                                    RSN_ = 0;
                                else
                                    RSN_++;
                                msTempData.Write(_inFrame.Data.GetBuffer(), 0, (int)_inFrame.Data.Length);
                                _done = !_inFrame.Segmented;
                                break;

                            case HDLCFrame.FrameKind.RR:
                                if (_inFrame.RSequenceNr != SSN_)
                                {
                                    // No, we don't implement recovery
                                    //ThrowHDLCException("RRR synch lost");
                                    sErrorResult = "RRR synch lost";
                                    return MeterCommunicationResult.NOK_MalformedPacket;
                                }
                                _remoteReady = true;
                                break;

                            case HDLCFrame.FrameKind.RNR:
                                if (_inFrame.RSequenceNr != SSN_)
                                {
                                    // No, we don't implement recovery
                                    //ThrowHDLCException("RNR synch lost");
                                    sErrorResult = "RNR synch lost";
                                    return MeterCommunicationResult.NOK_MalformedPacket;
                                }
                                _remoteReady = false;
                                break;

                            default:
                                //ThrowHDLCException("Unexpected frame kind");
                                sErrorResult = "Unexpected frame kind";
                                return MeterCommunicationResult.NOK_MalformedPacket;
                        }
                    } while (!_done);

                    // Checkout that the received data has the LLCPrefix and remove it
                    if ((msTempData.Length < 3) || (msTempData.GetBuffer()[0] != LLCResponsePrefix_[0]) || (msTempData.GetBuffer()[1] != LLCResponsePrefix_[1]) || (msTempData.GetBuffer()[2] != LLCResponsePrefix_[2]))
                    {
                        // No LLC prefix, claim
                        //ThrowHDLCException("LLC prefix missing in Response");
                        sErrorResult = "LLC prefix missing in Response";
                        return MeterCommunicationResult.NOK_MalformedPacket;
                    }
                    // remove it
                    //DataReceived.erase(0, 3);
                    int iNewSize = (int)msTempData.Length - 3;
                    pduResponse = new byte[iNewSize];
                    Array.Copy(msTempData.GetBuffer(), 3, pduResponse, 0, iNewSize);
                } // lock
                return MeterCommunicationResult.OK_OK;
            }

            #endregion

            #region Private methods

            /// <summary>
            /// Svuota il device di eventuali byte ricevuti
            /// </summary>
            private void PourOutDevice()
            {
                WrapperDevice.DiscardInBuffer(5);
            }

            private bool SendReceiveBytes(byte[] bytesToSend, MemoryStream bytesReceived)
            {
                WrapperDevice.Send(bytesToSend);
                protocolTraficMeter.Tx.Increment(1, bytesToSend.Length);
                //LoggerManager.Debug("Message sent {0}", LogHelper.HexFormat(bytesToSend));
                lastSendTick_ = DateTime.Now.Ticks;
                bytesReceived.SetLength(0);

                // * Simone ma COME FA a funzionare???? HDLC non si basa sui delimitatori del frame??? Da dove esce fuori la dimensione del frame??
                // * Risposta: HDLC frame format type 3 as defined in Annex H.4 of ISO/IEC 13239 (Vd 8.4 del Green Book)
                // * Davide: inserito un loop di ricerca dello start tag. Sulla seriale è capitato di ricevere trash bytes in testa
                byte[] byRx;
                int skipMax = 1024;     // Per non rimanere per sempre a leggere nel caso di malfunzionamenti
                bool tagfound = false;
                while (!tagfound)
                {
                    if (WrapperDevice.Receive(out byRx, 1, ActualTimeouts.WAITING_HEADER) != 1
                        || skipMax == 0)
                    {
                        LoggerManager.Warn($"ID {WrapperDevice.sHeaderLog} - HDLC delimiter not found: byRx[0]: {byRx[0]}");
                        return false;
                    }
                    --skipMax;

                    if (byRx[0] == 0x7E)
                    {
                        bytesReceived.Write(byRx, 0, 1);
                        tagfound = true;
                    }
                }

                if (WrapperDevice.Receive(out byRx, 2, ActualTimeouts.WAITING_HEADER) != 2)
                    return false;

                bytesReceived.Write(byRx, 0, 2);
                int _expectedSize = ((byRx[0] & 0x0007) * 256 + byRx[1] + 2) - 3;
                if (WrapperDevice.Receive(out byRx, _expectedSize, ActualTimeouts.WAITING_BODY) != _expectedSize)
                    return false;
                bytesReceived.Write(byRx, 0, _expectedSize);
                protocolTraficMeter.Rx.Increment(1, _expectedSize + 3);
                bytesReceived.Capacity = (int)bytesReceived.Length;
                return true;
            }

            uint ReadDataInteger(MemoryStream s)
            {
                int _res = 0;
                switch (s.ReadByte())
                {
                    case 1:
                        _res = s.ReadByte();
                        break;
                    case 2:
                        _res = (s.ReadByte() << 8) + s.ReadByte();
                        break;
                    case 4:
                        _res = (s.ReadByte() << 24) + (s.ReadByte() << 16) + (s.ReadByte() << 8) + s.ReadByte();
                        break;
                }
                return (uint)_res;
            }

            private void fillSNRMFrameData(ref HDLCFrame frame, HDLC_Connector connParams)
            {
                //Verifico che ci sia almeno uno dei parametri 
                bool isAnyValue = connParams.maxTxInfoFieldLen.HasValue || connParams.maxRxInfoFieldLen.HasValue || connParams.txWindowSize.HasValue || connParams.rxWindowSize.HasValue;
                if (isAnyValue)
                {
                    //byte[] buffer = new byte[4];
                    byte[] buffer;
                    if (frame.Data == null)
                    {
                        frame.Data = new MemoryStream();
                        buffer = new byte[] { 0x81, 0x80, 0x14 };
                        frame.Data.Write(buffer, 0, 3);

                        if (connParams.maxTxInfoFieldLen.HasValue)
                        {
                            buffer = new byte[2];
                            buffer[0] = 0x05;  //Indicativo del parametro max tx info len
                            buffer[1] = 0x02;  //Lunghezza del parametro
                            frame.Data.Write(buffer, 0, 2);

                            buffer = BitConverter.GetBytes(UintHelper.SwapUshort(connParams.maxTxInfoFieldLen.Value));
                            frame.Data.Write(buffer, 0, 2);
                        }

                        if (connParams.maxRxInfoFieldLen.HasValue)
                        {
                            buffer = new byte[2];
                            buffer[0] = 0x06;  //Indicativo del parametro max rx info len
                            buffer[1] = 0x02;  //Lunghezza del parametro
                            frame.Data.Write(buffer, 0, 2);

                            buffer = BitConverter.GetBytes(UintHelper.SwapUshort(connParams.maxRxInfoFieldLen.Value));
                            frame.Data.Write(buffer, 0, 2);
                        }

                        if (connParams.txWindowSize.HasValue)
                        {
                            buffer = new byte[4];
                            buffer[0] = 0x07;  //Indicativo del parametro tx window size
                            buffer[1] = 0x04;  //Lunghezza del parametro
                            frame.Data.Write(buffer, 0, 2);

                            buffer = BitConverter.GetBytes(UintHelper.SwapUint(connParams.txWindowSize.Value));
                            frame.Data.Write(buffer, 0, 4);
                        }

                        if (connParams.rxWindowSize.HasValue)
                        {
                            buffer = new byte[4];
                            buffer[0] = 0x08;  //Indicativo del parametro tx window size
                            buffer[1] = 0x04;  //Lunghezza del parametro
                            frame.Data.Write(buffer, 0, 2);

                            buffer = BitConverter.GetBytes(UintHelper.SwapUint(connParams.rxWindowSize.Value));
                            frame.Data.Write(buffer, 0, 4);
                        }

                        bool allValues = connParams.maxTxInfoFieldLen.HasValue && connParams.maxRxInfoFieldLen.HasValue && connParams.txWindowSize.HasValue && connParams.rxWindowSize.HasValue;
                        if (!allValues)
                        {
                            //Aggiorno la lunghezza del campo information
                            long pos = frame.Data.Position;
                            frame.Data.Position = 1;
                            frame.Data.WriteByte((byte)frame.Data.Length);
                            frame.Data.Position = pos;
                        }
                    }
                }
            }

            #endregion
        }

        protected class NULL_Wrapper : Wrapper
        {
            public NULL_Wrapper(IBaseDevice baseDevice, TraficMeter tm, WrapperConnector wc)
                : base(baseDevice, tm, wc)
            {
                base.TipoDelWrapper = WrapperType.NULL;
                ActualTimeouts = new Timeouts(DEFAULT_TIMEOUT_WAITING_TCP_HEADER, DEFAULT_TIMEOUT_WAITING_TCP_BODY);
            }

            public override void SetupEndPoints(ushort usClient, uint uiServer)
            {
            }

            public override MeterCommunicationResult SendReceive(byte[] pduRequest, out byte[] pduResponse)
            {
                if (!Send(pduRequest))
                {
                    pduResponse = null;
                    return MeterCommunicationResult.NOK_HostDisconnected;
                }
                return Receive(out pduResponse);
            }
            protected bool Send(byte[] pduRequest)
            {
                try
                {
                    if (pduRequest != null)
                    {
                        WrapperDevice.Send(pduRequest);
                        protocolTraficMeter.Tx.Increment(1, pduRequest.Length);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("ID {0} - Error sending message data: {1}", ex, WrapperDevice.sHeaderLog, ex.Message);
                    return false;
                }
            }
            protected MeterCommunicationResult Receive(out byte[] byResponse)
            {
                if (WrapperDevice.Receive(out byResponse, -1, ActualTimeouts.WAITING_BODY) < 0)
                    return MeterCommunicationResult.NOK_HostNotResponding;
                if (byResponse.Length == 0)
                    return MeterCommunicationResult.NOK_MalformedPacket;
                protocolTraficMeter.Rx.Increment(1, byResponse.Length);
                return MeterCommunicationResult.OK_OK;
            }
        }

        #endregion Communcation Wrappers


        #region Communication Wrapper Connectors
        // Parametri di configurazione dei Wrapper ----------------------------------------------------------------------------

        public abstract class WrapperConnector
        {
            public WrapperType TipoDelWrapper { get; protected set; }
            public UInt16 usClient; // = CLIENT_SAP_PUBLIC_CLIENT;      //Valori di default
            public UInt32 uiServer; // = (UInt32)SERVER_SAP_MANAGEMENT_LOGICALDEVICE << 16 + SERVER_SAP_MANAGEMENT_PHYSICALDEVICE;
            protected WrapperConnector() { }
            //public WrapperConnector(UInt16 usClient, UInt16 usLogicalServer, UInt16 usPhysicalServer)
            //{
            //    this.usClient = usClient;
            //    this.uiServer = (UInt32)usLogicalServer << 16 | usPhysicalServer;
            //}
            public string ClientSAP
            {
                get
                {
                    switch (usClient)
                    {
                        case 1:
                            return "management [1]";
                        case 16:
                            return "public [16]";
                        default:
                            return string.Format("[{0}]", usClient);
                    }
                }
            }
        }

        public class TCP_Connector : WrapperConnector
        {
            public TCP_Connector()
                : base() { base.TipoDelWrapper = WrapperType.TCP; }
        }

        public class TCP_ConnectorForTest : WrapperConnector
        {
            public TCP_ConnectorForTest()
                : base() { base.TipoDelWrapper = WrapperType.TCP_ForTest; }
        }

        public class HDLC_Connector : WrapperConnector
        {
            public enum AddressSize
            {
                Byte1 = 1,
                Byte2 = 2,
                Byte4 = 4
            }
            public ushort? maxTxInfoFieldLen;
            public ushort? maxRxInfoFieldLen;
            public uint? txWindowSize;
            public uint? rxWindowSize;

            public int serverAddrSize = 1;
            public uint hdlcMaxAttempts = 3;

            public HDLC_Connector()
                : this(AddressSize.Byte1, null, null, null, null, null) { }   //Tutti i valori di default
            public HDLC_Connector(AddressSize serverAddrSize)
                : this(serverAddrSize, null, null, null, null, null) { }      //Alcuni valori di default
            public HDLC_Connector(AddressSize serverAddrSize, ushort? maxTxInfoFieldLen, ushort? maxRxInfoFieldLen, uint? txWindowSize, uint? rxWindowSize, uint? hdlcMaxRetries)
                : base()
            {
                this.maxTxInfoFieldLen = maxTxInfoFieldLen;
                this.maxRxInfoFieldLen = maxRxInfoFieldLen;
                this.txWindowSize = txWindowSize;
                this.rxWindowSize = rxWindowSize;
                this.serverAddrSize = (int)serverAddrSize;
                if (hdlcMaxRetries.HasValue)
                    this.hdlcMaxAttempts = (uint)hdlcMaxRetries;
                base.TipoDelWrapper = WrapperType.HDLC;
            }
        }

        public class NULL_Connector : WrapperConnector
        {
            public NULL_Connector()
                : base()
            {
                base.TipoDelWrapper = WrapperType.NULL;
            }
        }

        #endregion Communication Wrapper connection
    }
}
