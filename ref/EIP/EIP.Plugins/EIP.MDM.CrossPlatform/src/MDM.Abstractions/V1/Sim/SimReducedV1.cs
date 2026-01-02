using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Sim
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SimReducedV1 : SimMainInfoV1
    {
        [TrnMap(MdmProperty.VoiceNumber)]
        public string VoiceNumber { get; set; }

        [TrnMap(MdmProperty.DataNumber)]
        public string DataNumber { get; set; }

        [TrnMap(MdmProperty.Brand)]
        public string Brand { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(VoiceNumber), VoiceNumber)
                .Add(nameof(DataNumber), DataNumber)
                .Add(nameof(Brand), Brand);
        }
    }
}