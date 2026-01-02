using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class TammMobileHourlyLoadProfileRawDataV1 : HourlyLoadProfileRawDataV1
    {
        [TrnMap(MdmProperty.CompanyId)]
        public string CompanyId { get; set; }

        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        [TrnMap(MdmProperty.Service)]
        public MdmServiceKind Service { get; set; }
    }
}
