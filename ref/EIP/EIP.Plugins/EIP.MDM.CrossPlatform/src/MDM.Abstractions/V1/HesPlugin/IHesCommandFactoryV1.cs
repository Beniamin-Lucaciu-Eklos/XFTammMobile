using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    public interface IHesCommandFactoryV1
    {
        ICommandV1HesRepository CreateHesCommandRepository(InternalHesPluginMainInfoV1 plugin, IMdmUnitOfWork uow);
    }
}
