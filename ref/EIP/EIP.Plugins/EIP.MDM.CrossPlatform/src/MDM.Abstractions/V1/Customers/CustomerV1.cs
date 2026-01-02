using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomerV1 : CustomerMainInfoV1
    {
        public CustomerV1() { }

        public CustomerV1(CustomerMainInfoV1 customerMainInfo) : base(customerMainInfo) { }

        public CustomerV1(CustomerMainInfoV1 customerMainInfo, string businessName, string firstName, string lastName, string taxOrVatCode, MdmCustomerKind customerKind, DateTime? registerDate, string phoneNumer, string email, string note, CompanyMainInfoV1 companyMainInfo) : base(customerMainInfo)
        {
            BusinessName = businessName;
            FirstName = firstName;
            LastName = lastName;
            TaxOrVatCode = taxOrVatCode;
            Kind = customerKind.Wrap();
            RegisterDate = registerDate;
            PhoneNumber = phoneNumer;
            Email = email;
            Note = note;
            Company = companyMainInfo;
        }

        public CustomerV1(CustomerV1 customer)
        {
            Id = customer.Id;
            Description = customer.Description;
            Code = customer.Code;
            BusinessName = customer.BusinessName;
            FirstName = customer.FirstName;
            LastName = customer.LastName;
            TaxOrVatCode = customer.TaxOrVatCode;
            Kind = customer.Kind;
            RegisterDate = customer.RegisterDate;
            PhoneNumber = customer.PhoneNumber;
            Email = customer.Email;
            Note = customer.Note;
            Company = customer.Company;
        }

        /// <summary>
        /// Business Name
        /// </summary>
        [TrnMap(MdmProperty.BusinessName)]
        public string BusinessName { get; set; }

        /// <summary>
        /// First Name 
        /// </summary>
        [TrnMap(MdmProperty.FirstName)]
        public string FirstName { get; set; }

        /// <summary>
        /// Last Name
        /// </summary>
        [TrnMap(MdmProperty.LastName)]
        public string LastName { get; set; }

        /// <summary>
        /// VAT code or tax code
        /// </summary>
        [TrnMap(MdmProperty.TaxOrVatCode)]
        public string TaxOrVatCode { get; set; }

        /// <summary>
        /// Kind of final customer
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmCustomerKind> Kind { get; set; }

        //rif: "Web api rev42" of 27/02/2019 11:48
        //"Parlando con Eugenio è stato concordato (Per la Cina) di escludere l’indirizzo dal cliente finale."
        //[TrnMap(MdmProperty.Address)]
        //public string Address { get; set; }

        /// <summary>
        /// Register date
        /// </summary>
        [TrnMap(MdmProperty.RegisterDate)]
        public DateTime? RegisterDate { get; set; }

        /// <summary>
        /// Main phone number
        /// </summary>
        [TrnMap(MdmProperty.PhoneNumber)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        [TrnMap(MdmProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        /// Notes
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        /// <summary>
        /// Company to which the PdM of Customer is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Kind), Kind?.Value)
                .AddIf(() => nameof(FirstName), FirstName, () => BusinessName)
                .AddIf(() => nameof(LastName), LastName, () => BusinessName);
        }
    }
}
