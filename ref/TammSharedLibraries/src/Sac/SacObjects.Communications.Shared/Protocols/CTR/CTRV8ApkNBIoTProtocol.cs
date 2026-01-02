using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Protocols
{
    public class CtrV8ApkNBIoTProtocol : CtrV8SocketProtocol, IPacketIdentifier
    {
        protected byte SET_CLOCK_MODE = 0;

        public CtrV8ApkNBIoTProtocol(IBaseDevice device)
            : base(device)
        {
            protoc = Protocolli.APK_CTR;
            cmod = StrategyMode.NBIoT;
        }

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        #region interfaccia IPacketIdentifier

        /// <summary>
        /// Extract idtlt from identification packet
        /// </summary>
        /// <param name="packet">Packet to extract from</param>
        /// <returns>IDTLT</returns>
        public string GetPacketIdtlt(byte[] packet)
        {
            byte[] pdrBytes = new byte[7];
            Array.Copy(packet, 7, pdrBytes, 0, 7);
            string sPDR = "APK" + StringByteHelper.ByteArrayToString(pdrBytes);
            return sPDR;
        }

        /// <summary>
        /// Check that the packet is formally correct, start with 0x0A, end with 0x0D and is 142 bytes long
        /// </summary>
        /// <param name="packet"></param>
        /// <returns></returns>
        public bool IsFormallyCorrect(byte[] packet)
        {
            return (packet.Length == 142) && (packet[0] == 0x0A) && (packet[141] == 0x0D);
        }

        /// <summary>
        /// Check if an incoming packet is an identification packet
        /// </summary>
        /// <param name="packet">Packet to check</param>
        /// <returns>StartNewSession if an identification packet is received</returns>
        public NewSessionManagement CanStartNewSession(byte[] packet)
        {
            CtrPacket ctrPacket;
            try
            {
                MeterCommunicationResult mcr = ReceiveBytePacket(packet, out ctrPacket);
                if (mcr != MeterCommunicationResult.OK_OK)
                    return NewSessionManagement.DoNotStartNewSession;
            }
            catch (Exception)
            {
                //LoggerManager.Error($"Errore durante la ricezione del pacchetto: {ex.Message}");
                return NewSessionManagement.DoNotStartNewSession;
            }

            if (IsIdentificationPacket(ctrPacket))
            {
                return NewSessionManagement.StartNewSession;
            }

            return NewSessionManagement.DoNotStartNewSession;
        }

        #endregion interfaccia IPacketIdentifier

        /// <summary>
        /// Retrieve the packet after it has been encrypted/processed
        /// </summary>
        /// <returns>encrypted and processed packet</returns>
        private byte[] GetPacketToBeSent()
        {
            return ((IApkDevice)_device).GetPacketToSend();
        }

        /// <summary>
        /// Create a end session packet to close the communication
        /// </summary>
        /// <returns>End session packet</returns>
        public PacketsContainer CreateEndSessionPacket()
        {
            CtrPacket pck = new CtrPacket(BROADCASTADDRESS, 0, 0, new byte[128]);
            pck.ByFunct = (byte)(CtrFunctions.END_SESS_V8);
            pck.ByStruct = (byte)(CtrStructs.NONE);

            PackSend(pck, false);
            PacketsContainer retVal = new PacketsContainer(GetPacketToBeSent());
            return retVal;
        }

        /// <summary>
        /// Create packet for clock sync
        /// </summary>
        /// <param name="passw">CTR Password</param>
        /// <param name="desiredClock">Value to set the clock to</param>
        /// <param name="idtlt">IDTLT for logging</param>
        /// <returns>Packet ready to be sent with clock set command</returns>
        public PacketsContainer CreateFsyncPacket(byte[] passw, ClockValue desiredClock, string idtlt)
        {
            CtrV8ExecuteData reqData = PrepareFsyncPacket(passw, desiredClock, SET_CLOCK_MODE);
            CtrPacket packet = CreateCtrPacket(BROADCASTADDRESS, 0, 0, reqData);

            PackSend(packet, true);

            PacketsContainer retVal = new PacketsContainer(GetPacketToBeSent());
            return retVal;
        }

        /// <summary>
        /// Request trace c, for now only tot_vm_g(2.0.3) is requested.
        /// </summary>
        /// <param name="totObj">CTR object to fetch</param>
        /// <param name="byChannel">Channel to fetch from</param>
        /// <param name="passw">CTR Password</param>
        /// <param name="when">Date of latest totalizer to fetch(15 will be received with 'when' being the latest one)</param>
        /// <param name="sr">Strategy result for logs</param>
        /// <returns>Packet ready to be sent to device</returns>
        public PacketsContainer CreateTraceCRequestPacket(CtrObj totObj, byte byChannel, byte[] passw, DateTime when, string IDTLT)
        {
            if (when > DateTime.Today)
            {
                when = DateTime.Today;
            }
            CtrTraceCData reqData = new CtrTraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)totObj);
            reqData.byPeriod = 2;
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = (byte)when.Day;
            CtrPacket pckTC = CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);

            PackSend(pckTC, true);

            PacketsContainer retVal = new PacketsContainer(GetPacketToBeSent());
            return retVal;
        }

        public PacketsContainer SendPacket(CtrPacket packet)
        {
            PackSend(packet, true);
            PacketsContainer retVal = new PacketsContainer(GetPacketToBeSent());
            return retVal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataPacket">received packet to be cheched and eventually decrypted</param>
        /// <param name="ctrPack">CTRPacket to be returned</param>
        /// <returns>If Different from MeterCommunicationResult.OK_OK</returns>
        public MeterCommunicationResult ReceiveBytePacket(byte[] dataPacket, out CtrPacket ctrPack)
        {
            ctrPack = null;
            (_device as IApkDevice).ReceivedPacket = dataPacket.ToArray();
            int nRx = ReceiveUnpack(out ctrPack, 60000);
            if (nRx <= 0)
            {
                LoggerManager.Warn($"Invalid packet received: ReceiveUnpack result is: {nRx}");
                return MapReceiveError(nRx, true);
            }
            return MeterCommunicationResult.OK_OK;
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
        public bool IsIdentificationPacket(CtrPacket answPack)
        {
            if (answPack.ByStruct != (byte)CtrStructs.IDENTIF || answPack.ByFunct != (byte)CtrFunctions.IDENT_ANSW_V8)
            {
                //LoggerManager.Debug("Ricevuto pacchetto con struttura 0x{0:x2} anzichè 0x{1:x2}", answPack.byStruct, (byte)codStruct);
                return false;
            }
            return true;
        }

        public StatoPacchetto ValidaPacchettoRx(byte[] receivedPacket, CtrFunctions[] ctrFunctions, CtrStructs ctrStruct)
        {
            // controlla i caratteri di inizio/fine trama
            if (receivedPacket[0] != BEGFRAME || receivedPacket[packetSize - 1] != ENDFRAME)
                return StatoPacchetto.Pacchetto_inatteso;

            // controlla il CRC del pacchetto
            if (!VerifyChecksum(receivedPacket, packetSize))
                return StatoPacchetto.Pacchetto_inatteso;

            bool encryptionOn = IsEncrypted(receivedPacket);
            if (encryptionOn)
            {
                PacketDecrypt(receivedPacket);
            }

            int result = CreateCtrPacketFromBytes(out CtrPacket packetInfo, receivedPacket, encryptionOn);
            if (result < 0)
                return StatoPacchetto.Pacchetto_inatteso;

            else return base.ValidaPacchettoRx(packetInfo, ctrFunctions, ctrStruct);
        }

        public PacketsContainer CreateInboundWindowPacket(byte[] passw, byte[] value, string idtlt)
        {
            LoggerManager.Debug($"Id {idtlt} - Creo un nuovo pacchetto write");

            ISacRedis redis = SacApplication.Current.GetRedis();

            CtrV8WriteRegisterData reqData = new CtrV8WriteRegisterData();
            ushort id = (ushort)CtrObj.InboundDataCommunicationParameters;
            int index = 0;
            reqData.byPSES = 0;
            reqData.byWDB = redis.GetNextWriteDataBlock(idtlt);
            reqData.byNrObj = 0;
            reqData.byTypeAttw = 3;
            reqData.byPASSW = passw;

            DateTime validityCommandDate = DateTime.Now;
            byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
            reqData.byDV = dv;

            /* idealmente value contiene il contenuto del comando gia parsato in questo modo
             * Come va popolato reqData:
             *   N°Byte     Attributo           Valore   Unità di misura                        Dominio
                      2           .id            E.0.1     
                      1          .qlf              xxh
                      1  .val(p_mese)              BIN                      Vedere prospetto A.7.14.1.1
                      2   .val(delay)              BIN           secondi                   vedi nota a)
                      1  .val(metodo)    Bit justyfied                      Vedere prospetto A.7.14.1.2
                      1   .val(retry)              BIN                      Vedere prospetto A.7.14.1.2
                      1        .acces        00001111b
                      5          .def               sc
             */
            reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);       //.id
            reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);              //.id
            reqData.SetWData(value, index);

            CtrWriteRegisterPacket pck = new CtrWriteRegisterPacket(BROADCASTADDRESS, 0, 0, reqData.StructToByteArray());
            PackSend(pck, true); //encryption + CRC

            PacketsContainer retVal = new PacketsContainer(GetPacketToBeSent());
            return retVal;
        }
    }
}
