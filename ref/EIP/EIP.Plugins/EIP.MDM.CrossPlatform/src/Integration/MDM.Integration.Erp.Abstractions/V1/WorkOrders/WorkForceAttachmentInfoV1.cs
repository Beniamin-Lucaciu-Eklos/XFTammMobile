using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkForceAttachmentInfoV1
    {
        public string Id { get; set; }

        public string FileName { get; set; }

        public string Folder { get; set; }

        public MdmFileCategory? Category { get; set; }
    }
}
