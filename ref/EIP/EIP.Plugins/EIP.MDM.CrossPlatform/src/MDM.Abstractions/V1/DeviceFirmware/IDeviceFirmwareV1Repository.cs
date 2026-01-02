using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    public interface IDeviceFirmwareV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalDeviceFirmwareV1 Load(string id);
        DeviceFirmwareInfoV1 LoadforExtended(string id);

        List<DeviceFirmwareInfoV1> SearchforExtended(DeviceFirmwareInfoV1Filters filters, TrnSearchSettingsV1 settings);
        List<InternalDeviceFirmwareV1> Search(TrnStringFilter filename, TrnStringArrayFilter companyId, TrnSearchSettingsV1 settings);

        DeviceFirmwareInfoV1 Create(DeviceFirmwareV1 dto, string fileName, byte[] content, List<InternalHesPluginV1> plugins);
        DeviceFirmwareInfoV1 UpdateFirmwareInfo(DeviceFirmwareEditV1 dto);
        DeviceFirmwareInfoV1 UpdateStatus(string id, MdmDeviceFirmwareStatus status);
        List<InternalHesPluginV1> SearchPluginByFirmware(string companyId, string fileName);
        InternalDeviceFirmwareV1 UpdateFirmwareInfoAfterSinglePluginAlignment(InternalDeviceFirmwareV1 firmware, DateTime dateTime, InternalHesPluginMainInfoV1 plugin);
        int UpdateFirmwareInfoAfterCompletedPluginAlignment(string id, DateTime alignmentDate);
        List<InternalDeviceFirmwareV1> MarkToAlign(string marker, TrnSearchSettingsV1 settings);
        int Unmark(List<string> markers);
        int UnmarkForCleanup(string cleanupMarker);
        bool IsCodeSupported(string code);
    }
}
