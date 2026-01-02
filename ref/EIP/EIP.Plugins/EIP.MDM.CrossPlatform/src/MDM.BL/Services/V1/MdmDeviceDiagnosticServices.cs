using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmDeviceDiagnosticServices : IMdmDeviceDiagnosticServices
    {
        private Lazy<IAlarmSettingsV1Service> _svcAlarmSettingsV1;
        private Lazy<IDeviceDataV1Service> _svcDeviceDataV1;

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            var repositoryDeviceRawData = new Lazy<IDeviceRawDataV1Repository>(() => new DeviceRawDataV1DbRepository());
            var repositoryDeviceData = new Lazy<IDeviceDataV1Repository>(() => new DeviceDataV1DbRepository());
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            var repoTerranovaReadings = new Lazy<ITerranovaReadingsV1Repository>(() => new TerranovaReadingsV1Repository(wacTerranovaReadings));
            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
            var repoTerranovaWorkForce = new Lazy<ITerranovaWorkForceV1Repository>(() => new TerranovaWorkForceV1Repository(wacTerranovaWorkForce));

            _svcAlarmSettingsV1 = new Lazy<IAlarmSettingsV1Service>(() => new AlarmSettingsV1Service()
            { UnitOfWork = dependency.Value });

            _svcDeviceDataV1 = new Lazy<IDeviceDataV1Service>(() =>
            {
                var service = new DeviceDataV1Service(repositoryDeviceData.Value, repositoryDeviceRawData.Value, repoTerranovaReadings.Value, repoTerranovaWorkForce.Value)
                { UnitOfWork = dependency.Value };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        public DeviceRawDataV1 CreateDeviceRawData(DeviceRawDataV1 dto, MdmExternalSoftware source, DateTime? receivingDate, MdmDataSourceKind dataSourceKind)
        {
            var item = _svcDeviceDataV1.Value.Create(dto, source, receivingDate, dataSourceKind);
            return item;
        }
    }
}
