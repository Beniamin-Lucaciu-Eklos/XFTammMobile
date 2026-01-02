using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies
{
    public interface ICompanyV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, CompanyV1Filters>
    {
        ICompanyV1Service CompanyV1Service { get; }
    }
}
