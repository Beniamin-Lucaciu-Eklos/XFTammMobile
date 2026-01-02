using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwChangeLogs
{
    public interface ISwChangeLogV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<SwChangeLogV1> Search(SwChangeLogV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings);
    }
}
