using System;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Resources
{
    public class TMResourceService : TrnResourcesService
    {
        private TMResourceService()
        {
            Use(() => new TrnLogMessageBuilder());
            AddResourceSet("ClientResources", Client.Resources.ResourceManager);
        }
    }
}
