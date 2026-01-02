using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    public interface IDeviceSecurityKeysV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(MdmServiceKind service, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest);

        TrnDataOutcome<TrnDto> SearchForWebTammApi(string companyId, MdmHesPluginTarget hesPlugin, MdmServiceKind service, DeviceSecurityKeysV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<DeviceSecurityKeysV1> Create(DeviceSecurityKeysV1 dto);

        TrnDataOutcome<DeviceSecurityKeysV1> Update(DeviceSecurityKeysV1 dto);

        SecurityKeyV1 BuildEnelTwoBeatToken(uint? numberOfValidityDays);

        DeviceSecurityKeysSearchOnHesOutcomeV1 Search(InternalHesPluginV1 plugin, MdmServiceKind service, DeviceSecurityKeysV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> EnqueueImportRequest(InternalSwMassiveOperationInfoV1 operation, SecurityKeysImportRequestV1 request);

        void ValidateSwMassiveOperation(DeviceSecurityKeysFileColumns rowFile, MdmServiceKind massiveOperationService, InternalHesPluginV1 plugin, WarehouseDeviceV1 device);

        void ValidateImportRequest(SecurityKeysImportRequestV1 request, TrnWebApiFileKind kind, string operatorId);

        InternalSwMassiveOperationInfoImportItemV1 Import(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);

        InternalSwMassiveOperationInfoImportItemV1 Check(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);

        void CheckImportedKeysConsistency(List<SecurityKeyV1> keys, DeviceSecurityKeysFileColumns rowFile);

        WarehouseDeviceV1 GetDeviceByRemoteReadingId(string remoteReadingId);

        DeviceSecurityKeysFileColumns GetMassiveOperationRowFile(List<KeyValuePair<string, string>> file);

        IDeviceSecurityKeysV1Repository LoadSecurityKeyRepositoryIfSwMassiveOperationIsValid(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, DeviceSecurityKeysFileColumns rowFile, out InternalHesPluginV1 plugin);

    }
}