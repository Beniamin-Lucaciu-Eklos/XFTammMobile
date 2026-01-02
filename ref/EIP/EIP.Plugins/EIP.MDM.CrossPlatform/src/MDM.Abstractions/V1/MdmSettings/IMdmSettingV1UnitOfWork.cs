using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings
{
    public interface IMdmSettingV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, MdmSettingV1Filters>
    {
        IMdmSettingV1Service MdmSettingV1Service { get; }
    }
}
