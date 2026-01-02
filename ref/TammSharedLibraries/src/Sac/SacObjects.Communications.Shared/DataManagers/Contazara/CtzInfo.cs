namespace SACObjects.Communications.DataManagers
{
    public class CtzInfo
    {
        public static readonly int MAX_READ = 8;  //Numero massimo di istanti di lettura: strutture RDM nell'oggetto 6

        public enum CtzDeviceType : byte
        {
            Unknown = 0,
            Hub = 1,
            NbMeter = 2,
            StaticMeter = 3
        }

        public enum CtzPacketType : byte
        {
            Connection = 0,
            Write = 1,
            Read = 2,
            EndOfSession = 3,
            DataRecord = 4,
            DataEnd = 5,
            ReadingsRequest = 6,
            InvalidData = 7,
            ValidData = 8,

            FirmwareUpdateStart = 9,
            FirmwarePageWrite = 10,
            FirmwareUpdateEnd = 11,
            FirmwarePageOk = 12,
            FirmwarePageFail = 13,

            Null = 255,
        }

        public enum CtzObjects : byte
        {
            Null = 0x00,
            Configuration = 0x30,
            Programmation = 0x31,
            Clock = 0x32,
            System = 0x33,
            Status = 0x34,
            Factory = 0x35,
            OfflineProgram = 0x36,
            DataloggerProgram = 0x37,
            ConnectionParams = 0x38,
            Swap = 0x40,
            ModemFotaWindow = 0x41,
        }

        public static class CtzObjectInfo
        {
            private readonly static byte[][] packetTypes;

            static CtzObjectInfo()
            {
                packetTypes = new byte[14][];

                packetTypes[0] = new byte[] { 0x3F, 0x3B, 0x38 };   //Connessione
                packetTypes[1] = new byte[] { 0x3F, 0x38 };         //Scrittura
                packetTypes[2] = new byte[] { 0x3F, 0x39 };         //Lettura
                packetTypes[3] = new byte[] { 0x3F, 0x3E };         //Fine Sessione
                packetTypes[4] = new byte[] { 0x3F, 0x34, 0x32 };   //Record di dati
                packetTypes[5] = new byte[] { 0x3F, 0x34, 0x33 };   //Fine dei dati
                packetTypes[6] = new byte[] { 0x3F, 0x34, 0x35 };   //Richiesta di dati
                packetTypes[7] = new byte[] { 0x3F, 0x34, 0x36 };   //Trama dati errata
                packetTypes[8] = new byte[] { 0x3F, 0x34, 0x37 };   //Trama dati corretta

                packetTypes[9] = new byte[] { 0x3A, 0x39, 0x38 };   //Firmware update start
                packetTypes[10] = new byte[] { 0x3A, 0x3C, 0x30 };   //Firmware page write
                packetTypes[11] = new byte[] { 0x3A, 0x3E, 0x30 };   //Firmware update end
                packetTypes[12] = new byte[] { 0x3A, 0x32, 0x30 };   //Firmware update ready/Firmware page ok
                packetTypes[13] = new byte[] { 0x3A, 0x31, 0x30 };   //Firmware page fail
            }

            public static CtzPacketType getPacketType(byte[] packet)
            {
                if ((packet == null) || (packet.Length == 0))
                    return CtzPacketType.Null;

                switch (packet[1])
                {
                    case 0x3a:
                        return getFirmwarePackeType(packet);

                    case 0x3f:
                        return getCommPacketType(packet);

                    default:
                        return CtzPacketType.Null;
                }
            }

            public static byte[] getBytes(CtzPacketType packetType)
            {
                return packetTypes[(int)packetType];
            }

            // pacchetti normali

            private static CtzPacketType getCommPacketType(byte[] packet)
            {
                if ((packet == null) || (packet.Length == 0))
                    return CtzPacketType.Null;

                switch (packet[2])
                {
                    case 0x3b:
                        return CtzPacketType.Connection;

                    case 0x38:
                        return CtzPacketType.Write;

                    case 0x39:
                        return CtzPacketType.Read;

                    case 0x3e:
                        return CtzPacketType.EndOfSession;

                    case 0x34:
                        return getDataPacketType(packet);
                }
                return CtzPacketType.Null;
            }

            private static CtzPacketType getDataPacketType(byte[] packet)
            {
                if ((packet == null) || (packet.Length == 0))
                    return CtzPacketType.Null;

                switch (packet[3])
                {
                    case 0x32:
                        return CtzPacketType.DataRecord;

                    case 0x33:
                        return CtzPacketType.DataEnd;

                    case 0x35:
                        return CtzPacketType.ReadingsRequest;

                    case 0x36:
                        return CtzPacketType.InvalidData;

                    case 0x37:
                        return CtzPacketType.ValidData;
                }
                return CtzPacketType.Null;

            }


            //pacchetti scaricamento firmware

            private static CtzPacketType getFirmwarePackeType(byte[] packet)
            {
                if ((packet == null) || (packet.Length == 0))
                    return CtzPacketType.Null;

                switch (packet[2])
                {
                    case 0x39:
                        return CtzPacketType.FirmwareUpdateStart;

                    case 0x3c:
                        return CtzPacketType.FirmwarePageWrite;

                    case 0x3e:
                        return CtzPacketType.FirmwareUpdateEnd;

                    case 0x32:
                        return CtzPacketType.FirmwarePageOk;

                    case 0x31:
                        return CtzPacketType.FirmwarePageFail;
                }
                return CtzPacketType.Null;
            }

        }

    }
}
