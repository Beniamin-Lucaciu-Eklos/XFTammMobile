using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Tests.SampleData.Resources;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Resources
{
    public class ResourcesTester : Tester
    {
        [Fact]
        public void TestGetResourceSet()
        {
            CultureInfo ciItalian = CultureInfo.CreateSpecificCulture("it-IT");

            var manager = Application.Services.GetRequiredService<ITrnResourcesService>();

            var resourceSet = manager.GetResourceSet("SampleResource1", ciItalian);

            Assert.Equal(resourceSet.First().Value, SampleResource1.ResourceManager.GetString(resourceSet.First().Key, ciItalian));
        }
    }
}