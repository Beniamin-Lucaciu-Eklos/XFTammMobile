using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings
{
    public interface ICompanySettingV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        CompanySettingV1 Load(string id);

        List<CompanySettingV1> Search(CompanySettingV1Filters filters, TrnSearchSettingsV1 settings);

        string EnabledParameterFlag { get; }
    }
}
