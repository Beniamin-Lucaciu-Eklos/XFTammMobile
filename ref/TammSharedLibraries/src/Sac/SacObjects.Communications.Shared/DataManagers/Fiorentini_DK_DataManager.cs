using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    class Fiorentini_DK_DataManager : BaseDataManager //O meglio MeasureStorageDataManager
    {
        EnigmaDataManager dkDataManager;

        public Fiorentini_DK_DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode)
        {
            dkDataManager = new EnigmaDataManager(ofgc /*TimeZoneHelper.OFG_STANDARD_ELE*/, remoteZoneCode, remoteZoneCode);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            throw new NotImplementedException();
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            throw new NotImplementedException();
        }
    }
}
