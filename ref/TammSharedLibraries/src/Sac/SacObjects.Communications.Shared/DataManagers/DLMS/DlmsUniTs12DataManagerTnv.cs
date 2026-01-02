using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTs12DataManagerTnv : DlmsUniTsPxxDataManagerTnv // Clyde CS
    {

        public DlmsUniTs12DataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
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

        #region Eventi ----------------------------------------------------------------------------

        public readonly static ReadOnlyDictionary<int, EgId.EInfoBase> EventDescription_12 = new ReadOnlyDictionary<int, EgId.EInfoBase>(
            new Dictionary<int, EgId.EInfoBase>()
            {
                [30] = new EgId.EInfo("Valvola chiusa per comando remoto/locale", EventStartEnd.NonDefinito, EgId.ValveChiusaComando),
                [31] = new EgId.EInfo("Valvola portata allo stato aperto", EventStartEnd.NonDefinito, EgId.ValveApertura)
            });

        #endregion
    }
}
