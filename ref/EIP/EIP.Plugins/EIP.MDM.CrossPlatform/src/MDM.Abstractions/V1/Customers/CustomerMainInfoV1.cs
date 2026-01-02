using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CustomerMainInfoV1 : ITrnDto
    {
        public CustomerMainInfoV1() { }

        public CustomerMainInfoV1(CustomerMainInfoV1 customerMainInfo)
        {
            Id = customerMainInfo.Id;
            Code = customerMainInfo.Code;
            Description = customerMainInfo.Description;
        }

        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Customer code
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Description of customer (ex. Last name, first name for private persons or business name for companies)
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id)
                .Add(nameof(Code), Code)
                .Add(nameof(Description), Description);
        }
    }
}
