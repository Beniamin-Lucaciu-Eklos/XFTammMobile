using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV8EgiconDataManager : CtrV8DataManager
    {
        public static class CtrV8EgiconEventDictionaries
        {
            public static ReadOnlyDictionary<int, EgId.EInfoBase> CtrEgiconCustomEventCodes;

            static CtrV8EgiconEventDictionaries()
            {
                if (CtrEgiconCustomEventCodes == null)
                {
                    Dictionary<int, EgId.EInfoBase> tmpCtrEgiconCustomEventCodes = new Dictionary<int, EgId.EInfoBase>()
                    {
                        [0x80] = new EgId.EInfoBase("(UNI) Programmazione fallita o mancata chiusura della stessa", EventStartEnd.NonDefinito),
                        [0x81] = new EgId.EInfoBase("(UNI) Guasto apparato", EventStartEnd.NonDefinito),
                        [0x82] = new EgId.EInfoBase("(UNI) Guasto", EventStartEnd.NonDefinito),
                        [0x83] = new EgId.EInfoBase("(UNI) Guasto T", EventStartEnd.NonDefinito),
                        [0x84] = new EgId.EInfoBase("(UNI) Apparato da configurare", EventStartEnd.NonDefinito),
                        [0x85] = new EgId.EInfoBase("(UNI) Apparato funzionante: stato Normale", EventStartEnd.NonDefinito),
                        [0x86] = new EgId.EInfoBase("(UNI) Apparato in configurazione", EventStartEnd.NonDefinito),
                        [0x8D] = new EgId.EInfoBase("EGICON evento 8D", EventStartEnd.NonDefinito),
                        [0x8E] = new EgId.EInfoBase("EGICON evento 8E", EventStartEnd.NonDefinito)
                    };

                    CtrEgiconCustomEventCodes = new ReadOnlyDictionary<int, EgId.EInfoBase>(tmpCtrEgiconCustomEventCodes);
                }
            }
        }

        public class CtrV8EgiconEventManager : CtrV8EventManager
        {
            protected override EgId.EInfoBase GetCustomEventByCode(byte byCode)
            {
                EgId.EInfoBase result;
                if (CtrV8EgiconEventDictionaries.CtrEgiconCustomEventCodes.TryGetValue(byCode, out result))
                    return result;
                return base.GetCustomEventByCode(byCode);
            }
        }

        public CtrV8EgiconDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8EgiconEventManager();
        }

     }
}
