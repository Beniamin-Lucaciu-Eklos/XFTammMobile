using System;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1MeteritaliaDataManagerTnv : DlmsUniTspm1DataManagerTnv
    {
        public DlmsUniTspm1MeteritaliaDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        #region [Store_] Memorizzazione su StrategyResult

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            string sVF = DlmsUniTspp4MeteritaliaDataManagerTnv.Build_Custom_Firmware_Version(oResult as byte[]);
            return Store_VF(sr, sVF, objId);
        }

        #endregion
    }
}
