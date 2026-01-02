using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings
{
    [ExcludeFromCodeCoverage]
    public class MdmSettingV1
    {
        public string Param { get; set; }

        public string HostId { get; set; }

        public string Configuration { get; set; }

        public DateTime StartValidityDate { get; set; }
    }
}
