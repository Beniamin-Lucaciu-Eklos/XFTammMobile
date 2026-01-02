using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles
{
    public interface ICompanyProfileV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, CompanyProfileV1Filters>
    {
        ICompanyProfileV1Service CompanyProfileV1Service { get; }

        IOperatorV1Service OperatorV1Service { get; }
    }
}