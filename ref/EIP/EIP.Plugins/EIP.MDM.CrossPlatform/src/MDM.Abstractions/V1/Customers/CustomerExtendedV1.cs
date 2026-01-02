using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    /// <summary>
    /// Customer
    /// </summary>
    /// <remarks>Output class for Search, Create and Update on Customer</remarks>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomerExtendedV1 : CustomerV1
    {
        public CustomerExtendedV1() { }

        public CustomerExtendedV1(CustomerV1 customerV1)
        {
            Id = customerV1.Id;
            Code = customerV1.Code;
            Description = customerV1.Description;
            BusinessName = customerV1.BusinessName;
            FirstName = customerV1.FirstName;
            LastName = customerV1.LastName;
            TaxOrVatCode = customerV1.TaxOrVatCode;
            MdmCustomerKind? Kind = customerV1.Kind;
            //Address = customerV1.Address;
            RegisterDate = customerV1.RegisterDate;
            PhoneNumber = customerV1.PhoneNumber;
            Email = customerV1.Email;
            Note = customerV1.Note;
        }

        [TrnMap(MdmProperty.Attachments)]
        public List<AttachmentInfoV1> Attachments { get; set; }
    }
}
