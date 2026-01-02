using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class MacR6IoTDpTableIndex : DpTableIndex
    {
        /*
        IndexInTable 0: Description: "V1", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x79
        IndexInTable 1: Description: "dV1", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x57
        IndexInTable 2: Description: "V2", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x79
        IndexInTable 3: Description: "dV2", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x57
        IndexInTable 4: Description: "Device Type", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 5: Description: "Serial Number", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 6: Description: "Gasmeter S/N 1", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 7: Description: "Gasmeter S/N 2", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 8: Description: "Date/Time", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 9: Description: "Battery Lvl", MeterUnit: "%", IndexField: 0x00, AdditionaInfo: 0x14
        IndexInTable 10: Description: "Events", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 11: Description: "Session Status", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 12: Description: "Session Status Prev.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 13: Description: "RAT Act.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 14: Description: "GSM operator", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 15: Description: "CSQ", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 16: Description: "CGI", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 17: Description: "V Time billing period", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 18: Description: "V1 billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x19
        IndexInTable 19: Description: "dV1 billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 20: Description: "V2 billing period", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x19
        IndexInTable 21: Description: "dV2 billing period", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 22: Description: "Time dV1h max p.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 23: Description: "dV1h max p.", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 24: Description: "Time dV2h max p.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 25: Description: "dV2h max p.", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x17
        IndexInTable 26: Description: "Cl. billing period hour", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 27: Description: "Cl. billing period day", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 28: Description: "Report Hour", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 29: Description: "Report Day (Week)", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 30: Description: "Report Day (Month)", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 31: Description: "Report Delay", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 32: Description: "Report Repeat Number", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 33: Description: "Report Repeat Cycle", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 34: Description: "Registration Report Hours", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 35: Description: "Report Composition", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 36: Description: "Report Frame", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 37: Description: "Data Logging Read", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 38: Description: "Modem Alarm Cfg", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 39: Description: "Registration period", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 40: Description: "RAT 1", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 41: Description: "RAT 2", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 42: Description: "Band LTE-M", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 43: Description: "Band NB-IoT", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 44: Description: "PSM ActiveTime T3324", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 45: Description: "PSM TAU T3412", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 46: Description: "Operator Mode", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 47: Description: "Operator Code", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 48: Description: "PIN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 49: Description: "APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 50: Description: "Update APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 51: Description: "Data Server Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 52: Description: "Script Path", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 53: Description: "Data protocol", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 54: Description: "Transmision protocol", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 55: Description: "Transparent Timeout", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 56: Description: "Transparent Mode Schedule", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 57: Description: "Login Time", MeterUnit: "s", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 58: Description: "NTP Server", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 59: Description: "Clock Offset", MeterUnit: "s", IndexField: 0x00, AdditionaInfo: 0x32
        IndexInTable 60: Description: "Time Auto Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 61: Description: "Standard Date Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 62: Description: "Daylight Date Change", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 63: Description: "Standard Bias", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x32
        IndexInTable 64: Description: "Daylight Bias", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x32
        IndexInTable 65: Description: "Update Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 66: Description: "Update Type", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 67: Description: "Update Day", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 68: Description: "Update Hour", MeterUnit: "h", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 69: Description: "Update Delay", MeterUnit: "min", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 70: Description: "Site ID", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 71: Description: "Latitude", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 72: Description: "Longitude", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 73: Description: "imp LF", MeterUnit: "dm3/imp", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 74: Description: "imp LF2", MeterUnit: "dm3/imp", IndexField: 0x00, AdditionaInfo: 0x36
        IndexInTable 75: Description: "V1 max", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 76: Description: "V2 max", MeterUnit: "m3", IndexField: 0x00, AdditionaInfo: 0x39
        IndexInTable 77: Description: "Pulse Inputs Status", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 78: Description: "Program Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 79: Description: "Bootloader Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 80: Description: "DP Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 81: Description: "ZD Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 82: Description: "Memory Program CRC", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 83: Description: "Device Program CRC", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 84: Description: "Hardware configuration", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 85: Description: "Modem Ver", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 86: Description: "IP Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 87: Description: "ICCID", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 88: Description: "IMEI", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x1C
        IndexInTable 89: Description: "LCD Conf", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 90: Description: "Limit OC", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x37
        IndexInTable 91: Description: "GM Address", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 92: Description: "GM Read Auth On/Off", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 93: Description: "GM Pass 000", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 94: Description: "GM Pass 001", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 95: Description: "Task modem", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x35
        IndexInTable 96: Description: "Customer Name", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x3C
        IndexInTable 97: Description: "Work Mode", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 98: Description: "Erasing", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 99: Description: "Serv Menu", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x34
        IndexInTable 100: Description: "Last Login Try", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x14
        IndexInTable 101: Description: "No SIM", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 102: Description: "No Log GSM", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 103: Description: "Low Lvl CSQ", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 104: Description: "No Log APN", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 105: Description: "No TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 106: Description: "Connect TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 107: Description: "Disconnect TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 108: Description: "Connect Time TCP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 109: Description: "No FTP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 110: Description: "No NTP", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 111: Description: "Resets", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 112: Description: "Modem Turn On", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 113: Description: "Modem Working Time", MeterUnit: "s", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 114: Description: "Uptime", MeterUnit: "min", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 115: Description: "Timelife", MeterUnit: "dni", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 116: Description: "Voltage Drop", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 117: Description: "Modem Timeout", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 118: Description: "Battery Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x16
        IndexInTable 119: Description: "Memory Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 120: Description: "RING Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 121: Description: "Erasing Counter", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 122: Description: "Reset source", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        IndexInTable 123: Description: "PomVbat bin", MeterUnit: "", IndexField: 0x00, AdditionaInfo: 0x15
        */

        #region Get ObjectsID and Index

        private (int indexInTable, Gm3ObjectId gm3ObjectId)[] MacR6IoTObjectsIndexTable = new (int indexInTable, Gm3ObjectId gm3ObjectId)[]
        {
            (5, Gm3ObjectId.PDR),
            (6, Gm3ObjectId.SerialNumber1),
            (7, Gm3ObjectId.SerialNumber2),
            (8, Gm3ObjectId.DateTime),
            (9, Gm3ObjectId.BatteryLevel),
            (15, Gm3ObjectId.CSQ),
            (17, Gm3ObjectId.TotBilling1Time),
            (18, Gm3ObjectId.TotBilling1),
            (20, Gm3ObjectId.TotBilling2),
            (26, Gm3ObjectId.OFG),
            (28, Gm3ObjectId.ReportHour),
            (29, Gm3ObjectId.ReportDayWeek),
            (30, Gm3ObjectId.ReportDayMonth),
            (31, Gm3ObjectId.ReportDelay),
            (48, Gm3ObjectId.Pin),
            (49, Gm3ObjectId.Apn),
            (51, Gm3ObjectId.SacReference),
            (73, Gm3ObjectId.ImpLF),
            (74, Gm3ObjectId.ImpLF2),
            (78, Gm3ObjectId.ProgramVersion),
            (79, Gm3ObjectId.BootLoaderVersion),
            (118, Gm3ObjectId.BatteryCounter),
        };


        public override int GetTableIndexFor(Gm3ObjectId gmeObjectId)
        {
            int retVal = base.GetTableIndexFor(gmeObjectId);
            if (retVal != -1)
                return retVal;

            return GetTableIndexFor(gmeObjectId, MacR6IoTObjectsIndexTable, "MacR6IoT");
        }

        public override Gm3ObjectId GetObjectIdFor(int indexInTable)
        {
            Gm3ObjectId retVal = base.GetObjectIdFor(indexInTable);
            if (retVal != Gm3ObjectId.Undefined)
                return retVal;

            return GetObjectIdFor(indexInTable, MacR6IoTObjectsIndexTable, "MacR6IoT");
        }

        #endregion Get ObjectsID and Index
    }
}
