using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments
{
    [DataContract]
    public class AttachmentV1 : AttachmentInfoV1
    {
        public Stream ContentStream { get; set; }

        [DataMember]
        public IEnumerable<byte> Content { get { return ContentStream.ToArray(); } }

        public static implicit operator UserFileV1(AttachmentV1 attachment)
        {
            return new UserFileV1()
            {
                Id = attachment.Id,
                UserId = attachment.UserId,
                Name = attachment.File?.Name,
                Kind = attachment.File?.Kind,
                ContentStream = attachment.ContentStream
            };
        }
    }
}