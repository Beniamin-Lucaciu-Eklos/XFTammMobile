using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Tests.SampleData.Resources;

namespace Terranova.CrossPlatform.Core.Tests;

public class ResourcesServiceStub : TrnResourcesService
{
    public ResourcesServiceStub()
    {
        AddResourceSet("SampleResource1", SampleResource1.ResourceManager);
        AddResourceSet("SampleResource2", SampleResource2.ResourceManager);
    }
}