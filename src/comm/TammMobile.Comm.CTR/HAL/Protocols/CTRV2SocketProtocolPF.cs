using System;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Devices;

namespace TammMobile.Comm.Ctr.HAL.Protocols
{
    public class CTRV2SocketProtocolPF : CTRV2SocketProtocol
    {
        public int erasingBlockSize = 4096;
        public int segmentSize = 512;

        public CTRV2SocketProtocolPF(BaseDevice socketDev) : base(socketDev)
        {
        }

        public ushort sendEraseCmd(ushort number)
        {
            ushort crc;
            ushort id = getNewId();
            ushort retId = id;
            byte[] buffer = new byte[12];

            buffer[0] = (byte)0;	                        	// slave
            buffer[1] = (byte)0xE0;			                    // codice protocollo
            buffer[2] = (byte)((id >> 8) & 0xFF);	            // id (h)
            buffer[3] = (byte)((id) & 0xFF);	                // id (l)
            buffer[4] = (byte)0;			                    // size (h)
            buffer[5] = (byte)12;		                    	// size (l)
            buffer[6] = (byte)DwldCommand.EraseBlock;			// codice operazione
            buffer[7] = (byte)1;		                    	// id area
            buffer[8] = (byte)((number >> 8) & 0xFF);
            buffer[9] = (byte)((number) & 0xFF);

            crc = calc_crc(buffer, 10);

            buffer[10] = (byte)((crc >> 8) & 0xFF);         	// msg crc (h)
            buffer[11] = (byte)((crc) & 0xFF);              	// msg crc (l)

            string sBuffer = HexFormat(buffer);
            LoggerManager.GetInstance().Write(string.Format("sendEraseCmd: {0}", sBuffer), LoggerLevel.Debug, LoggerTypes.TextFile);
            _device.Send(buffer);
            IncrementMessageSentCounter(buffer.Length);

            LoggerManager.GetInstance().Write(string.Format("id = {0}, retId = {1}", id, retId), LoggerLevel.Debug, LoggerTypes.TextFile);
            return retId;
        }

        public ushort sendSegment(byte[] segmentToSend, uint address)
        {
            ushort crc;
            ushort id = getNewId();
            byte[] buffer = new byte[16 + segmentToSend.Length];

            buffer[0] = (byte)0;		                                	// slave
            buffer[1] = (byte)0xE0;                         				// codice protocollo
            buffer[2] = (byte)((id >> 8) & 0xFF);
            buffer[3] = (byte)((id) & 0xFF);
            buffer[4] = (byte)(((16 + segmentToSend.Length) >> 8) & 0xFF);	// size (h)
            buffer[5] = (byte)(((16 + segmentToSend.Length)) & 0xFF);	    // size (l)
            buffer[6] = (byte)DwldCommand.WriteSegment;			    	// codice operazione
            buffer[7] = (byte)1;			                                // id area
            buffer[8] = (byte)((address >> 24) & 0xFF);	                    // start address
            buffer[9] = (byte)((address >> 16) & 0xFF);
            buffer[10] = (byte)((address >> 8) & 0xFF);
            buffer[11] = (byte)((address) & 0xFF);
            buffer[12] = (byte)((segmentToSend.Length >> 8) & 0xFF);        // dimensione
            buffer[13] = (byte)((segmentToSend.Length) & 0xFF);

            Array.Copy(segmentToSend, 0, buffer, 14, segmentToSend.Length); //dati

            crc = calc_crc(buffer, 14 + segmentToSend.Length);

            buffer[14 + segmentToSend.Length] = (byte)((crc >> 8) & 0xFF);	// crc (h)
            buffer[15 + segmentToSend.Length] = (byte)((crc) & 0xFF);	    // crc (l)

            string sBuffer = HexFormat(buffer);
            LoggerManager.GetInstance().Write(string.Format("sendSegment: {0}", sBuffer), LoggerLevel.Debug, LoggerTypes.TextFile);
            _device.Send(buffer);
            IncrementMessageSentCounter(buffer.Length);

            return id;
        }

        public ushort sendValidationCmd(ushort fileCRC, uint fileLength)
        {
            ushort crc;
            ushort id = getNewId();
            byte[] buffer = new byte[16];

            buffer[0] = (byte)0;	                        	// slave
            buffer[1] = (byte)0xE0;                 			// codice protocollo
            buffer[2] = (byte)((id >> 8) & 0xFF);	            // id (h)
            buffer[3] = (byte)((id) & 0xFF);                	// id (l)
            buffer[4] = (byte)0;	                    		// size (h)
            buffer[5] = (byte)16;	                    		// size (l)
            buffer[6] = (byte)DwldCommand.ValidateFirmware;	// codice operazione
            buffer[7] = (byte)1;			                    // id area
            buffer[8] = (byte)((fileLength >> 24) & 0xFF);
            buffer[9] = (byte)((fileLength >> 16) & 0xFF);
            buffer[10] = (byte)((fileLength >> 8) & 0xFF);
            buffer[11] = (byte)(fileLength & 0xFF);
            buffer[12] = (byte)((fileCRC >> 8) & 0xFF);         // file crc (h)
            buffer[13] = (byte)((fileCRC) & 0xFF);	            // file crc (l)

            crc = calc_crc(buffer, 14);

            buffer[14] = (byte)((crc >> 8) & 0xFF);	            // msg crc (h)
            buffer[15] = (byte)((crc) & 0xFF);	                // msg crc (l)

            string sBuffer = HexFormat(buffer);

            LoggerManager.GetInstance().Write(string.Format("sendValidationCmd: {0}", sBuffer), LoggerLevel.Debug, LoggerTypes.TextFile);
            _device.Send(buffer);
            IncrementMessageSentCounter(buffer.Length);

            return id;
        }


        public ushort sendValidationCmdDt(ushort fileCRC, uint fileLength, DateTime valDate)
        {
            ushort crc;
            ushort id = getNewId();
            byte[] buffer = new byte[21];

            buffer[0] = (byte)0;	                             	// slave
            buffer[1] = (byte)0xE0;                 			    // codice protocollo
            buffer[2] = (byte)((id >> 8) & 0xFF);	                // id (h)
            buffer[3] = (byte)((id) & 0xFF);                    	// id (l)
            buffer[4] = (byte)0;	                     		    // size (h)
            buffer[5] = (byte)21;	                    		    // size (l)
            buffer[6] = (byte)DwldCommand.ValidateFirmwareDT;	// codice operazione
            buffer[7] = (byte)1;			                        // id area
            buffer[8] = (byte)((fileLength >> 24) & 0xFF);
            buffer[9] = (byte)((fileLength >> 16) & 0xFF);
            buffer[10] = (byte)((fileLength >> 8) & 0xFF);
            buffer[11] = (byte)(fileLength & 0xFF);
            buffer[12] = (byte)((fileCRC >> 8) & 0xFF);              // file crc (h)
            buffer[13] = (byte)((fileCRC) & 0xFF);	                 // file crc (l)
            buffer[14] = (byte)(valDate.Year - 2000);
            buffer[15] = (byte)valDate.Month;
            buffer[16] = (byte)valDate.Day;
            buffer[17] = (byte)valDate.Hour;
            buffer[18] = (byte)valDate.Minute;

            crc = calc_crc(buffer, 19);

            buffer[19] = (byte)((crc >> 8) & 0xFF);	            // msg crc (h)
            buffer[20] = (byte)((crc) & 0xFF);	                // msg crc (l)

            string sBuffer = HexFormat(buffer);

            LoggerManager.GetInstance().Write(string.Format("sendValidationCmdDt: {0}", sBuffer), LoggerLevel.Debug, LoggerTypes.TextFile);
            _device.Send(buffer);
            IncrementMessageSentCounter(buffer.Length);

            return id;
        }


        public int receiveCmdAnswer(ref bool done, int timeout, byte cmdCode, ushort requestCmdId)
        {
            done = false;
            byte[] answerBuffer = new byte[128];
            ushort answerCmdId = 0;
            ushort size = 0;
            ushort msgCrc = 0;
            ushort myCrc = 0;

            int nRxBytes = _device.Receive(answerBuffer, timeout); //Non è possibile usare la ExpectedLength perchè non è nota a priori la lunghezza del pacchetto di risposta (cmq è molto piccolo)

            //La lunghezza della risposta è di 10 bytes
            if (nRxBytes >= 10)
            {
                IncrementMessageReceivedCounter(nRxBytes);

                answerCmdId = (ushort)((ushort)(answerBuffer[2] << 8) + (ushort)answerBuffer[3]);
                size = (ushort)((ushort)(answerBuffer[4] << 8) + (ushort)answerBuffer[5]);
                msgCrc = (ushort)((ushort)(answerBuffer[size - 2] << 8) + (ushort)answerBuffer[size - 1]);

                //Gli ultimi due bytes sono dedicati al CRC percio' ci devono essere almeno tre bytes
                if (size > 2)
                {
                    myCrc = calc_crc(answerBuffer, size - 2);

                    LoggerManager.GetInstance().Write(string.Format("msgCrc = {0}, myCrc = {1}", msgCrc, myCrc), LoggerLevel.Debug, LoggerTypes.TextFile);

                    //Implemento qui la funzione di parsing della risposta vista nelle classi C++
                    if ((msgCrc == myCrc) &&
                        (answerBuffer[6] == cmdCode + 0x80) &&
                        (answerBuffer[7] == 0) &&
                        (answerCmdId == requestCmdId))
                    {
                        done = true;
                    }
                }
            }

            return nRxBytes;
        }


        //I seguenti metodi sono le traduzioni dei metodi C++ forniti da Fiorentini per la procedura di download
        //Per prova li metto qui con l'intenzione di metterli in un posto piu' appropriato una volta che se 
        //ne sia accertato e consolidato il funzionamento

        //Simone:
        //il calcolo del CRC corrisponde allo standard CRC-16 MODBUS LSBF con i byte del risultato swappati
        //Spostati in CrcHelper.cs
        //Il seguente calcolo del CRC implica il caricamento in memoria dell'intero file
        //Per ovviare questo inconveniente (pesante in caso di molti download contemporanei) procedo al calcolo
        //del CRC a pezzi, via via che vengono letti e spediti. Il risultato finale viene usato solo in fase di attivazione
        //quindi a download completato.
        public ushort calc_crc(byte[] buffer, int length)
        {
            throw new NotImplementedException();
            //Calcolo con la procedura standard
            //UInt16 tmp = CRC16_MODBUS_l.Crc.Calculate(buffer, 0, length);
            ////e swap del risultato per non dovere modificare il codice
            //return (UInt16)((tmp << 8) | (tmp >> 8));
        }

        //public ushort calc_crc(FileStream firmwareFile)
        //{
        //    // Read the source file into a byte array (from MSDN)
        //    byte[] bytes = new byte[firmwareFile.Length];
        //    int numBytesToRead = (int)firmwareFile.Length;
        //    int numBytesRead = 0;
        //    while (numBytesToRead > 0)
        //    {
        //        // Read may return anything from 0 to numBytesToRead. 
        //        int n = firmwareFile.Read(bytes, numBytesRead, numBytesToRead);
        //        // Break when the end of the file is reached.
        //        if (n == 0)
        //            break;
        //        numBytesRead += n;
        //        numBytesToRead -= n;
        //    }
        //    return calc_crc(bytes, bytes.Length);
        //}

        private static ushort idUnivoco = 0;
        private ushort getNewId()
        {
            return (++idUnivoco);
        }
        public override CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.structToByteArray());

            //    if (genPkt instanceof CTR)
            //    {
            //     packet.functionCode = CTRFunctions.APP_ACK.Code;
            //     packet.structCode = CTRStructs.NONE.Code.getUByteValue();
            //    }
            //    else 
            if (genPkt is CTRQV2_WriteRegisterData)
            {
                packet.byFunct = (byte)CTRFunction.Write;
                packet.byStruct = (byte)CTRStruct.Register;
            }
            if (genPkt is CTRV2Q_ExecuteData)
            {
                packet.byFunct = (byte)CTRFunction.Execute;
                packet.byStruct = (byte)CTRStruct.Register;
            }

            return packet;
        }
    }

    public enum DwldCommand
    {
        EraseBlock = 0x01,
        WriteSegment = 0x02,
        ValidateFirmware = 0x10,
        ValidateFirmwareDT = 0x11
    }
}
