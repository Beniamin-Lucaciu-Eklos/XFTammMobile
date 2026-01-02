using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AttachmentEditInfoV1
    {
        /// <summary>
        /// Source == "UFI" or "MSE" -> DOC.IDN+DOC.KDO
        /// Source == "Upload" -> val1,val2,val3|code (encrypted), where:
        /// * val1 = new filename (evaluated at request time, must be unique)
        /// * val2 = original filename
        /// * val3 = current UserId (from Context)
        /// * code = "TEMPUSERFILEKEY"
        /// To save attachments, for each attachment need to insert as Id:
        /// * New file -> returned from server while uploading file
        /// * Existing file -> Id of existing resource
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// File description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// File notes
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        /// <summary>
        /// Edit information on current item
        /// </summary>
        [TrnMap(MdmProperty.EditInfo)]
        public EditInfoV1 EditInfo { get; set; }
    }
}
