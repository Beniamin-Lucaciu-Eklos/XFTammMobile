using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources
{
    /// <summary>
    /// A Tamm resource
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammResourceV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Key)]
        public string Key { get; set; }

        [TrnMap(MdmProperty.Kind)]
        public TammResourceSetKind Kind { get; set; }

        [TrnMap(MdmProperty.Services)]
        public List<MdmServiceKind> Services { get; set; }

        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        [TrnMap(MdmProperty.ParentKey)]
        public string ParentKey { get; set; }

        [TrnMap(MdmProperty.ParentKind)]
        public string ParentKind { get; set; }
        
        [TrnMap(MdmProperty.Categories)]
        public List<string> Categories { get; set; }
        
        [TrnMap(MdmProperty.AdditionalInfo)]
        public Dictionary<string, string> AdditionalInfo { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Key), Key)
                .Add(nameof(Kind), Kind)
                .Add(nameof(Value), Value);
        }
    }
}