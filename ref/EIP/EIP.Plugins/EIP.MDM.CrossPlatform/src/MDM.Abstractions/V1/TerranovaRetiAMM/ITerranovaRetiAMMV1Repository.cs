using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaRetiAMM
{
    public interface ITerranovaRetiAMMV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> PushErpReadings(List<InternalUnknownReadingExportedV1> unknownReadingsExported);
        Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> PushErpHourlyTraces(List<InternalUnknownHourlyLoadProfileExportedV1> unknownHourlyLoadProfilesExported);
        Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> PushErpDeviceEvents(List<InternalUnknownDeviceEventExportedV1> unknownDeviceEventsExported);
        DeviceSecurityKeysSearchOnHesOutcomeV1 SearchKeys(string companyId, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest);
    }
}
