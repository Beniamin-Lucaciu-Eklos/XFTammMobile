using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ServedMunicipalityV1 : ServedMunicipalityMainInfoV1
    {
        /// <summary>
        /// State/Region.
        /// </summary>
        [TrnMap(MdmProperty.State)]
        public string State { get; set; }

        /// <summary>
        /// Province.
        /// </summary>
        [TrnMap(MdmProperty.Province)]
        public string Province { get; set; }

        /// <summary>
        /// City.
        /// </summary>
        [TrnMap(MdmProperty.City)]
        public string City { get; set; }

        /// <summary>
        /// Postal code.
        /// </summary>
        [TrnMap(MdmProperty.PostalCode)]
        public string PostalCode { get; set; }

        /// <summary>
        /// Company to which the served municipality is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(State), State)
                .Add(nameof(Province), Province)
                .Add(nameof(City), City)
                .Add(nameof(PostalCode), PostalCode);
        }
    }
}