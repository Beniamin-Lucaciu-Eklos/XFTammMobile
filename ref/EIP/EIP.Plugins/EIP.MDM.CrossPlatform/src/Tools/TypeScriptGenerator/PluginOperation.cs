using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TypeScriptGenerator
{
    public class PluginOperation
    {
        public TrnDtoMarkerTarget PluginName { get; set; }

        public string ExternalName { get; set; }

        public List<TrnDtoMarkerTarget> Dependencies { get; set; }


    }
}
