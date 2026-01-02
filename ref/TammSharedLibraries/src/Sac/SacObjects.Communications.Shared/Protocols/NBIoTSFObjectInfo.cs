using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.Protocols
{
    public static class NBIotSFObjectInfo
    {
        private static NBIoTSFControlCode[] readResponses = new NBIoTSFControlCode[] { NBIoTSFControlCode.ReadAck, NBIoTSFControlCode.ReadAddrAck, NBIoTSFControlCode.ReadKeyAck, NBIoTSFControlCode.ReadNack, NBIoTSFControlCode.ReadAddrNack, NBIoTSFControlCode.ReadKeyNack };
        private static NBIoTSFControlCode[] writeResponses = new NBIoTSFControlCode[] { NBIoTSFControlCode.WriteAck, NBIoTSFControlCode.WriteAddrAck, NBIoTSFControlCode.WriteNack, NBIoTSFControlCode.WriteAddrNack };
        private static NBIoTSFControlCode[] acks = new NBIoTSFControlCode[] { NBIoTSFControlCode.ReadAck, NBIoTSFControlCode.ReadAddrAck, NBIoTSFControlCode.WriteAck, NBIoTSFControlCode.ReadKeyAck, NBIoTSFControlCode.WriteAddrAck, NBIoTSFControlCode.MotorAck };
        private static NBIoTSFControlCode[] nacks = new NBIoTSFControlCode[] { NBIoTSFControlCode.ReadNack, NBIoTSFControlCode.ReadAddrNack, NBIoTSFControlCode.WriteNack, NBIoTSFControlCode.ReadKeyNack, NBIoTSFControlCode.WriteAddrNack, NBIoTSFControlCode.MotorNack };

        public static bool isAnAckMessage(byte b)
        {
            if (!((IEnumerable<byte>)Enum.GetValues(typeof(NBIoTSFControlCode))).Contains(b))
            {
                return false;
            }
            return acks.Contains((NBIoTSFControlCode)b);
        }

        public static bool isANackMessage(byte b)
        {
            if (!((IEnumerable<byte>)Enum.GetValues(typeof(NBIoTSFControlCode))).Contains(b))
            {
                return false;
            }
            return nacks.Contains((NBIoTSFControlCode)b);
        }

        public static bool isAResponseToRead(byte b)
        {
            if (!((IEnumerable<byte>)Enum.GetValues(typeof(NBIoTSFControlCode))).Contains(b))
            {
                return false;
            }
            return readResponses.Contains((NBIoTSFControlCode)b);
        }

        public static bool isAResponseToWrite(byte b)
        {
            if (!((IEnumerable<byte>)Enum.GetValues(typeof(NBIoTSFControlCode))).Contains(b))
            {
                return false;
            }
            return writeResponses.Contains((NBIoTSFControlCode)b);
        }
    }

    public enum NBIoTSFObjId : ushort
    {
        NullStruct = 0x0000,
        MoneyParameter = 0x50A3,
        ReportPeriod = 0x6030,
        ValveControl = 0x6036,
        ModeSwitch = 0x6038,
        NetParamPrimary = 0x6040,
        NetParamBackup = 0x6041,
        ReportReading = 0x6044,
        FrmwDwldInit = 0x6071,
        FrmwSegmentDwld = 0x6072,
        FirmwareRun = 0x6073,
        AlertLimit = 0x60AC,
        ReadTotalizer = 0x901F,
        ReportRegistration = 0x9066,
        HistoryDay = 0xD120,
        HistoryHour = 0xD121,
        HistoryMonth = 0xD122,
    }

    public enum NBIoTSFControlCode : byte
    {
        Null = 0x00,

        //Push
        Push = 0xA0,
        
        //Function codes
        Read = 0x01,
        //ReadAddr = 0x03,
        Write = 0x04,
        //ReadKey = 0x09,
        //WriteAddr = 0x15,
        //Motor = 0x16,
        SetClockAck = 0x020,
        
        //Ack codes
        ReadAck = 0x81,
        ReadAddrAck = 0x83,
        WriteAck = 0x84,
        ReadKeyAck = 0x89,
        WriteAddrAck = 0x95,
        MotorAck = 0x96,
        
        //Nack codes
        ReadNack = 0xC1,
        ReadAddrNack = 0xC3,
        WriteNack = 0xC4,
        ReadKeyNack = 0xC9,
        WriteAddrNack = 0xD5,
        MotorNack = 0xD6,
    }
}
