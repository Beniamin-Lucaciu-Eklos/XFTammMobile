using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.Tamm.SharedLibraries.Test.Resources;

namespace Terranova.Tamm.SharedLibraries.Test;

public class TslResourcesServiceFake : TrnResourcesService
{
    public TslResourcesServiceFake()
    {
        AddResourceSet("ResourceForTests", ResourceForTests.ResourceManager);
    }
}