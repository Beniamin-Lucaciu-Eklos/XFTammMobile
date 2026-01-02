using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments
{
    /// <summary>
    /// Edit info
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class EditInfoV1
    {
        /// <summary>
        /// Request Id, set by client, returned from server in case of errors occurred during resource management
        /// </summary>
        [TrnMap(MdmProperty.RequestId)]
        public string RequestId { get; set; }

        /// <summary>
        /// Mode (Create, Update, Delete)
        /// </summary>
        [TrnMap(MdmProperty.Mode)]
        public TrnEnum<TrnEditMode> Mode { get; set; }
    }
}
