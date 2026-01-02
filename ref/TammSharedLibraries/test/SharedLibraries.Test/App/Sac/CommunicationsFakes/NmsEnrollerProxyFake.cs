using SACObjects.Communications;
using SharedDataStore;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class NmsEnrollerProxyFake : INmsEnroller
{
    public Concentratore GetGw(string cncid) => null;
}