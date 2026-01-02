using System;

namespace SharedDataStore
{
    //TODO [SAC_SHARED] to be registered
    public interface ICTVTMFlat
    {
        DateTime DTV { get; set; }
        string KPDR { get; set; }
        OutType? TYPV { get; set; }
    }
}