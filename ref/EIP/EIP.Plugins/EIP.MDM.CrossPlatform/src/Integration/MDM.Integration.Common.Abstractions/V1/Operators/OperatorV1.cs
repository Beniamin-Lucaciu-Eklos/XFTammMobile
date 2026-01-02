using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators
{
    /// <summary>
    /// Operator
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class OperatorV1 : OperatorMainInfoV1
    {
        /// <summary>
        /// Phone Number
        /// </summary>
        [TrnMap(MdmProperty.PhoneNumber)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Fax
        /// </summary>
        [TrnMap(MdmProperty.Fax)]
        public string Fax { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        [TrnMap(MdmProperty.Address)]
        public string Address { get; set; }

        /// <summary>
        /// Zip Code
        /// </summary>
        [TrnMap(MdmProperty.ZipCode)]
        public string ZipCode { get; set; }

        /// <summary>
        /// City
        /// </summary>
        [TrnMap(MdmProperty.City)]
        public string City { get; set; }

        /// <summary>
        /// Province
        /// </summary>
        [TrnMap(MdmProperty.Province)]
        public string Province { get; set; }

        /// <summary>
        /// Nationality
        /// </summary>
        [TrnMap(MdmProperty.Nationality)]
        public string Nationality { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        [TrnMap(MdmProperty.Email)]
        public string Email { get; set; }

        /// <summary>
        /// Company (TODO RIVEDERE)
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Sw Profile (TODO RIVEDERE)
        /// </summary>
        [TrnMap(MdmProperty.SwProfile)]
        public SwProfileReducedV1 SwProfile { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartMetering environment
        /// </summary>
        [TrnMap(MdmProperty.SmartMeteringEnabledServices)]
        public TrnEnumCollection<MdmServiceKind> SmartMeteringEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartGrid environment 
        /// </summary>
        [TrnMap(MdmProperty.SmartGridEnabledServices)]
        public TrnEnumCollection<MdmServiceKind> SmartGridEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartThings environment
        /// </summary>
        [TrnMap(MdmProperty.SmartThingsEnabledServices)]
        public TrnEnumCollection<MdmServiceKind> SmartThingsEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartLighting environment
        /// </summary>
        [TrnMap(MdmProperty.SmartLightingEnabledServices)]
        public TrnEnumCollection<MdmServiceKind> SmartLightingEnabledServices { get; set; }

        /// <summary>
        /// List of <see cref="MdmServiceKind"/> enabled for SmartNetwork environment
        /// </summary>
        [TrnMap(MdmProperty.SmartNetworkEnabledServices)]
        public TrnEnumCollection<MdmServiceKind> SmartNetworkEnabledServices { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()}";
        }
    }
}