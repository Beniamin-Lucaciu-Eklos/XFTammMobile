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

            dicCTREventList.Add("30", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_30h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("31", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_31h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("32", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_32h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("33", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_33h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("34", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_34h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("35", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_35h, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("36", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_36h, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("37", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_37h, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("38", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_38h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("3A", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_3Ah, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("3B", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_35h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("3C", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_3Ch, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("3D", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_3Dh, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("3E", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_3Eh, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("3F", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_3Fh, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("40", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_40h, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("41", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_41h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("42", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_42h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("43", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_43h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("44", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_44h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("46", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_46h, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("47", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_47h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("48", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_48h, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("49", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_49h, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("4A", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_4Ah, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("4B", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_4Bh, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("4C", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_4Ch, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("4D", new CTRDeviceEventsInfo(CTRUnitsEventCode.EventCode_4Dh, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRFiotecEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_80, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_81, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_82, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_83, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_84, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_86, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("87", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_87, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("88", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_88, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8A", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8A, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("8B", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8B, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8C", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8C, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8D, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8E, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecEventCode_8F, DeviceEventLevel.LEVEL_ERROR));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRV2FiotecEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_80, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_81, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_82, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_83, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_84, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("85", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_85, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_86, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("87", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_87, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("88", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_88, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("89", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_89, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_8D, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_8E, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_8F, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("9A", new CTRDeviceEventsInfo(CTRUnitsEventCode.FiotecV2EventCode_9A, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRTecnosystemEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_80, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8B", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_8B, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_8E, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("8F", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_8F, DeviceEventLevel.LEVEL_ERROR));
            dicCTREventList.Add("90", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_90, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("FD", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_FD, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("FE", new CTRDeviceEventsInfo(CTRUnitsEventCode.TecnosystemEventCode_FE, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }


        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRCplEcorEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_80, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_81, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_82, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_83, DeviceEventLevel.LEVEL_WARNING));
            dicCTREventList.Add("84", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_84, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("85", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_85, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("86", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_86, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8D", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_8D, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("8E", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEcorEventCode_8E, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRCplEgEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("80", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode_80, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("81", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode_81, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("82", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode_82, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("83", new CTRDeviceEventsInfo(CTRUnitsEventCode.CplEgEventCode_83, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }

        public static Dictionary<string, CTRDeviceEventsInfo> GetCTRElgasPicoelcorEventList()
        {
            Dictionary<string, CTRDeviceEventsInfo> dicCTREventList = new Dictionary<string, CTRDeviceEventsInfo>();

            dicCTREventList.Add("FD", new CTRDeviceEventsInfo(CTRUnitsEventCode.ElgasPicoelcorEventCode_FD, DeviceEventLevel.LEVEL_INFO));
            dicCTREventList.Add("FE", new CTRDeviceEventsInfo(CTRUnitsEventCode.ElgasPicoelcorEventCode_FE, DeviceEventLevel.LEVEL_INFO));

            return dicCTREventList;
        }
    }
}
