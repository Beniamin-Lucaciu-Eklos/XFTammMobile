using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public interface ILoadProfileV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        LoadProfileInfoV1 Load(LoadProfileInfoV1Constraints constraints, string supplyPointCode);
        List<LoadProfileInfoV1> Search(LoadProfileInfoV1Constraints constraints, LoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings);
        VersionedLoadProfileInfoV1 Load(VersionedLoadProfileInfoV1Constraints constraints, string id);
        List<VersionedLoadProfileInfoV1> Search(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileInfoV1Filters filters, TrnSearchSettingsV1 settings);
        List<VersionedLoadProfileChartV1> SearchForChart(VersionedLoadProfileInfoV1Constraints constraints, VersionedLoadProfileChartV1Filters filters, TrnSearchSettingsV1 settings);
        OperationInfoV1 MarkForExport(LoadProfileExportRequestV1 request, MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, TrnSearchSettingsV1 settings);

        void BulkCreateForProcessing(List<InternalDeviceLoadProfileForProcessingV1> loadProfiles, DateTime receivingDate);
        void CreateForProcessing(InternalDeviceLoadProfileForProcessingV1 deviceReading, DateTime receivingDate);
    }
}