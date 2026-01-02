using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SACObjects.Communications.Protocols.NBIoTSFProtoStructs;
using SharedDataStore;
using SlimCryptoLib2;
using System;
using System.IO;
using System.Net;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Protocols
{
    public class NBIoTSFProtocol : BaseProtocol
    {
        public readonly static string NBIOT_SF_SAC_ADDR = "AAAAAAAAAAAAAA";

        private int headerLength = 11;
        private int trailerLength = 2;
        private int overHeadLength = 13;
        private int tagLengthBits = 128;

        protected bool encryptionActive;
        protected NBIoTSFStructCreator structCreator;

        public bool encryption
        {
            get { return encryptionActive; }
        }

        public NBIoTSFProtocol(IBaseDevice device)
            : base(device)
        {
            cmod = StrategyMode.NBIoT;
            structCreator = new NBIoTSFStructCreator();
        }

        #region recupero pacchetti di goodbye e di prepagato

        //private NBIoTSFGeneralPacket createGeneralPacket(byte[] payload, byte packetId)
        //{
        //    //Senza nemmeno creare un General packet, per farla semplice, estraggo l'address dal pacchetto.
        //    byte[] addr = new byte[7];
        //    Array.Copy(payload, 2, addr, 0, addr.Length);
        //    string strAddress = StringByteHelper.ByteArrayToString(addr);

        //    //Con l'address cerco di recuperare l'anagrafica
        //    anagrafica = new StrategyRegistryEnhanced();

        //    IRegDB regDb = SacApplication.Current.GetRegDB();
        //    anagrafica = regDb.GetRegistryFromId(strAddress);

        //    //Se il device non è presente nel DB del SAC devo ritornare un errore per informare il NM (o comunque il gestore della comunicazione col meter) che qualcosa non va
        //    NBIoTSFGeneralPacket genPacket = null;
        //    if (anagrafica != null)
        //    {
        //        IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

        //        if (!PDRInfoSource.DecodeKeysE(anagrafica))
        //        {
        //            LoggerManager.Error("ID {0} - Decode Key fail, GeneralPacket not created", strAddress);
        //            return null;
        //        }
        //        genPacket = createPacket(payload, anagrafica.Profile.KEY_MANAGEMENT, anagrafica.Profile.KEY_GARANTE);
        //    }
        //    else
        //    {
        //        LoggerManager.Warn("ID {0} - Device unknown", strAddress);
        //    }
        //    return genPacket;
        //}

        //public byte[] getResponsePacket(byte[] payload, byte packetId)
        //{
        //    byte[] result;
        //    NBIoTSFGeneralPacket genPacket = createGeneralPacket(payload, packetId);
        //    if (genPacket == null)
        //    {
        //        return null;
        //    }
        //    switch (genPacket.structID)
        //    {
        //        case NBIoTSFObjId.ReportRegistration:
        //            result = getResponsePacketToRegistration(packetId, encryption);
        //            break;
        //        case NBIoTSFObjId.ReportReading:
        //            result = getResponsePacketToReading(packetId, encryption);
        //            break;
        //        default:
        //            result = null;
        //            break;
        //    }
        //    return result;
        //}

        //private byte[] getResponsePacketToRegistration(byte packetId, bool encryption)
        //{
        //    NBIoTSFReportRegistrationStruct ackStruct = new NBIoTSFReportRegistrationStruct();
        //    ackStruct.dataTimeStamp = DateTime.Now; //Vedere le conversioni e vedere se deve arrivare dal NM o no
        //    return byteArrayCreate(NBIOT_SF_SAC_ADDR, packetId, ackStruct, NBIoTSFControlCode.SetClockAck, encryption);
        //}

        //private byte[] getResponsePacketToReading(byte packetId, bool encryption)
        //{
        //    NBIoTSFReportReadingStruct ackStruct = new NBIoTSFReportReadingStruct();
        //    ackStruct.dataTimeStamp = DateTime.Now; //Vedere le conversioni e vedere se deve arrivare dal NM o no
        //    return byteArrayCreate(NBIOT_SF_SAC_ADDR, packetId, ackStruct, NBIoTSFControlCode.SetClockAck, encryption);
        //}

        //public IStrategyResult getExtractedPacket(byte[] payload, byte packetId)
        //{
        //    NBIoTSFGeneralPacket genPacket = createGeneralPacket(payload, packetId);
        //    if (genPacket == null)
        //    {
        //        return null;
        //    }
        //    //Estraggo il pacchetto creato.
        //    IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
        //    genPacket.ExtractData(sr);

        //    //La estrazione ha messo il giusto totalizzatore con il suo timestamp nella parte di configurazione
        //    return sr;
        //}

        //public byte[] getMoneyParameterPacket(byte[] packet, int newBalance, byte packetId)
        //{
        //    NBIoTSFGeneralPacket genPacket = createGeneralPacket(packet, packetId);
        //    if (genPacket == null)
        //    {
        //        return null;
        //    }

        //    return getMoneyParameterPacket(packetId, newBalance, encryption);
        //}


        //private byte[] getMoneyParameterPacket(byte packetId, int newBalance, bool encryption)
        //{
        //    NBIoTSFMoneyParameterStruct prepaymentStruct = new NBIoTSFMoneyParameterStruct();
        //    prepaymentStruct.timeStamp = DateTime.Now;
        //    prepaymentStruct.remainingGasConsumption = 0; //Valore massimo 123456;
        //    prepaymentStruct.newBalance = newBalance;
        //    byte[] packetBytes = byteArrayCreate(NBIOT_SF_SAC_ADDR, packetId, prepaymentStruct, NBIoTSFControlCode.Write, encryption);
        //    return packetBytes;
        //}

        //private bool answerToBalanceIsPresent(byte[][] packets)
        //{
        //    NBIoTSFGeneralPacket genPacket;
        //    //Salto il primo pacchetto perchè è la push
        //    for (int i = 1; i < packets.Length; i++)
        //    {
        //        genPacket = createGeneralPacket(packets[i], 1);
        //        if (genPacket == null)
        //        {
        //            return false;
        //        }

        //        NBIoTSFControlCode packetControlCode = genPacket.controlCode;
        //        if (((packetControlCode == NBIoTSFControlCode.WriteAck) || (packetControlCode == NBIoTSFControlCode.WriteNack))
        //            && (genPacket.structID == NBIoTSFObjId.MoneyParameter))
        //            return true;
        //    }
        //    return false;
        //}

        #endregion

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        #region richieste

        public bool askForHourlyRecords(byte packetCounter, byte startHour, byte endHour, bool encryption)
        {
            return askForRecords(packetCounter, NBIoTSFObjId.HistoryHour, startHour, endHour, encryption);
        }

        public bool askForDailyRecords(byte packetCounter, byte startDay, byte endDay, bool encryption)
        {
            return askForRecords(packetCounter, NBIoTSFObjId.HistoryDay, startDay, endDay, encryption);
        }

        private bool askForRecords(byte packetCounter, NBIoTSFObjId structId, byte start, byte end, bool encryption)
        {
            if ((structId == NBIoTSFObjId.HistoryHour) || (structId == NBIoTSFObjId.HistoryDay) || (structId == NBIoTSFObjId.HistoryMonth))
            {
                NBIoTSFHistoryStruct nbiotHistStruct = new NBIoTSFHistoryStruct(structId);
                nbiotHistStruct.start = start;
                nbiotHistStruct.end = end;
                SendStruct(packetCounter, nbiotHistStruct, NBIoTSFControlCode.Read, encryption);
                return true;
            }
            return false;
        }

        public bool askForParameter(byte packetCounter, NBIoTSFObjId structId, bool encryption)
        {
            NBIoTSFStruct nbiotStruct = new NBIoTSFRequestStruct(structId);
            SendStruct(packetCounter, nbiotStruct, NBIoTSFControlCode.Read, encryption);
            return true;
        }

        #endregion

        #region scritture

        public bool setAlertLimit(byte packetCounter, uint limit, bool encryption)
        {
            NBIoTSFAlertLimitStruct nbiotStruct = new NBIoTSFAlertLimitStruct();
            nbiotStruct.alertLimil = limit;
            SendStruct(packetCounter, nbiotStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool setServerAddr(byte packetCounter, IPAddress ipAdd, ushort port, bool primary, bool encryption)
        {
            NBIoTSFObjId serverId = primary ? NBIoTSFObjId.NetParamPrimary : NBIoTSFObjId.NetParamBackup;
            NBIoTSFNetworkParamStruct nbiotStruct = new NBIoTSFNetworkParamStruct(serverId);
            nbiotStruct.ipAddr = ipAdd;
            nbiotStruct.port = port;
            SendStruct(packetCounter, nbiotStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool reportParamSettings(byte packetCounter, DateTime dataStart, ushort periodInHour, ushort timeoutInSeconds, byte retries, bool encryption)
        {
            NBIoTSFReportPeriodStruct nbiotStruct = new NBIoTSFReportPeriodStruct();
            nbiotStruct.dataStart = dataStart;
            nbiotStruct.period = periodInHour;
            nbiotStruct.timeout = timeoutInSeconds;
            nbiotStruct.retries = retries;
            SendStruct(packetCounter, nbiotStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool setMoneyParameter(byte packetCounter, DateTime timeStamp, uint remainingGasConsumption, uint newBalance, bool encryption)
        {
            NBIoTSFMoneyParameterStruct prepaymentStruct = new NBIoTSFMoneyParameterStruct();
            prepaymentStruct.timeStamp = timeStamp;
            prepaymentStruct.remainingGasConsumption = remainingGasConsumption;
            prepaymentStruct.newBalance = (int)newBalance;
            SendStruct(packetCounter, prepaymentStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        #endregion scritture

        #region azioni

        public bool disconnectControl(byte packetCounter, byte controlAction, bool encryption)
        {
            NBIoTSFSingleByteStruct nbiotStruct = new NBIoTSFSingleByteStruct(NBIoTSFObjId.ValveControl);
            nbiotStruct.byteValue = controlAction;
            SendStruct(packetCounter, nbiotStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool operationModeChange(byte packetCounter, byte newMode, bool encryption)
        {
            NBIoTSFSingleByteStruct modeSwitchStruct = new NBIoTSFSingleByteStruct(NBIoTSFObjId.ModeSwitch);
            if (!Enum.IsDefined(typeof(OperationMode), newMode))
                return false;
            modeSwitchStruct.byteValue = newMode;
            SendStruct(packetCounter, modeSwitchStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool firmwareDownloadInitiate(byte packetCounter, ushort numbOfPackets, bool encryption)
        {
            NBIoTSFSingleUshortStruct firmwareInitStruct = new NBIoTSFSingleUshortStruct(NBIoTSFObjId.FrmwDwldInit);
            firmwareInitStruct.ushortValue = numbOfPackets;
            SendStruct(packetCounter, firmwareInitStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        //In realtà il file del firmware non contiene il vero e proprio firmware. Il file è formatoda una sequenza
        //di righe ed ogni riga contiene il payload del pacchetto da inviare al meter. All'inizio della riga c'è
        //il numero d'ordine del segmento e la lunghezza del segmento, pertanto, non è necessario inserirli nel 
        //pacchetto da inviare al meter.
        public bool sendFirmwareSegment(byte packetCounter, byte[] segment, bool encryption)
        {
            NBIoTSFFirmwareSegmentStruct firmwareSegmStruct = new NBIoTSFFirmwareSegmentStruct();
            firmwareSegmStruct.segment = new byte[segment.Length];
            Array.Copy(segment, firmwareSegmStruct.segment, segment.Length);
            SendStruct(packetCounter, firmwareSegmStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        public bool firmwareRun(byte packetCounter, byte partitionNumber, bool encryption)
        {
            NBIoTSFSingleByteStruct firmwareRunStruct = new NBIoTSFSingleByteStruct(NBIoTSFObjId.FirmwareRun);
            firmwareRunStruct.byteValue = partitionNumber;
            SendStruct(packetCounter, firmwareRunStruct, NBIoTSFControlCode.Write, encryption);
            return true;
        }

        #endregion azioni

        private void SendStruct(byte packetCounter, NBIoTSFStruct nbiotStruct, NBIoTSFControlCode controlCode, bool encryption)
        {
            byte[] packetBytes = byteArrayCreate(NBIOT_SF_SAC_ADDR, packetCounter, nbiotStruct, controlCode, encryption);

            LoggerManager.Debug($"ID {_device.sHeaderLog} - Sending a {packetBytes.Length} bytes long packet: {LogHelper.HexFormat(packetBytes)}");
            _device.Send(packetBytes);
        }


        #region creazione del pacchetto dai bytes ricevuti

        public NBIoTSFGeneralPacket createPacket(byte[] msgPayload, string key, string initVector)
        {
            NBIoTSFGeneralPacket currPacket = null;
            byte[] bytesForPacketCreation = createPacketByteArray(msgPayload, key, initVector);

            if (bytesForPacketCreation == null)
                return null;

            try
            {
                currPacket = NBIoTSFGeneralPacket.getPacket(bytesForPacketCreation, structCreator);
            }
            catch (Exception)
            {
                return null;
            }
            return currPacket;
        }

        public byte[] createPacketByteArray(byte[] msgPayload, string key, string initVector)
        {
            byte[] bytesForPacketCreation;
            //Prima controllo che l'array di bytes di partenza esista davvero.
            if ((msgPayload == null) || (msgPayload.Length == 0))
            {
                return null;
            }


            //Verifico se il pacchetto è cifrato
            byte dataLength = msgPayload[10];
            if (msgPayload.Length == dataLength + overHeadLength + tagLengthBits / 8)
            {
                //Pacchetto cifrato
                encryptionActive = true;

                byte[] keyBa = null;
                byte[] initVectorBa = null;
                if (!extractAndCheckKey(key, initVector, out keyBa, out initVectorBa))
                {
                    return null;
                }

                byte[] clearPayload = null;
                clearPayload = decrypt(msgPayload, keyBa, initVectorBa);

                if ((clearPayload == null) || (clearPayload.Length == 0))
                {
                    return null;
                }

                //Ricompongo il pacchetto non cifrato
                byte[] clearPacket = new byte[dataLength + overHeadLength];
                //Copio l'header del pacchetto
                Array.Copy(msgPayload, clearPacket, headerLength);
                //Copio il payload in chiaro 
                Array.Copy(clearPayload, 0, clearPacket, headerLength, clearPayload.Length);
                //Copio il trailer (il CRC che arriva nel pacchetto cifrato dovrebbe essere quello del pacchetto in chiaro, pertanto ce lo copio)
                Array.Copy(msgPayload, msgPayload.Length - trailerLength, clearPacket, headerLength + clearPayload.Length, trailerLength);

                LoggerManager.Debug($"Decrypted packet: {LogHelper.HexFormat(clearPacket)}");

                //Prima di creare il pacchetto devo verificare il CRC 
                if (!verifyChecksum(clearPacket))
                    return null;

                //currPacket potrebbe essere null
                //currPacket = NBIoTSFGeneralPacket.getPacket(clearPacket, structCreator);
                bytesForPacketCreation = clearPacket;
            }
            else if (msgPayload.Length == dataLength + overHeadLength)
            {
                //Pacchetto non cifrato
                encryptionActive = false;
                LoggerManager.Debug($"Packet: {LogHelper.HexFormat(msgPayload)}");

                //Prima di creare il pacchetto devo verificare il CRC 
                if (!verifyChecksum(msgPayload))
                    return null;

                bytesForPacketCreation = msgPayload;
            }
            else
            {
                //Pacchetto troppo corto
                return null;
            }

            return bytesForPacketCreation;
        }

        private bool extractAndCheckKey(string key, string initVector, out byte[] keyBa, out byte[] iniVectorBa)
        {
            keyBa = null;
            iniVectorBa = null;

            if ((string.IsNullOrEmpty(key)) || (key.Length != 32) || (string.IsNullOrEmpty(initVector)))
                return false;

            keyBa = StringByteHelper.StringToByteArray(key);
            iniVectorBa = StringByteHelper.StringToByteArray(initVector);

            if ((keyBa == null) || (keyBa.Length != 16) || (iniVectorBa == null))
                return false;

            return true;
        }

        #region Encryption

        private byte[] decrypt(byte[] encryptedPacket, byte[] encryptionKey, byte[] initializeVector)
        {
            byte dataLength = encryptedPacket[10];
            if (encryptedPacket.Length > dataLength + overHeadLength)
            {
                //Pacchetto cifrato
                //Prendo tutta la parte cifrata compreso il TAG.
                dataLength = (byte)(encryptedPacket.Length - overHeadLength);
                byte[] encryptedMessage = new byte[dataLength];
                Array.Copy(encryptedPacket, 11, encryptedMessage, 0, dataLength);
                //LoggerManager.Debug("initializeVector: {0}", LogHelper.HexFormat(initializeVector));
                byte[] clearBytes = SlimCryptoLibInterface.GCM.SimpleDecrypt(encryptedMessage, encryptionKey, tagLengthBits, new byte[0], initializeVector);
                LoggerManager.Debug($"ClearBytes: {LogHelper.HexFormat(clearBytes)}");
                return clearBytes;
            }
            else
            {
                return encryptedPacket;
            }
        }
        #endregion

        #endregion


        #region creazione dell'array di byte dalla struttura da spedire

        public byte[] byteArrayCreate(string address, byte packetId, NBIoTSFStruct sfStruct, NBIoTSFControlCode controlCode, bool encryption)
        {
            //Controlli preliminari
            if (string.IsNullOrEmpty(address))
                throw new Exception("Missing protocol address");

            if (sfStruct == null)
                throw new Exception("Missing protocol struct");

            if (address.Length != 14)
                throw new Exception($"Invalid address length {address.Length}");

            if (encryption)
                return byteArrayCreateEncrypted(address, packetId, sfStruct, controlCode);
            return byteArrayCreateClearText(address, packetId, sfStruct, controlCode);
        }

        private byte[] byteArrayCreateClearText(string address, byte packetId, NBIoTSFStruct sfStruct, NBIoTSFControlCode controlCode)
        {

            byte[] structBa;
            byte[] dataIdBa;
            MemoryStream packetMs = new MemoryStream();

            //Inizio del pacchetto
            packetMs.Write(new byte[] { 0x68, 0x30 }, 0, 2);

            //Indirizzo
            byte[] addressBa = StringByteHelper.StringToByteArray(address);
            packetMs.Write(addressBa, 0, addressBa.Length);

            //Control code
            packetMs.WriteByte((byte)controlCode);

            //Lunghezza
            structBa = sfStruct.toByteArray();
            packetMs.WriteByte((byte)(structBa.Length + 3));

            //data identification
            dataIdBa = BitConverter.GetBytes(UintHelper.SwapUshort(sfStruct.usStructID));
            packetMs.Write(dataIdBa, 0, dataIdBa.Length);

            //packet id
            packetMs.WriteByte(packetId);

            //Struttura
            packetMs.Write(structBa, 0, structBa.Length);

            //Check
            byte[] bytes = packetMs.ToArray();

            byte check = calculateChecksum(bytes);
            packetMs.WriteByte(check);

            //end
            packetMs.WriteByte(0x16);

            return packetMs.ToArray();
        }

        private byte[] byteArrayCreateEncrypted(string address, byte packetId, NBIoTSFStruct sfStruct, NBIoTSFControlCode controlCode)
        {
            byte[] header = new byte[] { 0x68, 0x30 };
            byte[] structBa;
            byte[] dataIdBa;
            MemoryStream clearMs = new MemoryStream(); //Necessario per il check
            MemoryStream toEncryptMs = new MemoryStream(); //Qui ci metto ciò che dovrà essere cifrato
            MemoryStream packetMs = new MemoryStream();

            //Inizio del pacchetto
            clearMs.Write(header, 0, 2);
            packetMs.Write(header, 0, 2);

            //Indirizzo
            byte[] addressBa = StringByteHelper.StringToByteArray(address);
            clearMs.Write(addressBa, 0, addressBa.Length);
            packetMs.Write(addressBa, 0, addressBa.Length);

            //Control code
            clearMs.WriteByte((byte)controlCode);
            packetMs.WriteByte((byte)controlCode);

            //Lunghezza
            structBa = sfStruct.toByteArray();
            clearMs.WriteByte((byte)(structBa.Length + 3));
            packetMs.WriteByte((byte)(structBa.Length + 3));

            //data identification
            dataIdBa = BitConverter.GetBytes(UintHelper.SwapUshort(sfStruct.usStructID));
            clearMs.Write(dataIdBa, 0, dataIdBa.Length);
            toEncryptMs.Write(dataIdBa, 0, dataIdBa.Length);

            //packet id
            clearMs.WriteByte(packetId);
            toEncryptMs.WriteByte(packetId);

            //Struttura
            clearMs.Write(structBa, 0, structBa.Length);
            toEncryptMs.Write(structBa, 0, structBa.Length);

            //Check
            byte[] bytes = clearMs.ToArray();
            byte check = calculateChecksum(bytes);

            //Adesso ho tutto: devo cifrare la parte da cifrare
            byte[] encryptedPayload = null;
            byte[] payloadToBeEncripted = toEncryptMs.ToArray();
            byte[] key = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);
            byte[] initVector = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_GARANTE);

            encryptedPayload = encrypt(payloadToBeEncripted, key, initVector);

            //Qui mettere un controllo sulla presenza dei bytes
            //Aggiungo i bytes cifrati
            packetMs.Write(encryptedPayload, 0, encryptedPayload.Length);

            //Aggiungo il check
            packetMs.WriteByte(check);
            clearMs.WriteByte(check);

            //end
            packetMs.WriteByte(0x16);
            clearMs.WriteByte(0x16);

            return packetMs.ToArray();
        }


        private byte calculateChecksum(byte[] bytes, uint startIndex, uint length)
        {
            if (bytes == null)
                throw new ArgumentNullException("bytes", "Parameter \"bytes\" is null");

            if (length == 0)
                throw new ArgumentOutOfRangeException("length", "length must be greater then 0");

            if (startIndex + length > bytes.Length)
                throw new Exception($"Invalid length: startIndex: {startIndex}, length: {length}, bytes.Length: {bytes.Length}");

            byte check = 0;
            for (uint i = startIndex; i < startIndex + length; i++)
            {
                check = (byte)(check + bytes[i]);
            }
            return check;
        }

        private byte calculateChecksum(byte[] bytes)
        {
            return calculateChecksum(bytes, 0, (uint)bytes.Length);
        }

        private bool verifyChecksum(byte[] bytes)
        {
            byte computedCRC = calculateChecksum(bytes, 0, (uint)(bytes.Length - 2));
            if (computedCRC == bytes[bytes.Length - 2])
                return true;

            LoggerManager.Warn($"Check error: received check: 0x{bytes[bytes.Length - 2].ToString("X2")} computed check: 0x{computedCRC.ToString("X2")}");
            return false;
        }

        private byte[] encrypt(byte[] clearPacket, byte[] encryptionKey, byte[] initializeVector)
        {
            byte[] encryptedBytes = SlimCryptoLibInterface.GCM.SimpleEncrypt(clearPacket, encryptionKey, tagLengthBits, new byte[0], initializeVector);
            LoggerManager.Debug($"Encrypted Bytes: {LogHelper.HexFormat(encryptedBytes)}");
            return encryptedBytes;
        }

        #endregion
    }

    public enum OperationMode : byte
    {
        factoryModeDefault = 0,
        factoryMode = 1,
        userMode = 2
    }

}