using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUnitsPP4MesuraDataManager : Dlms_UNITSpxx_DataManager  // Clyde CS
    {      
        public DlmsUnitsPP4MesuraDataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {

        }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        #endregion

        #region Eventi ----------------------------------------------------------------------------

        #endregion
    }
}
