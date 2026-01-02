using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class CTRDeviceEventsInfo
    {
        public CTRUnitsEventCode CTRUnitsEventCode { get; protected set; }
        public DeviceEventLevel EventLevel { get; protected set; }

        public CTRDeviceEventsInfo(CTRUnitsEventCode ctrUnitsEventCode, DeviceEventLevel eventLevel)
        {
            CTRUnitsEventCode = ctrUnitsEventCode;
            EventLevel = eventLevel;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTREventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("30", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode30h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("31", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode31h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("32", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode32h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("33", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode33h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("34", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode34h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("35", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode35h, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("36", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode36h, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("37", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode37h, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("38", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode38h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("3A", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode3Ah, DeviceEventLevel.LevelError));
            dicCTREventList.Add("3B", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode35h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("3C", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode3Ch, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("3D", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode3Dh, DeviceEventLevel.LevelError));
            dicCTREventList.Add("3E", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode3Eh, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("3F", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode3Fh, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("40", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode40h, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("41", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode41h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("42", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode42h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("43", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode43h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("44", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode44h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("46", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode46h, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("47", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode47h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("48", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode48h, DeviceEventLevel.LevelError));
            dicCTREventList.Add("49", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode49h, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("4A", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode4Ah, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("4B", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode4Bh, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("4C", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode4Ch, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("4D", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode4Dh, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRFiotecEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode80, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode81, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode82, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode83, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode84, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode86, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("87", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode87, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("88", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode88, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8A", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8A, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("8B", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8B, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8C", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8C, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8D, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8E, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode8F, DeviceEventLevel.LevelError));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRV2FiotecEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode80, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode81, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode82, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode83, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode84, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("85", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode85, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode86, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("87", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode87, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("88", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode88, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("89", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode89, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode8D, DeviceEventLevel.LevelError));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode8E, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode8F, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("9A", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode9A, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRTecnosystemEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode80, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8B", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode8B, DeviceEventLevel.LevelError));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode8E, DeviceEventLevel.LevelError));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode8F, DeviceEventLevel.LevelError));
            dicCTREventList.Add("90", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode90, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("FD", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCodeFD, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("FE", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCodeFE, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }


        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRCplEcorEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode80, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode81, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode82, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode83, DeviceEventLevel.LevelWarning));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode84, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("85", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode85, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode86, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode8D, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode8E, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRCplEgEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode80, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode81, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode82, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode83, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRElgasPicoelcorEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("FD", new CTRDeviceEventsInfo(CTRUnitsEventCode.ElgasPicoelcorEventCodeFD, DeviceEventLevel.LevelInfo));
            dicCTREventList.Add("FE", new CTRDeviceEventsInfo(CTRUnitsEventCode.ElgasPicoelcorEventCodeFE, DeviceEventLevel.LevelInfo));

            return dicCTREventList;
        }
    }
}
