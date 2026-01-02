using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    /// <summary>
    /// Customer
    /// </summary>
    /// <remarks>Input class for Create and Update operations</remarks>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomerExtendedEditV1 : CustomerV1
    {
        public CustomerExtendedEditV1() { }

        public CustomerExtendedEditV1(CustomerV1 customer) : base(customer) { }

        public CustomerExtendedEditV1(CustomerV1 customer, List<AttachmentEditInfoV1> attachments) : base(customer)
        {
            Attachments = attachments;
        }

        [TrnMap(MdmProperty.Attachments)]
        public List<AttachmentEditInfoV1> Attachments { get; set; }
    }
}
