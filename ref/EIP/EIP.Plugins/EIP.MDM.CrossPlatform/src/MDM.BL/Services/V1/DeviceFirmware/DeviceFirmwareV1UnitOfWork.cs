using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware
{
    public class DeviceFirmwareV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, DeviceFirmwareInfoV1Filters>, IDeviceFirmwareV1UnitOfWork
    {
        private readonly Lazy<IDeviceFirmwareV1Service> _svcDeviceFirmwareV1;
        private readonly Lazy<IUserFileV1Service> _svcUserFileV1;

        public DeviceFirmwareV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            var repoSwMassiveOperation = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };
            var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };

            _svcDeviceFirmwareV1 = new Lazy<IDeviceFirmwareV1Service>(() =>
            {
                var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var repoHesProtocol = new HesProtocolV1DbRepository() { UnitOfWork = this };
                var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };

                var repoAttachment = new AttachmentV1DbRepository() { UnitOfWork = this };
                var service = new DeviceFirmwareV1Service(repoFirmware, repoHesProtocol, repoPlugin, repoAttachment, repoFileStorage)
                { UnitOfWork = this };
                return service;
            });

            _svcUserFileV1 = new Lazy<IUserFileV1Service>(() =>
            {
                var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = this };
                var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var service = new UserFileV1Service(repoAttachments, repoFileStorage, repoSwMassiveOperation, repoFirmware)
                { UnitOfWork = this };
                return service;
            });
        }

        public IDeviceFirmwareV1Service DeviceFirmwareV1Service => _svcDeviceFirmwareV1.Value;

        public IUserFileV1Service UserFileV1Service => _svcUserFileV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(DeviceFirmwareInfoV1Filters filters)
        {
            DeviceFirmwareV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, DeviceFirmwareInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new DeviceFirmwareV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                DeviceFirmwareService = DeviceFirmwareV1Service
            };

            return contentInfo;
        }
    }
}