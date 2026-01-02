using SharedDataStore;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered INmsEnrollerProxy
    public interface INmsEnroller
    {
        Concentratore GetGw(string cncid);
    }
}