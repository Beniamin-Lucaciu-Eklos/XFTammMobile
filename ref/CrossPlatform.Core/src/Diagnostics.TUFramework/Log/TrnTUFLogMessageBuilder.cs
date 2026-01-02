using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF
{
    [ExcludeFromCodeCoverage]
    public class TrnTUFLogMessageBuilder : TrnLogMessageBuilder
    {
        public TrnTUFLogMessageBuilder(ITrnResourcesService resources)
        {
            Use(resources);
        }
    }
}
