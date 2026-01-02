using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules
{
    public interface ISwModuleV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwModuleV1 Load(string id);

        List<SwModuleV1> Search(SwModuleV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings);
    }
}
