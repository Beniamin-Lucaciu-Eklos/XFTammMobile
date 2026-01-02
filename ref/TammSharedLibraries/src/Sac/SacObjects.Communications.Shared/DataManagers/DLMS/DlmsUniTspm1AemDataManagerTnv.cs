using System;
using System.Linq;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspm1AemDataManagerTnv : DlmsUniTspm1DataManagerTnv
    {
        public DlmsUniTspm1AemDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] VersionArray = (oResult as byte[]).ToArray();
            return Store_VF_asAsciiString(sr, VersionArray, objId);
        }

        protected override bool Store_CCbatteryremain(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            UInt32 EffectiveResidualInSeconds = (UInt32)oResult;
            UInt32 EffectiveResidualInHours = EffectiveResidualInSeconds / 3600;
            // Nel caso AEM, per la batteria del modem, viene riportato il tempo di lavoro effettivo della batteria.
            // Per uniformare il comportamento con gli altri costruttori trasformiamo le ore residue effettive in ore residue stimate.
            // Siccome AEM dichiara una durata effettiva di 9 ore che dovrebbero coprire 4 anni
            // 4year / 9hour -> (4*365+1)*24 / 9 -> 35064 / 9 -> 3896 numero puro
            UInt32 EstimatedResidualInHours = EffectiveResidualInHours * 3896;
            sr.MeterInfo.BatteryModem = EstimatedResidualInHours; //Tempo residuo in ore
            LoggerManager.Debug($"ID {sr.IDTLT} - Support battery estimated residual time: {sr.MeterInfo.BatteryModem} hours");
            return true;
        }

        #endregion
    }
}