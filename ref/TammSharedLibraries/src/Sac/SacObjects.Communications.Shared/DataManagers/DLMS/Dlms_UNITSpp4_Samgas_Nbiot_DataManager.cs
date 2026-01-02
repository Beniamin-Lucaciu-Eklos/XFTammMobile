using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManager
{
    public class Dlms_UNITSpp4_Samgas_Nbiot_DataManager : Dlms_UNITSpp4_Samgas_DataManager
    {

        public Dlms_UNITSpp4_Samgas_Nbiot_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version)
            : base(OFG, RemoteZone, Version)
        {

        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            // Gli unici Fiorentini NBIOT che usano questo override sono il FIORENTINI_RSE_NBOT e il FIORENTINI_SSM_ICON_NBIOT
            //Gli altri (FIORENTINI_RSV_NBIOT, FIORENTINI_SSM_NTC_NBIOT, FIORENTINI_SSM_ICON250_LTE, FIORENTINI_AQUO_NBIOT) hanno
            //il proprio Datamanager con il proprio override (FIORENTINI_AQUO_NBIOT non ha eventi)

            if (CurrentVersion.IsAtLeast(10, 4))
                return GetEventDescription_12(id, logSrc);

            return base.GetEventDescription(id, logSrc);
        }
    }
}