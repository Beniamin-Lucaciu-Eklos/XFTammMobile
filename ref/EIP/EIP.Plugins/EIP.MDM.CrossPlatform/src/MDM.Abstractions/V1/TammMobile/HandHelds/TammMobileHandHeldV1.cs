using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds
{
    [ExcludeFromCodeCoverage]
    public class TammMobileHandHeldV1 : ITrnDto
    {
        public string Id { get; set; }

        public TammMobilePlatform Platform { get; set; }

        public string ApplicationVersion { get; set; }

        public string HandHeldDescription { get; set; }

        public DateTime? CreationDate { get; set; }

        public string CompanyId { get; set; }
    }
}
