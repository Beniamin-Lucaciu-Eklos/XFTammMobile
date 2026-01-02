using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    [ExcludeFromCodeCoverage]
    public class M_IEVEP_ALM : M_IEVEPKEY
    {
        public string IDN { get; set; }

        public string KSE { get; set; }

        public MdmDeviceEvent EGID { get; set; }

        public MdmServiceKind KS { get; set; }
    }
}
