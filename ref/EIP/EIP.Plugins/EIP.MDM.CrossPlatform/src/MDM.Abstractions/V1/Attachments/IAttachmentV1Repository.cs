using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments
{
    public interface IAttachmentV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        AttachmentInfoV1 Load(string id);
        AttachmentV1 LoadForAttachment(string id);

        List<AttachmentInfoV1> Search(DocReferenceKind? referenceKind, string referenceId);

        AttachmentInfoV1 Create(string referenceId, DocReferenceKind referenceKind, UserFileV1 file, string description, string note);

        AttachmentInfoV1 Update(AttachmentInfoV1 attachmentInfo);

        int Delete(string id);

        bool IsCodeSupported(string code);
        string ExtractReferenceId(string id);
    }
}