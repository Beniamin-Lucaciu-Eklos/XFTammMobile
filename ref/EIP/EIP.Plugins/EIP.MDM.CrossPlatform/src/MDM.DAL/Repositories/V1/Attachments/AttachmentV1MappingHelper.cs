using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.ORM.DOC;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments
{
    public static class AttachmentV1MappingHelper
    {
        public static AttachmentInfoV1 MapAttachmentInfoV1(DOC doc, ITrnContext context)
        {
            return MapAttachmentV1(doc, context);
        }

        public static AttachmentV1 MapAttachmentV1(DOC doc, ITrnContext context)
        {
            return new AttachmentV1()
            {
                Id = doc.GetId(context.Encryptor),
                UserId = context.User.Id,
                UploadTimestamp = doc.PUB,
                File = new TrnWebApiFileInfo()
                {
                    Name = doc.FIL,
                    Kind = doc.TYP
                },
                Description = doc.FIL,
                Note = doc.TIT,
                ContentStream = new MemoryStream(doc.DAT)
            };
        }

        public static DOC MapAttachmentInfoV1(AttachmentInfoV1 attachmentInfo, ITrnContext context)
        {
            DOCKEY keyDoc = TrnModelKey.FromId<DOCKEY>(attachmentInfo.Id, context.Encryptor);

            return new DOC()
            {
                IDN = keyDoc.IDN,
                KDO = keyDoc.KDO,
                PUB = attachmentInfo.UploadTimestamp,
                TYP = attachmentInfo.File.Kind,
                FIL = attachmentInfo.File.Name,
                TIT = attachmentInfo.Note,
            };
        }
    }
}