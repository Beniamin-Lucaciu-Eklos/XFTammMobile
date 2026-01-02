using SharedDataStore;

namespace SACObjects.Communications.Listeners
{
    //Spostato qui per favorire lo snellimento dela solution del terminale
    public delegate bool UpdateDelegate(IStrategyResult sr, bool firstUpdate, ref SharedDataStore.MeterCommunicationResult executeResult);
}
