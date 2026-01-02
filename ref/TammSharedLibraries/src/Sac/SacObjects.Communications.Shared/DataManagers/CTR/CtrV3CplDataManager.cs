using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV3CplEventDictionaries
    {
        public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrCplCustomEventCodes;

        static CtrV3CplEventDictionaries()
        {
            if (CtrCplCustomEventCodes == null)
            {
                Dictionary<int, EgId.EInfoBase> tmpCtrCplCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                {
                    [0x80] = new EgId.EInfoBase("(UNI) Programmazione fallita o mancata chiusura della stessa", EventStartEnd.NonDefinito),
                    [0x81] = new EgId.EInfoBase("(UNI) Guasto apparato", EventStartEnd.NonDefinito),
                    [0x82] = new EgId.EInfoBase("(UNI) Guasto", EventStartEnd.NonDefinito),
                    [0x83] = new EgId.EInfoBase("(UNI) Guasto T", EventStartEnd.NonDefinito),
                    [0x84] = new EgId.EInfoBase("(UNI) Apparato da configurare", EventStartEnd.NonDefinito),
                    [0x85] = new EgId.EInfoBase("(UNI) Apparato funzionante: stato Normale", EventStartEnd.NonDefinito),
                    [0x86] = new EgId.EInfoBase("(UNI) Apparato in configurazione", EventStartEnd.NonDefinito),
                    [0x8D] = new EgId.EInfoBase("CPL evento 8D", EventStartEnd.NonDefinito),
                    [0x8E] = new EgId.EInfoBase("CPL evento 8E", EventStartEnd.NonDefinito)
                };

                CtrCplCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrCplCustomEventCodes);
            }
        }   
    }

    public class CtrV3CplEventManager : CtrEventManager
    {
        protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
        {
            EgId.EInfoBase result;
            if (CtrV3CplEventDictionaries.CtrCplCustomEventCodes.TryGetValue(byCode, out result))
                return result;
            return base.GetCustomEventByCode(byCode);
        }
    }

    public class CtrV3CplDataManager : CtrV3DataManager
    {
        public CtrV3CplDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV3CplEventManager();
        }
    }
}
