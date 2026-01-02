using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.CtzInfo;

namespace SACObjects.Communications.Protocols
{
    public class ContazNBIoTProtocol : BaseProtocol, IPacketIdentifier
    {
        public ContazNBIoTProtocol(IBaseDevice device)
            : base(device)
        {
            protoc = Protocolli.CONTAZARA_NBIoT;
            cmod = StrategyMode.NBIoT;
        }

        //Valori per i protocolli 0
        public const int CTZ_P0_OPENING_PACKET_LEN = 22;
        public const int CTZ_P0_IDPLR_LEN = 8;
        public const int CTZ_P0_FW_VERS_POSITION = 12;
        public const int CTZ_P0_CON_TYPE_POSITION = 16;

        //Valori per i protocolli 1
        public const int CTZ_P1_OPENING_PACKET_LEN = 40;
        public const int CTZ_P1_IDPLR_LEN = 18;
        public const int CTZ_P1_FW_VERS_POSITION = 22;
        public const int CTZ_P1_CON_TYPE_POSITION = 26;
        public const int CTZ_P1_PROTO_VERSION_POSITION = 27;
        public const int CTZ_P1_BOOTLODER_VERSION_POSITION = 31;


        //Valori per i protocolli 2
        public const int CTZ_P2_OPENING_PACKET_LEN = 58;
        public const int CTZ_P2_IDPLR_LEN = 18;
        public const int CTZ_P2_FW_VERS_POSITION = 22;
        public const int CTZ_P2_CON_TYPE_POSITION = 26;
        public const int CTZ_P2_PROTO_VERSION_POSITION = 27;
        public const int CTZ_P2_BOOTLODER_VERSION_POSITION = 31;

        protected int connectTypePosition = CTZ_P0_CON_TYPE_POSITION;
        protected int firmwareVersionPosition = CTZ_P0_FW_VERS_POSITION;
        protected int protoVersionPosition = -1;
        protected int bootLoaderVersionPosition = -1;
        protected int idplrLen = CTZ_P0_IDPLR_LEN;

        public static readonly int MAX_CONN = 8;  //Numero massimo di istanti di connessione: strutture M nell'oggetto 1
        private readonly UTF8Encoding utf8Encoding = new UTF8Encoding(false, true);

        //Nella email di giovedì 19/03/2020 13:34 Javier dice che nelle connessioni di tipo  2, 3, 5, 6, 8 il SAC si può
        //comportare nello stesso modo e d interrogare l'hub per scaricare i dati, inviare comandi di scrittura e lettura degli oggetti
        //Per questo motivo accetto tutti questi tipi di connessione e nei casi 2, 3, 6, 8 casi uso la stessa strategia.
        //Per adesso ho una strategia dedicata alla connessione di tipo 5 reset: in cui ci si limita ad impostare l'ora.
        public static readonly CtzConnectionType[] acceptableConnections = new CtzConnectionType[]
        {
            CtzConnectionType.InitialInstallation, CtzConnectionType.DataDownload, CtzConnectionType.Reset,
            CtzConnectionType.Service, CtzConnectionType.DataDownloadManual, CtzConnectionType.FirmwareDownloadContinue
        };

        protected ContazBootLoaderProtocolRev_0_1 bootloaderProtocol;

        public IBaseDevice getDevice()
        {
            return _device;
        }

        #region interfaccia IPacketIdentifier
        //Composizione pacchetto
        //
        // +--+--+--+--+-...-+--+--+--+
        // |02|ORD|      ...       |04|
        // +--+--+--+--+-...-+--+--+--+
        // | 1| 2 |      ...       | 1|
        //
        private const byte start = 0x02;
        private const byte end = 0x04;
        public bool IsFormallyCorrect(byte[] packet)
        {
            if (!((packet[0] == start) && (packet[packet.Length - 1] == end)))
                return false;

            return true;
        }

        public bool crcCheck(byte[] packet)
        {
            //Verifico anche il CRC
            CtzPacketType packetType = CtzObjectInfo.getPacketType(packet);
            int crcLen = 2;
            if (packetType == CtzPacketType.Connection)
                crcLen = 4;

            UInt16 crc = CRC16_CCITT_MSB.Crc.Calculate(packet, 1, packet.Length - 2 - crcLen);


            byte[] crcBytes = BitConverter.GetBytes(crc);

            //Se è un pacchetto di apertura connessione il CRC deve essere in ASCII e deve essere di 4 bytes
            if (packetType == CtzPacketType.Connection)
            {
                crcBytes = crcToAscii(crcBytes);
            }

            //confronto i due CRC
            bool crcOk = true;
            for (int i = 0; i < crcLen; i++)
            {
                if (crcBytes[i] != packet[packet.Length - 1 - crcLen + i])
                {
                    crcOk = false;
                    break;
                }
            }
            //LoggerManager.Debug("Expected CRC: {0}", StringByteHelper.ByteArrayToString(crcBytes));

            if (!crcOk)
            {
                byte[] receivedCRC = new byte[crcLen];
                Array.Copy(packet, packet.Length - 1 - crcLen, receivedCRC, 0, crcLen);
                LoggerManager.Warn("CRC error: Received: 0x{0}, Expected: 0x{1}", StringByteHelper.ByteArrayToString(receivedCRC), StringByteHelper.ByteArrayToString(crcBytes));
            }
            return crcOk;
        }


        public string GetPacketIdtlt(byte[] packet)
        {
            string address = string.Empty;
            string strPacket = string.Empty;

            //Se sono in modo ASCII potrebbe essere una richiesta di connessione. Estraggo l'indirizzo.
            try
            {
                strPacket = utf8Encoding.GetString(packet);
                if (strPacket.Substring(1, 3) == "?;8")
                {
                    address = strPacket.Substring(4, idplrLen).TrimEnd(new char[] { '\x0', ' ' });
                }
            }
            catch (ArgumentException)
            {
            }
            catch (Exception e)
            {
                LoggerManager.Error("Error in decoding packet {0}. Error {1}", StringByteHelper.ByteArrayToString(packet), e.Message);
            }
            return address;
        }

        public NewSessionManagement CanStartNewSession(byte[] packet)
        {
            //Dalla lunghezza del pacchetto capisco di quale protocollo si tratta.
            //Se è lungo 22 caratteri è un protocollo di tipo "0" se è lungo 40 caratteri è di tipo "1"
            //Se è lungo 58 è un protocollo di tipo 2
            //Altrimenti esco con errore.
            if (!IdentifyProtocolType(packet))
                return NewSessionManagement.DoNotStartNewSession;

            return acceptableConnections.Contains(getConnectionType(packet)) ? NewSessionManagement.StartNewSession : NewSessionManagement.DoNotStartNewSession;
        }

        #endregion interfaccia IPacketIdentifier

        public bool IdentifyProtocolType(byte[] packet)
        {
            switch (packet.Length)
            {
                case CTZ_P0_OPENING_PACKET_LEN:
                    connectTypePosition = CTZ_P0_CON_TYPE_POSITION;
                    firmwareVersionPosition = CTZ_P0_FW_VERS_POSITION;
                    protoVersionPosition = -1;
                    bootLoaderVersionPosition = -1;
                    idplrLen = CTZ_P0_IDPLR_LEN;
                    return true;

                case CTZ_P1_OPENING_PACKET_LEN:
                    connectTypePosition = CTZ_P1_CON_TYPE_POSITION;
                    firmwareVersionPosition = CTZ_P1_FW_VERS_POSITION;
                    protoVersionPosition = CTZ_P1_PROTO_VERSION_POSITION;
                    bootLoaderVersionPosition = CTZ_P1_BOOTLODER_VERSION_POSITION;
                    idplrLen = CTZ_P1_IDPLR_LEN;
                    return true;

                case CTZ_P2_OPENING_PACKET_LEN:
                    connectTypePosition = CTZ_P2_CON_TYPE_POSITION;
                    firmwareVersionPosition = CTZ_P2_FW_VERS_POSITION;
                    protoVersionPosition = CTZ_P2_PROTO_VERSION_POSITION;
                    bootLoaderVersionPosition = CTZ_P2_BOOTLODER_VERSION_POSITION;
                    idplrLen = CTZ_P2_IDPLR_LEN;
                    return true;

                default:
                    return false;
            }
        }

        public CtzConnectionType getConnectionType(byte[] packet)
        {
            CtzConnectionType retVal = CtzConnectionType.Null;
            string strConnType = string.Empty;
            string strPacket = string.Empty;

            try
            {
                strPacket = utf8Encoding.GetString(packet);
                if (strPacket.Substring(1, 3) == "?;8")
                {
                    strConnType = strPacket.Substring(connectTypePosition, 1);
                    //byte b = byte.Parse(strConnType);
                    byte[] connType = Encoding.ASCII.GetBytes(strConnType);
                    if (Enum.IsDefined(typeof(CtzConnectionType), connType[0]))
                    {
                        retVal = (CtzConnectionType)connType[0];
                    }
                }
            }
            catch (ArgumentException e)
            {
                LoggerManager.Error($"Error in decoding packet {StringByteHelper.ByteArrayToString(packet)}. Error {e.Message}");
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error in decoding packet {StringByteHelper.ByteArrayToString(packet)}. Error {e.Message}");
            }
            return retVal;
        }

        public string getFirmwareVersion(byte[] packet)
        {
            string strPacket = utf8Encoding.GetString(packet);
            return strPacket.Substring(firmwareVersionPosition, 4);
        }

        //Attenzione!! lo metto qui per adesso e per comodità ma questo vale solo per i protocollo 10 e 20
        public string getProtocolVersion(byte[] packet)
        {
            if (protoVersionPosition == -1)
                return string.Empty;

            string strPacket = utf8Encoding.GetString(packet);
            return strPacket.Substring(protoVersionPosition, 2);
        }

        #region gestione bootloader version
        //Attenzione!! lo metto qui per adesso e per comodità ma questo vale solo per i protocollo 10 e 20
        public string getBootLoaderVersion(byte[] packet)
        {
            if (bootLoaderVersionPosition == -1)
                return string.Empty;

            string strPacket = utf8Encoding.GetString(packet);
            return strPacket.Substring(bootLoaderVersionPosition, 4);
        }

        public void SetBootLoader(BootLoaderType bootloaderType)
        {
            //Per gli apparati che hanno un software principale di prima generazione Rev00 Rev01 o Rev02
            //la bootloader version non compare nel pacchetto di apertura connessione. Quindi il bootloaderType
            //è BootLoaderType.Unknown. In tale caso devo istanziare un bootloader senza il checksum.
            //N.B. Ho creato solo due tipi di bootloader perchè le differenze sul pacchetto di apertura connessione
            //non influenzano la scelta del bootloader perchè il mio bootloader non invierà mai una sichiesta di
            //apertura connessione ma invierà solo pacchetti di caricamento firmware, ed in questi pacchetti l'unica
            //differenza è che per i bootloader di tipo Rev2_D6_like_plus è previsto il checksum nel pacchetto di
            //fine scaricamento
            if (bootloaderType == BootLoaderType.BlRev2_Rev10_E6_like_plus)
                bootloaderProtocol = new ContazBootLoaderProtocolRev_2();
            else
                bootloaderProtocol = new ContazBootLoaderProtocolRev_0_1();
        }

        #endregion gestione bootloader version

        public CtzSessionOpenPacketFormat getSessionOpenPacketFormat(byte[] packet)
        {
            switch (packet.Length)
            {
                case ContazNBIoTProtocol.CTZ_P0_OPENING_PACKET_LEN:
                    return CtzSessionOpenPacketFormat.Rev_00_01_02;

                case ContazNBIoTProtocol.CTZ_P1_OPENING_PACKET_LEN:
                    return CtzSessionOpenPacketFormat.Rev_10;

                case ContazNBIoTProtocol.CTZ_P2_OPENING_PACKET_LEN:
                    return CtzSessionOpenPacketFormat.Rev_20;

                default:
                    return CtzSessionOpenPacketFormat.Unknown;
            }
        }


        #region costruzione pacchetti in uscita

        private byte[] buildCTZPacket(CtzPacketType packetType, byte[] payload)
        {
            byte[] retVal = null;
            byte[] packetTypeBa = null;
            try
            {
                MemoryStream ms = new MemoryStream();

                ms.WriteByte(0x02);
                packetTypeBa = CtzObjectInfo.getBytes(packetType);
                ms.Write(packetTypeBa, 0, packetTypeBa.Length);

                //Inserire qui il payload
                if (payload != null)
                    ms.Write(payload, 0, payload.Length);

                //CRC
                byte[] bytesForCRC = ms.ToArray();
                UInt16 crc = CRC16_CCITT_MSB.Crc.Calculate(bytesForCRC, 1, bytesForCRC.Length - 1);

                //LoggerManager.Debug("crc: {0:X4}", crc);

                byte[] crcBytes = BitConverter.GetBytes(crc);

                //Se è un pacchetto di apertura connessione o un pacchetto di inizio scaricamento firmware
                //il CRC deve essere in ASCII e deve essere di 4 bytes
                if ((packetType == CtzPacketType.Connection) || (packetType == CtzPacketType.FirmwareUpdateStart))
                {
                    crcBytes = crcToAscii(crcBytes);
                }

                for (int i = 0; i < crcBytes.Length; i++)
                {
                    ms.WriteByte(crcBytes[i]);
                }
                ms.WriteByte(0x04);
                retVal = ms.ToArray();
            }
            catch (Exception)
            {
                LoggerManager.Warn("Error in creating packet {0}", packetType);
            }
            return retVal;
        }

        private byte[] crcToAscii(byte[] crcBytes)
        {
            byte mask = 0;
            int shift = 0;
            int j = 0;
            byte[] retVal = new byte[crcBytes.Length * 2];
            for (int i = 0; i < retVal.Length; i++)
            {
                j = i % 2;
                shift = 4 * j;
                mask = (byte)(0x0F << shift);
                retVal[retVal.Length - 1 - i] = (byte)(0x30 + ((crcBytes[i / 2] & mask) >> shift));
            }
            return retVal;
        }


        protected byte[] buildBynaryPacket(CtzObjects ctzObj, byte[] data, CtzPacketType packetType)
        {
            byte[] retVal;
            byte[] objBa = new byte[] { (byte)ctzObj };

            ushort len = 0;
            if (data != null)
                len = (ushort)data.Length;

            byte[] lenBa = BitConverter.GetBytes(len);


            MemoryStream ms = new MemoryStream();
            //Inserisco l'object
            if (ctzObj != CtzObjects.Null)
            {
                ms.Write(objBa, 0, objBa.Length);
            }
            //Inserisco la length
            ms.Write(lenBa, 0, lenBa.Length);

            if (data != null)
                ms.Write(data, 0, data.Length);

            retVal = buildCTZPacket(packetType, ms.ToArray());
            return retVal;
        }


        public byte[] buildConnectionPacket(byte[] psw)
        {
            byte[] retVal = buildCTZPacket(CtzPacketType.Connection, psw);
            return retVal;
        }


        public byte[] buildReadingsRequestPacket()
        {
            byte[] retVal = buildBynaryPacket(CtzObjects.Null, null, CtzPacketType.ReadingsRequest);
            return retVal;
        }

        public byte[] buildAckDataPacket()
        {
            byte[] retVal = buildBynaryPacket(CtzObjects.Null, null, CtzPacketType.ValidData);
            return retVal;
        }

        public byte[] buildNackDataPacket()
        {
            byte[] retVal = buildBynaryPacket(CtzObjects.Null, null, CtzPacketType.InvalidData);
            return retVal;
        }

        public byte[] buildEndSessionPacket()
        {
            byte[] retVal = new byte[] { 0x02, 0x3F, 0x3E, 0x30, 0x00, 0x00, 0x01, 0x22, 0x04 };
            return retVal;
        }

        public byte[] buildRequestPacket(CtzObjects ctzObj)
        {
            byte[] retVal = buildBynaryPacket(ctzObj, null, CtzPacketType.Read);
            return retVal;
        }


        public virtual byte[] buildConnectionParamsPacketPayload(CtzConnectionParameters connParameters)
        {
            MemoryStream ms = new MemoryStream();

            byte[] tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.number, 9));
            ms.Write(tmp, 0, tmp.Length);

            tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.apn, 25));
            ms.Write(tmp, 0, tmp.Length);

            tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.userName, 17));
            ms.Write(tmp, 0, tmp.Length);

            tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.pwd, 17));
            ms.Write(tmp, 0, tmp.Length);

            tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.hostIp, 16));
            ms.Write(tmp, 0, tmp.Length);

            tmp = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(connParameters.serviceIp, 16));
            ms.Write(tmp, 0, tmp.Length);

            tmp = BitConverter.GetBytes(connParameters.localPort);
            ms.Write(tmp, 0, tmp.Length);

            tmp = BitConverter.GetBytes(connParameters.hostPort);
            ms.Write(tmp, 0, tmp.Length);

            tmp = BitConverter.GetBytes(connParameters.servicePort);
            ms.Write(tmp, 0, tmp.Length);

            ms.WriteByte(connParameters.scanPortOrTimeRetry);

            ms.WriteByte(connParameters.tries);

            return ms.ToArray();
        }


        public virtual byte[] buildConnectionParamsPacket(CtzConnectionParameters connParameters)
        {
            byte[] payload = buildConnectionParamsPacketPayload(connParameters);
            byte[] retVal = buildBynaryPacket(CtzObjects.ConnectionParams, payload, CtzPacketType.Write);
            return retVal;
        }

        public byte[] buildSetClockPacket(DateTime dt, bool isDeviceTimeDst)
        {
            MemoryStream ms = new MemoryStream();

            //Ho visto delle trame in cui Change è 1. Potrebbe indicare il DST on
            //Suppongo che change sia il DST
            byte tmp = isDeviceTimeDst ? (byte)1 : (byte)0;
            ms.WriteByte(tmp);

            ms.WriteByte((byte)dt.Second);
            ms.WriteByte((byte)dt.Minute);
            ms.WriteByte((byte)dt.Hour);
            ms.WriteByte((byte)dt.Day);
            ms.WriteByte((dt.DayOfWeek == 0) ? (byte)7 : (byte)dt.DayOfWeek);
            ms.WriteByte((byte)dt.Month);
            byte[] yearBa = BitConverter.GetBytes((ushort)dt.Year);
            ms.Write(yearBa, 0, yearBa.Length);

            byte[] payload = ms.ToArray();

            byte[] retVal = buildBynaryPacket(CtzObjects.Clock, payload, CtzPacketType.Write);
            return retVal;
        }

        public byte[] buildCallingTimePacket(IEnumerable<byte[]> mStructs, byte[] psw, byte? manualTries)
        {
            byte[] payload = buildCallingTimePacketPayload(mStructs, psw, manualTries);
            byte[] retVal = buildBynaryPacket(CtzObjects.Programmation, payload, CtzPacketType.Write);
            return retVal;
        }

        protected byte[] buildCallingTimePacketPayload(IEnumerable<byte[]> mStructBytes, byte[] psw, byte? manualTries)
        {
            //Aggiungere una chiamata di servizio un'ora dopo l'ultima chiamata di dati
            MemoryStream ms = new MemoryStream();

            //Compongo il pacchetto 
            //Attivazione
            writeActivationByte(ms, manualTries);

            //Password:
            //Attenzione!!! Nelle trame prese dal log di comunicazione locale la password 
            //è di 8 bytes. Il nono byte è 00 e la password vale "3030303030303030".
            //Qui uso la password presa da anagrafica, ma non sono sicuro cha sia corretto.
            byte[] pswBa = new byte[9];
            Array.Copy(psw, pswBa, Math.Min(psw.Length, pswBa.Length));
            ms.Write(pswBa, 0, pswBa.Length);

            //Le nove strutture M
            foreach (byte[] item in mStructBytes)
                ms.Write(item, 0, item.Length);

            return ms.ToArray();
        }


        //public byte[][] createMstructsToSend(CallingWindow[] cwArray)
        //{
        //    byte[][] mStructBytes = new byte[MAX_CONN + 1][];

        //    //Aggiungo la chiamata di servizio in posizione MAX_CONN 
        //    //Metto la chiamata di servizio tutti i giorni alle 09:00
        //    byte[] serviceCall = new byte[] { 0x00, 0x09, 0x00, 0x07, 0x00 };

        //    //Lo metto per sicurezza ma non si verifica mai
        //    if (cwArray == null)
        //    {
        //        cwArray = new CallingWindow[0];
        //    }


        //    //In un comando non si possono dare più di 5 finestre di chiamata, mentre il device ne 
        //    //accetta fino ad 8. Tuttavia meglio fare il controllo che il numero di finestre di 
        //    //chiamata da inserire non superi il numero massimo accettabile dal device.
        //    //Su richiesta di Telefonica l'MDM accetta fino ad 8 finestre di chiamata, quindi adesso
        //    //può arrivare un comando per configurare 8 finestre.
        //    int numbOfstructs = Math.Min(MAX_CONN, cwArray.Length);

        //    for (int i = 0; i < numbOfstructs; i++)
        //    {
        //        mStructBytes[i] = callingWindowToMStruct(cwArray[i]);
        //    }

        //    //Completo la matrice con i bytes vuoti
        //    //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti
        //    for (int i = numbOfstructs; i < mStructBytes.Length; i++)
        //    {
        //        mStructBytes[i] = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
        //    }

        //    //Se l'orario della chiamata di servizio coincide con uno della chiamate di comunicazione
        //    //cambio in maniera random il minuto della chiamata di servizio
        //    Random randomMinute = new Random();
        //    while (mStructBytes.FirstOrDefault(ba => ba.SequenceEqual(serviceCall)) != null)
        //    {
        //        serviceCall[0] = (byte)randomMinute.Next(0, 59);
        //    }

        //    //Aggiungo in fondo la chiamata di servizio
        //    Array.Copy(serviceCall, mStructBytes[MAX_CONN], serviceCall.Length);

        //    return mStructBytes;
        //}


        /// <summary>
        /// Create the array of eight M struct that encodes the eight connection 
        /// moments for data Call
        /// </summary>
        /// <param name="cwArray"></param>
        /// <returns></returns>
        public byte[][] createDataCallMstructsToSend(CallingWindow[] cwArray)
        {
            byte[][] dataCallMStructBytes = new byte[MAX_CONN][];

            //Lo metto per sicurezza ma non si verifica mai
            if (cwArray == null)
            {
                cwArray = new CallingWindow[0];
            }

            //In un comando non si possono dare più di 5 finestre di chiamata, mentre il device ne 
            //accetta fino ad 8. Tuttavia meglio fare il controllo che il numero di finestre di 
            //chiamata da inserire non superi il numero massimo accettabile dal device.
            //Su richiesta di Telefonica l'MDM accetta fino ad 8 finestre di chiamata, quindi adesso
            //può arrivare un comando per configurare 8 finestre.
            int numbOfstructs = Math.Min(MAX_CONN, cwArray.Length);

            for (int i = 0; i < numbOfstructs; i++)
            {
                dataCallMStructBytes[i] = callingWindowToMStruct(cwArray[i]);
            }

            //Completo la matrice inserendo delle M structs disabilitate, ossia, delle
            //M structs in cui il byte relativo ai minuti ha valore 61.
            //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti
            for (int i = numbOfstructs; i < dataCallMStructBytes.Length; i++)
            {
                dataCallMStructBytes[i] = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            }

            return dataCallMStructBytes;
        }


        public byte[] callingWindowToMStruct(CallingWindow cw)
        {
            byte[] retVal = new byte[5];
            retVal[0] = cw.start_minute;
            retVal[1] = cw.start_hour;
            retVal[2] = cw.start_day == 0xFF ? (byte)0 : cw.start_day;
            if (cw.start_weekDay == 0xFF)
                retVal[3] = 7;
            else if (cw.start_weekDay == 7)
                retVal[3] = 0;
            else
                retVal[3] = cw.start_weekDay;
            if (cw.start_month == 0xFF)
                retVal[4] = 0;
            else
                retVal[4] = cw.start_month;

            return retVal;
        }

        protected virtual void writeActivationByte(MemoryStream ms, byte? manualTries)
        {
            ms.WriteByte(1);
        }

        public byte[] buildOfflineReadingProgPacket(OfflineReadingData offlineReadingData)
        {
            IEnumerable<byte[]> rdmStructs = offlineReadingData.getRdmStructs();
            if (rdmStructs == null)
            {
                //Ho un errore nella estrazione delle strutture M restituisco null
                return null;
            }

            return buildOfflineReadingProgPacket(offlineReadingData.Active, rdmStructs);
        }

        public byte[] buildDataLoggerReadingProgPacket(DataLoggerReadingDataBase dataLoggerReadingData)
        {
            byte[] payload = dataLoggerReadingData.GetBytes();

            byte[] retVal = buildBynaryPacket(CtzObjects.DataloggerProgram, payload, CtzPacketType.Write);
            return retVal;
        }

        public byte[] buildEmptyDataLoggerReadingProgPacket()
        {
            byte[] payload = getEmptyDataLoggerReadingDataBytes();

            byte[] retVal = buildBynaryPacket(CtzObjects.DataloggerProgram, payload, CtzPacketType.Write);
            return retVal;
        }

        protected virtual byte[] getEmptyDataLoggerReadingDataBytes()
        {
            return new DataLoggerReadingData().GetBytes();
        }

        public byte[] buildOfflineReadingProgPacket(byte active, IEnumerable<byte[]> rdmStructs)
        {
            MemoryStream ms = new MemoryStream(rdmStructs.Sum(t => t.Length) + 1);
            ms.WriteByte(active);
            foreach (byte[] item in rdmStructs)
                ms.Write(item, 0, item.Length);

            byte[] payload = ms.ToArray();

            byte[] retVal = buildBynaryPacket(CtzObjects.OfflineProgram, payload, CtzPacketType.Write);
            return retVal;
        }

        #region pacchetti per firmware upgrade

        public byte[] buildFirmwareUpgradeStartPacket(byte[] frmwPassword)
        {
            //Questo è un po' farragginoso ma permette ai bootloader protocol di intervenire sul payload da inviare
            byte[] payload = bootloaderProtocol.buildFirmwareUpgradeStartPacketPayload(frmwPassword);
            byte[] retVal = buildCTZPacket(CtzPacketType.FirmwareUpdateStart, payload);
            return retVal;
        }

        public byte[] buildFirmwareUpgradeEndPacket(byte[] checkSum)
        {
            //byte[] retVal = new byte[] { 0x02, 0x3A, 0x3E, 0x30, 0x00, 0x00, 0x56, 0x01, 0x04 };

            byte[] payload = bootloaderProtocol.buildFirmwareUpgradeEndPacketPayload(checkSum);
            byte[] retVal = buildCTZPacket(CtzPacketType.FirmwareUpdateEnd, payload);
            return retVal;
        }

        public byte[] buildFirmwarePagePacket(ushort pageNumber, byte[] segment)
        {
            byte[] payload = bootloaderProtocol.buildFirmwarePagePacketPayload(pageNumber, segment);
            byte[] retVal = buildBynaryPacket(CtzObjects.Null, payload, CtzPacketType.FirmwarePageWrite);
            return retVal;
        }

        #endregion pacchetti per firmware upgrade


        #endregion costruzione pacchetti in uscita

        #region utilities

        public int getMaxInterval(IEnumerable<byte[]> mStructBytes)
        {
            int days = 0;
            if (mStructBytes == null)
                return days;

            //mStructBytes é un array di 9 array di bytes. Ognuno dei 9 array contiene una mStruct come 
            //descritta nel protocollo Contazara: Minuto, ora, giorno, giornoSett, mese.
            //I primi 8 array sono relativi agli istanti di chiamata per chiamate di scaricamento dati
            //il nono rappresenta l'istante di chiamata per la chiamata di servizio.
            //Alcuni istanti di chiamata possono essere disabilitati. Prima, per disabilitare un istante di
            //chiamata, si usava una struttura contenente un array di 5 bytes di valore 0, pertanto, per il 
            //calcolo del massimo intervallo, NON si dovevano considerare gli array tutti a zero, altrimenti  
            //avremmo avuto un risultato falsato perchè, secondo le regole del calcolo della periodicità, 
            //un array di bytes tutti a zero porta ad una periodicità di 7 giorni. Per questo motivo avevo 
            //aggiunto una clausola "where" nel foreach sottostante che permetteva di non considerare nel  
            //calcolo della periodicità gli array di bytes che avevano tutti valore 0.
            //FIX_DISABLED_MSTRUCT Da adesso in poi le M struct formate da un array di bytes tutti a 0
            //non hanno più il significato di disabilitare la entry ma significano "Tutte le domeniche alle 00:00"
            //Quindi devo considerare anche loro nel calcolo della periodicità massima, pertanto rimuovo la
            //clausola "where" nel foreach sottostante.
            //In realtà devo eliminare tutte le entry che hanno minuti uguali a 61
            //foreach (byte[] mstruct in mStructBytes.Where(ba =>ba.Any(b=> b!= 0)))
            foreach (byte[] mstruct in mStructBytes.Where(ba => ba[0] != 0x3d))
            {
                if ((mstruct[2] != 0) && (mstruct[3] == 7) && (mstruct[4] != 0))
                {
                    //Perioricità annuale: la periodicità massima. Inutile continuare il ciclo.
                    //posso uscire direttamente.
                    return 366;
                }
                else if ((mstruct[2] != 0) && (mstruct[3] == 7) && (mstruct[4] == 0))
                {
                    //Perioricità mensile
                    days = Math.Max(days, 31);
                }
                else if ((mstruct[2] == 0) && (mstruct[3] != 7))
                {
                    //Periodicità settimanale
                    days = Math.Max(days, 7);
                }
                else if ((mstruct[2] == 0) && (mstruct[3] == 7))
                {
                    //Periodicità giornaliera
                    days = Math.Max(days, 1);
                }
            }

            return days;
        }

        #endregion utilities

        public override void EndSession(bool waitForAnswer)
        {
            throw new NotImplementedException();
        }

        public override MeterCommunicationResult Identification(out IdentifyData identifData)
        {
            throw new NotImplementedException();
        }

        public class CtzConnectionParameters
        {
            public string number;
            public string apn;
            public string userName;
            public string pwd;
            public string hostIp;
            public string serviceIp;
            public ushort localPort;
            public ushort hostPort;
            public ushort servicePort;
            public byte scanPortOrTimeRetry;
            public byte tries;

            public byte RAIMode;
            public byte[] RATTimer = new byte[9];
            public byte[] TAUTimer = new byte[9];
            public byte[] eDRX = new byte[5];
            public byte[] bands = new byte[5];

            // Oggetto 8 della versione 2.0
            public byte NetMode { get; set; }
            public byte TimeRetry1 { get; set; }
            public byte TimeRetry2 { get; set; }
            public byte Tries1 { get; set; }
            public byte Tries2 { get; set; }
        }

        #region strutture che compongono i pacchetti

        public class OfflineReadingData
        {
            //Active indica se dopo la lettura l'hub deve contattare il SAC
            public byte Active { get; set; }

            protected Rdm[] rdmArray;

            public OfflineReadingData()
            {
                Active = 0;
                rdmArray = new Rdm[MAX_READ];
                for (int i = 0; i < MAX_READ; i++)
                {
                    rdmArray[i] = new Rdm();
                }
            }

            public void SetRdmStruct(int index, Rdm rdmStruct)
            {
                rdmArray[index] = rdmStruct;
            }

            public IEnumerable<byte[]> getRdmStructs()
            {
                byte[][] retVal = new byte[MAX_READ][];
                for (int i = 0; i < MAX_READ; i++)
                {
                    retVal[i] = rdmArray[i].GetBytes();
                }
                return retVal;
            }
        }

        //Attenzione questa struttura viene usata per implemetare la struttura RDM
        //e la struttura stop dell'oggetto 7.
        //Nella struttura RDM il campo mode indica il tipo di lettura:
        //0x00 Basica, 0x01 Estesa, 0x02 Completa, 0xN3 giornaliera di N giorni
        //Nella struttura Stop il campo mode indica se dopo la lettura deve fare una connessione o no
        //NB Connection(01h yes, 00h no)
        public class Rdm
        {
            //Il campo mode indica il tipo di lettura:
            //0x00 Basica, 0x01 Estesa, 0x02 Completa, 0xN3 giornaliera di N giorni
            protected byte modeByte;
            public void SetMode(byte value)
            {
                modeByte = value;
            }

            //I bytes della mStruct indicano il momento d lettura
            //minuti, ora, giorno, giorno della settimana, mese 
            protected byte[] mStruct;
            public void SetMstruct(byte[] mstruct)
            {
                mStruct = mstruct;
            }

            public Rdm()
            {
                modeByte = 0;
                //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti      
                mStruct = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            }

            public byte[] GetBytes()
            {
                if (mStruct == null)
                    return null;

                byte[] retVal = new byte[mStruct.Length + 1];
                retVal[0] = modeByte;
                Array.Copy(mStruct, 0, retVal, 1, mStruct.Length);
                return retVal;
            }
        }

        public abstract class DataLoggerReadingDataBase
        {
            public byte Active { get; set; }

            protected byte[][] serialNumbers;

            //public void setSerialNumber(int index, byte[] serialNum)
            //{
            //    serialNumbers[index] = serialNum;
            //}

            public DataLoggerReadingDataBase()
            {
                Active = 0;
                serialNumbers = new byte[MAX_READ][];

                for (int i = 0; i < MAX_READ; i++)
                {
                    serialNumbers[i] = new byte[8];
                }
            }

            public abstract byte[] GetBytes();
        }

        public class DataLoggerReadingData : DataLoggerReadingDataBase
        {
            //public byte active; presente nella classe base
            protected byte intervalByte; //Intervallo di campionamento in minuti
            public void SetInterval(byte value)
            {
                intervalByte = value;
            }

            protected byte readTypeByte;
            public void SetReadType(byte value)
            {
                readTypeByte = value;
            }

            protected byte[][] startMoments;
            protected byte[][] stopMoments;
            //public byte[][] serialNumbers;  presente nella classe base


            public void SetStartMoment(int index, byte[] mStruct)
            {
                startMoments[index] = mStruct;
            }

            public void SetStopMoment(int index, byte[] mStruct)
            {
                stopMoments[index] = mStruct;
            }

            public DataLoggerReadingData()
            {
                Active = 0;
                intervalByte = 0;
                readTypeByte = 0;
                startMoments = new byte[MAX_READ][];
                stopMoments = new byte[MAX_READ][];
                for (int i = 0; i < MAX_READ; i++)
                {
                    //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti
                    startMoments[i] = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
                    stopMoments[i] = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
                }
                serialNumbers = new byte[MAX_READ][];

                for (int i = 0; i < MAX_READ; i++)
                {
                    serialNumbers[i] = new byte[8];
                }
            }

            public override byte[] GetBytes()
            {
                MemoryStream ms = new MemoryStream();
                ms.WriteByte(Active);
                ms.WriteByte(intervalByte);
                ms.WriteByte(readTypeByte);

                for (int i = 0; i < MAX_READ; i++)
                {
                    ms.Write(startMoments[i], 0, startMoments[i].Length);
                }

                for (int i = 0; i < MAX_READ; i++)
                {
                    ms.Write(stopMoments[i], 0, stopMoments[i].Length);
                }

                for (int i = 0; i < MAX_READ; i++)
                {
                    ms.Write(serialNumbers[i], 0, serialNumbers[i].Length);
                }

                return ms.ToArray();
            }
        }

        #endregion strutture che compongono i pacchetti
    }


    public enum CtzConnectionType : byte
    {
        InitialConnection = 0x30,         //0 – Conexión inicial: Montaje circuito en proveedor
        Production = 0x31,                //Verificación en Contazara
        InitialInstallation = 0x32,       //Puesta en marcha en instalación
        DataDownload = 0x33,              //Descarga: Solicitud de descarga de datos
        OpenSession = 0x34,               //Sesión abierta
        Reset = 0x35,                     //Se ha producido un reset en el PLR, solo es necesario poner en hora el PLR para que recupere la programación.
        Service = 0x36,                   //Mantenimiento del PLR
        InstallationValidation = 0x37,    //Validación de instalación
        DataDownloadManual = 0x38,        //Data download lanciata manualmente
        FirmwareDownloadContinue = 0x3D,  //Continuazione del firmwareDownload (solo bootloader D.xx6 e oltre)
        Null = 0xFF
    }

    public enum CtzDeviceProtocol : byte
    {
        Unknown = 0,
        Rev00 = 1,
        Rev01 = 2,
        Rev02 = 3,
        Rev10 = 4,
        Rev20 = 5
    }

    public enum CtzSessionOpenPacketFormat
    {
        Unknown,
        Rev_00_01_02,
        Rev_10,
        Rev_20
    }

    public enum BootLoaderType
    {
        Unknown,
        BlRev0_Rev01_D0_like,
        BlRev1_Rev10_E6_like,
        BlRev2_Rev10_E6_like_plus,  //E6 like con  1) codice 3D    2) checksum nel pacchetto di chiusura download
    }
}
