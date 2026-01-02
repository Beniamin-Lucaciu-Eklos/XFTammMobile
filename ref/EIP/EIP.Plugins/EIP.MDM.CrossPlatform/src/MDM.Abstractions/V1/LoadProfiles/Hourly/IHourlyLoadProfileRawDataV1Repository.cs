using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    public interface IHourlyLoadProfileRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalTammMobileHourlyLoadProfileRawDataV1 CreateTammMobile(InternalTammMobileHourlyLoadProfileRawDataV1 item);
        List<InternalTammMobileHourlyLoadProfileRawDataV1> CreateForTammMobileDataSet(List<InternalTammMobileHourlyLoadProfileRawDataV1> items);
    }
}
