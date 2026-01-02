using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    internal class TrnEnumArrayFilter : TrnEnumArrayFilter<MdmElectricInterruptionKind>
    {
        private string v;

        public TrnEnumArrayFilter(string v)
        {
            this.v = v;
        }
    }
}