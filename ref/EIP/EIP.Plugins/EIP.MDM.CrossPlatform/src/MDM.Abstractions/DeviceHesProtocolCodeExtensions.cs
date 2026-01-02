using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class DeviceHesProtocolCodeExtensions
    {
        private static readonly Dictionary<string, string> HesProtocolCodeMap = new Dictionary<string, string>()
        {
            { DeviceHesProtocolCode.ACTARIS , "ACTARIS" },
            { DeviceHesProtocolCode.CEWE , "CEWE" },
            { DeviceHesProtocolCode.DPEE , "DPEE IEC62056" },
            { DeviceHesProtocolCode.ELSTER_A1700 , "ELSTER A1700" },
            { DeviceHesProtocolCode.EMH , "EMH" },
            { DeviceHesProtocolCode.EMH_DLMS , "EMH DLMS" },
            { DeviceHesProtocolCode.EMH_MODE_E_DLMS , "EMH Mode E DLMS" },
            { DeviceHesProtocolCode.ISKRA_DLMS , "ISKRA DLMS" },
            { DeviceHesProtocolCode.ISKRA_IEC62056 , "ISKRA IEC62056" },
            { DeviceHesProtocolCode.LANDISGYR , "LANDISGYR DLMS" },
            { DeviceHesProtocolCode.PAFAL , "PAFAL IEC62056" },
            { DeviceHesProtocolCode.SIEMENS , "SIEMENS IEC62056" },
            { DeviceHesProtocolCode.LANDISGYR_IEC62056 , "LANDISGYR IEC62056" },
            { DeviceHesProtocolCode.CHINT , "CHINT" },
            { DeviceHesProtocolCode.LEVERTECH , "LEVERTECH" },
            { DeviceHesProtocolCode.ISKRA_DLMS_HDLC , "ISKRA_DLMS_HDLC" },
        };

        public static string MapCodeToDescription(this string code)
        {
            if (code.IsNullOrEmpty())
                return null;

            var description = HesProtocolCodeMap.ContainsKey(code) ? HesProtocolCodeMap[code] : code;
            return description;
        }

        public static DeviceHesProtocolV1 ToDeviceHesProtocolV1(this string hesProtocolCode)
        {
            var hesProtocol = new DeviceHesProtocolV1()
            {
                Code = hesProtocolCode,
                Description = MapCodeToDescription(hesProtocolCode)
            };

            return hesProtocol;
        }
    }
}
