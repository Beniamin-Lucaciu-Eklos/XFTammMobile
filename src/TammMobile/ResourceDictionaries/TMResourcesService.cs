using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace TammMobile.Resources
{
    public class TMResourcesService : TrnResourcesService
    {
        public TMResourcesService()
        {
            AddResourceSet("ClientResources", Client.Resources.ResourceManager);
        }
    }
}