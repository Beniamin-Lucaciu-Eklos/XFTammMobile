using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class MacR6Z0DpTableIndex : DpTableIndex
    {
        /*
        IndexInTable 0: Description: "V", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x79
        IndexInTable 1: Description: "dV", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x57
        IndexInTable 2: Description: "V2", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x79
        IndexInTable 3: Description: "dV2", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x57
        IndexInTable 4: Description: "Serial Number", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 5: Description: "Gasmeter S/N", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 6: Description: "Device Type", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 7: Description: "Date/Time", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 8: Description: "Battery Lvl", MeterUnit: "%", IndexField: 0x00, AdditionaInfo: 0x14
        IndexInTable 9: Description: "ETL", MeterUnit: "dni", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 10: Description: "Modem Temp.", MeterUnit: "'C", IndexField: 0x00, AdditionaInfo: 0x12
        IndexInTable 11: Description: "CSQ", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 12: Description: "Time billing period", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 13: Description: "V billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x19
        IndexInTable 14: Description: "dV billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 15: Description: "V2 billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x19
        IndexInTable 16: Description: "dV2 billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 17: Description: "Time dVh max p.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 18: Description: "dVh max p.", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 19: Description: "dV2h max p.", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 20: Description: "Session Status", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 21: Description: "Last Login Try", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x14
        IndexInTable 22: Description: "Update Schedule Type", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 23: Description: "Schedule Type", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 24: Description: "Report Hour", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 25: Description: "Report Day", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 26: Description: "Registration Report Hours", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 27: Description: "Report Delay", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 28: Description: "Report Repeat Number", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 29: Description: "Report Repeat Cycle", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 30: Description: "Registration period", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 31: Description: "imp LF", MeterUnit: "dm3/imp", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 32: Description: "imp LF2", MeterUnit: "dm3/imp", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 33: Description: "Hs", MeterUnit: "MJ/m3", IndexField: 0x00, AdditionaInfo: 0x37
        IndexInTable 34: Description: "PIN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 35: Description: "APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 36: Description: "Update APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 37: Description: "Data Server Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 38: Description: "Script Path", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 39: Description: "Encryption On/Off", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 40: Description: "HTTP On/Off", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 41: Description: "Time Auto Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 42: Description: "Standard Date Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 43: Description: "Daylight Date Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 44: Description: "Standard Bias", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x32
        IndexInTable 45: Description: "Daylight Bias", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x32
        IndexInTable 46: Description: "NTP Server", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 47: Description: "Limit OC", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x37
        IndexInTable 48: Description: "Alarm Cfg", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 49: Description: "LCD Conf", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 50: Description: "Pulse Inputs Status", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 51: Description: "Data Logging Read", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 52: Description: "Erasing", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 53: Description: "Serv Menu", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 54: Description: "GM Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 55: Description: "GM Pass", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 56: Description: "Latitude", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 57: Description: "Longitude", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 58: Description: "Tel Num", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 59: Description: "Program Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 60: Description: "Bootloader Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 61: Description: "Modem Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 62: Description: "Modem Program CRC", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 63: Description: "DP Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 64: Description: "ZD Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 65: Description: "IP Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 66: Description: "ICCID", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 67: Description: "IMEI", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 68: Description: "CGI", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 69: Description: "BTS", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 70: Description: "Work Mode", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 71: Description: "Update Path", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 72: Description: "FTP Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 73: Description: "FTP User", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 74: Description: "FTP Pass", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 75: Description: "AES key", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 76: Description: "No SIM", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 77: Description: "No Log GSM", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 78: Description: "Low Lvl CSQ", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 79: Description: "No Log APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 80: Description: "No TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 81: Description: "Connect TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 82: Description: "Disconnect TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 83: Description: "Connect Time TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 84: Description: "No FTP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 85: Description: "No NTP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 86: Description: "Resets", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 87: Description: "Modem Turn On", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 88: Description: "Uptime", MeterUnit: "min", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 89: Description: "Timelife", MeterUnit: "dni", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 90: Description: "Voltage Drop", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 91: Description: "Modem Timeout", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 92: Description: "Max Data Limit", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 93: Description: "Battery Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 94: Description: "Memory Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 95: Description: "RING Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 96: Description: "Erasing Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 97: Description: "Reset source", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 98: Description: "Loading Cap Ratio", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x14
        IndexInTable 99: Description: "Loading Cap Timeout", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 100: Description: "Acc On/Off", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        */

        #region Get ObjectsID and Index

        private (int indexInTable, Gm3ObjectId gm3ObjectId)[] MacR6Z0ObjectsIndexTable = new (int indexInTable, Gm3ObjectId gm3ObjectId)[]
        {
            (4, Gm3ObjectId.PDR),
            (5, Gm3ObjectId.SerialNumber1),
            (7, Gm3ObjectId.DateTime),
            (8, Gm3ObjectId.BatteryLevel),
            (11, Gm3ObjectId.CSQ),
            (12, Gm3ObjectId.TotBilling1Time),
            (13, Gm3ObjectId.TotBilling1),
            (15, Gm3ObjectId.TotBilling2),
            (24, Gm3ObjectId.ReportHour),
            (25, Gm3ObjectId.ReportDayMonth),
            (27, Gm3ObjectId.ReportDelay),
            (31, Gm3ObjectId.ImpLF),
            (32, Gm3ObjectId.ImpLF2),
            (34, Gm3ObjectId.Pin),
            (35, Gm3ObjectId.Apn),
            (37, Gm3ObjectId.SacReference),
            (59, Gm3ObjectId.ProgramVersion),
            (60, Gm3ObjectId.BootLoaderVersion),
            (93, Gm3ObjectId.BatteryCounter),
        };

        public override int GetTableIndexFor(Gm3ObjectId gmeObjectId)
        {
            int retVal = base.GetTableIndexFor(gmeObjectId);
            if (retVal != -1)
                return retVal;

            return GetTableIndexFor(gmeObjectId, MacR6Z0ObjectsIndexTable, "MacR6Z0");
        }

        public override Gm3ObjectId GetObjectIdFor(int indexInTable)
        {
            Gm3ObjectId retVal = base.GetObjectIdFor(indexInTable);
            if (retVal != Gm3ObjectId.Undefined)
                return retVal;

            return GetObjectIdFor(indexInTable, MacR6Z0ObjectsIndexTable, "MacR6Z0");
        }

        #endregion Get ObjectsID and Index
    }
}
