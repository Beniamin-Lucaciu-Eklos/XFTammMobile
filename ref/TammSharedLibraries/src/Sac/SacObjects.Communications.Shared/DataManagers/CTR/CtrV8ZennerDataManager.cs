using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SACObjects.Communications.DataManagers
{
    public static class CtrV8ZennerEventDictionaries
    {
        public static readonly ReadOnlyDictionary<byte, string> DictGuasto;

        static CtrV8ZennerEventDictionaries()
        {
            if (DictGuasto == null)
            {
                Dictionary<byte, string> tmp = new Dictionary<byte, string>()
                {
                    [0x93] = "Flusso inverso gas",
                    [0x94] = "Watchdog",
                    [0x95] = "Guasto quarzo"
                };
                DictGuasto = new ReadOnlyDictionary<byte, string>(tmp);
            }
        }
    }

    public class CtrV8ZennerEventManager : CtrV8EventManager
    {
        public override string GetGuasto(byte byCode)
        {
            string result;
            if (CtrV8ZennerEventDictionaries.DictGuasto.TryGetValue(byCode, out result))
                return result;
            return base.GetGuasto(byCode);
        }
    }

    public class CtrV8ZennerDataManager : CtrV8DataManager
    {
        public CtrV8ZennerDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        protected override void CreateEventManager()
        {
            ctrEventManager = new CtrV8ZennerEventManager();
        }

        protected override StatusReason? GetCustomClosureReason(byte valveStatus)
        {
            if (valveStatus == 21)
                return StatusReason.NoMorePrepaidAmount;
            return StatusReason.CustomReason;
        }
    }
}
