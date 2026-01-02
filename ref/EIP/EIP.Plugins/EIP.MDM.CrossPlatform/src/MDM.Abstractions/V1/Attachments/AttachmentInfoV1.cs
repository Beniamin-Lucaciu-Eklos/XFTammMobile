using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    [DataContract]
    public class AttachmentInfoV1 : UploadedUserFileInfoV1
    {
        [DataMember]
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        [DataMember]
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(Description), Description).Add(nameof(Note), Note);
        }
    }
}