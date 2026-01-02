using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUnits12DataManager : Dlms_UNITSpxx_DataManager // Clyde CS
    {

        public DlmsUnits12DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {

        }

        #region Estrazioni ------------------------------------------------------------------------
        //Attenzione: la norma prevede una OCTET-STRING non una VISIBLE-STRING: perchè usiamo AsciiString come default?
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        #endregion


    }
}
