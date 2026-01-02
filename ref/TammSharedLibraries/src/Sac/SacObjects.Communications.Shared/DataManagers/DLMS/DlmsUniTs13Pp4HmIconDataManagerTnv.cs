using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv.CompactFrames;

namespace SACObjects.Communications.DataManagers
{
    /// <summary>
    /// Datamanager specifico per FIORENTINI_HM_ICON, sia NBIOT che GPRS
    /// </summary>
    public class DlmsUniTs13Pp4HmIconDataManagerTnv : DlmsUniTs13Pp4DataManagerTnv
    {
        public DlmsUniTs13Pp4HmIconDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            //Nothing custom for now
        }


        #region Store Objects FIORENTINI_HM_ICON====================================================================================

        protected override bool StoreCF65(IStrategyResult sr, DataPush compactFrame)
        {
            if (compactFrame is DataPushCF65 CF65)
            {
                //[Lorenzo]: questo vale per il FIORENTINI_HM_ICON_NBIOT e per FIORENTINI_HM_ICON_GPRS: il valore dello SnapshotCounter è zero-based.
                //Se ci notifica che sono disponibili 3 snapshot, la più recente, arriverà con snapcounter = 2.
                //Per questo qui si incrementa, prima di farne lo store.
                CF65.SnapshotCounter++;
                CF65.PfSnapshotCounter++;
                return base.StoreCF65(sr, CF65);
            }
            return false;
        }


        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] versione = oResult as byte[];

            try
            {
                if (objId == FirmwareCategory.metrological)
                    versione = versione.Take(2).ToArray();
                if (objId == FirmwareCategory.non_metrological)
                    versione = versione.Take(2).ToArray();
            }
            catch (Exception e)
            {
                LoggerManager.Error($"ID {sr.IDTLT} Error in extracting firmware version", e);
                return false;
            }
            return StoreVFAsTwoDottedNumbers(sr, versione, objId);
        }

        #endregion Store Objects FIORENTINI_HM_ICON====================================================================================
    }
}
