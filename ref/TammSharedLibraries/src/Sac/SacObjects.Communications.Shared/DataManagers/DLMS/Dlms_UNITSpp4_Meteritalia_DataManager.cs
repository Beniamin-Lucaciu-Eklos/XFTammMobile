using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Text;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_Meteritalia_DataManager : Dlms_UNITSpxx_DataManager
    {

        public Dlms_UNITSpp4_Meteritalia_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
        : base(OFG, RemoteZone) { }

        #region [Store_] Memorizzazione su StrategyResult

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            string sVF = Build_Custom_Firmware_Version(oResult as byte[]);
            return Store_VF(sr, sVF, objId);
        }
        public static string Build_Custom_Firmware_Version(byte[] bVersion)
        {
            string sVersion = Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(bVersion));
            if (sVersion.Length == 6)
                sVersion = $"{sVersion.Substring(0, 1)}.{sVersion.Substring(1, 1)}.{sVersion.Substring(2, 2)}.{sVersion.Substring(4, 2)}";
            return sVersion;
        }
        #endregion
    }
}
