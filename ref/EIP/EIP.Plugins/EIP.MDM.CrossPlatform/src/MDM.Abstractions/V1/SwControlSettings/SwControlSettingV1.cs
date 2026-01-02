using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwControlSettingV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.ControlId)]
        public string ControlId { get; set; }

        [TrnMap(MdmProperty.ElementId)]
        public string ElementId { get; set; }

        [TrnMap(MdmProperty.Key)]
        public string Key { get; set; }

        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(ControlId), ControlId)
                .Add(nameof(ElementId), ElementId)
                .Add(nameof(Key), Key)
                .Add(nameof(Value), Value);
        }
    }
}