using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TypeScriptGenerator
{
    public class DtoContractObject
    {
        public TrnDtoMarkerKind Type { get; set; }
        public string ClassName { get; set; }
        public string ClassContract { get; set; }
        public Type TypeInstance { get; set; }
    }
}
