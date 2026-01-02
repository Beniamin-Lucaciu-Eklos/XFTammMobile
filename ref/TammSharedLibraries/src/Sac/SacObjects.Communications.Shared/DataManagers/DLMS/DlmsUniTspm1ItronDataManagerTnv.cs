using System;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1ItronDataManagerTnv : DlmsUniTspm1DataManagerTnv
    {
        public DlmsUniTspm1ItronDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        #region Estrazioni ------------------------------------------------------------------------


        // Per memorizzarlo come viene visualizzato sul tool di Itron (dal display la versione firmware riporta [Unknown])
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asDecimal(sr, oResult as byte[], objId);
        }


        #endregion
    }
}
