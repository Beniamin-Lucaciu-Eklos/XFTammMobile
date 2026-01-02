using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4DresserDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspp4DresserDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {

            byte[] VersionArray = (oResult as byte[]).ToArray();
            return Store_VF_asAsciiString(sr, VersionArray, objId);
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn($"ID {sr.IDTLT} - Autoconnect reading not implemented yet!");
            return false;
        }

        // PostProcess

        #endregion

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            base.ProcessDati(sr, Dtm);
            CheckValidMeterInfo(sr.MeterInfo);
        }

        protected override void updateOutputState(bool outputState, IStrategyResult sr)
        {
            //Attenzione: Questa estrazione segue le indicazioni riportate nella versione 11 e 12 del blue book in cui True significa Utenza CONNESSA. 
            //Che nel caso del gas corrisponde a valvola aperta. Per questo chiamo il metodo base che usa la logica del Blue Book 10 (con logica inversa
            //per il gas) passandogli il booleano invertito.
            base.updateOutputState(!outputState, sr);
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.Dresser_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }
       
    }
}