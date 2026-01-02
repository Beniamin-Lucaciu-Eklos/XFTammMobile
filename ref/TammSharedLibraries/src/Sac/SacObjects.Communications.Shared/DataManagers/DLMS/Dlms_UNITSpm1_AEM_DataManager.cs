using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpm1_AEM_DataManager : Dlms_UNITSpm1_DataManager
    {
        public Dlms_UNITSpm1_AEM_DataManager(TimeSpan OFG, TimeZoneHelper.Zone Zona)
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
            LoggerManager.Debug("ID {0} - Support battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryModem);
            return true;
        }

        //protected override double? LoadBatteryResidualValue(XmlNode res, string txt, string id)
        //{
        //    double? result = base.LoadBatteryResidualValue(res, txt, id);
        //    if (result.HasValue && txt == "Battery 1")
        //    {
        //        // Nel caso AEM, per la batteria del modem, viene riportato il tempo di lavoro effettivo della batteria.
        //        // Per uniformare il comportamento con gli altri costruttori trasformiamo le ore residue effettive in ore residue stimate.
        //        // Siccome AEM dichiara una durata effettiva di 9 ore che dovrebbero coprire 4 anni
        //        // 4year / 9hour -> (4*365+1)*24 / 9 -> 35064 / 9 -> 3896 numero puro
        //        result = result.Value * 3896; //il risultato rimane in ore
        //        LoggerManager.Debug("ID {0} - Corrected {1} estimated residual time: {2} hours", id, txt, result);
        //    }
        //    return result;
        //}

        #endregion
    }
}