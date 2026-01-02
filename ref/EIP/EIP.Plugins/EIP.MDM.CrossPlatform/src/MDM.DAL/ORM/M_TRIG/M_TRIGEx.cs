using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    [ExcludeFromCodeCoverage]
    public class M_TRIGEx : M_TRIG
    {
        /// <summary>
        /// IdMax
        /// </summary>
        public long IdMax { get; set; }

        public MdmServiceKind? ServiceKind { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(IdMax), IdMax)
                .Add(nameof(ServiceKind), ServiceKind);
        }
    }
}