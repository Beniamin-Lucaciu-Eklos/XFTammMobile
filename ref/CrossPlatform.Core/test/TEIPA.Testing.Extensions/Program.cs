using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests;

public class Program
{
    public static async Task Main(string[] args)
    {
        //var keyedDescriptorForExisting = new ServiceDescriptor(typeof(Program), "OriginalKey", (sp, sk) =>
        //existingDescriptor.ImplementationFactory(sp),  ServiceLifetime.Transient);

        new Fakes.FakesFactoryTester(new TrnFixture<TestApp>(), null).FakeEnableDisableSpecificFake();

        await Task.Delay(0);
    }
}
