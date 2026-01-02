using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.VirtualServices
{
    public class VirtualServicesIntance
    {
        public Task ThWork { get; set; }
        public ITrnUnitOfWork UnitWork { get; set; }
    }
}
