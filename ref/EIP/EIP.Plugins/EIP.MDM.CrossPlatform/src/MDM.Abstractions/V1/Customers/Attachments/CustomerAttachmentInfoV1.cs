using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomerAttachmentInfoV1 : AttachmentInfoV1
    {
        [TrnMap(MdmProperty.Customer)]
        public CustomerMainInfoV1 Customer { get; set; }

        public static CustomerAttachmentInfoV1 Create(AttachmentInfoV1 attachmentInfo, CustomerMainInfoV1 customer)
        {
            return new CustomerAttachmentInfoV1()
            {
                Id = attachmentInfo.Id,
                UserId = attachmentInfo.UserId,
                Description = attachmentInfo.Description,
                File = attachmentInfo.File.IfNotNull(file => new TrnWebApiFileInfo()
                {
                    Name = file.Name,
                    Kind = file.Kind
                }),
                Note = attachmentInfo.Note,
                UploadTimestamp = attachmentInfo.UploadTimestamp,
                Customer = customer
            };
        }
    }
}
