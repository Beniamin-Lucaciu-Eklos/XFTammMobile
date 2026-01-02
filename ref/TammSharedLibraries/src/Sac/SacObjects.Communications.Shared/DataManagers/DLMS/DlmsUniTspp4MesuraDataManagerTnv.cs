using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4MesuraDataManagerTnv : DlmsUniTsPxxDataManagerTnv  // Clyde CS
    {
        public DlmsUniTspp4MesuraDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {

        }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        #endregion Estrazioni ------------------------------------------------------------------------
    }
}
