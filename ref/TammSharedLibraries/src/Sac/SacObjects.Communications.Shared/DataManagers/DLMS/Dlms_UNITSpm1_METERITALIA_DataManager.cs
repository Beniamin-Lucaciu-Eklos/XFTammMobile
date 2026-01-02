using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpm1_METERITALIA_DataManager : Dlms_UNITSpm1_DataManager
    {
        public Dlms_UNITSpm1_METERITALIA_DataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        #region [Store_] Memorizzazione su StrategyResult

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            string sVF = Dlms_UNITSpp4_Meteritalia_DataManager.Build_Custom_Firmware_Version(oResult as byte[]);
            return Store_VF(sr, sVF, objId);
        }

        #endregion
    }
}
