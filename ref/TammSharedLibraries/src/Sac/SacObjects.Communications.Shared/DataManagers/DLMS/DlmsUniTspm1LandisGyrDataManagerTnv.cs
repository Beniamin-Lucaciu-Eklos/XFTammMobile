using System;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1LandisGyrDataManagerTnv : DlmsUniTspm1DataManagerTnv
    {
        public DlmsUniTspm1LandisGyrDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        #endregion
    }
}