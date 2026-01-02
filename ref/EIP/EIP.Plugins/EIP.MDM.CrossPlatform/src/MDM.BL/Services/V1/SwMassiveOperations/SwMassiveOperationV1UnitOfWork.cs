using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations
{
    public class SwMassiveOperationV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, SwMassiveOperationV1Filters>, ISwMassiveOperationV1UnitOfWork
    {
        private Lazy<ISwMassiveOperationV1Service> _svcSwMassiveOperationV1;
        private Lazy<IUserFileV1Service> _svcUserFileV1;


        public SwMassiveOperationV1UnitOfWork(IMdmUnitOfWork parent)
        : base(parent)
        {
        }
        public SwMassiveOperationV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            var repoSwMassiveOperation = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };

            _svcSwMassiveOperationV1 = new Lazy<ISwMassiveOperationV1Service>(() =>
            {
                var service = new SwMassiveOperationV1Service(repoSwMassiveOperation) { UnitOfWork = this };
                return service;
            });

            _svcUserFileV1 = new Lazy<IUserFileV1Service>(() =>
            {
                var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = this };
                var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var service = new UserFileV1Service(repoAttachments, repoFileStorage, repoSwMassiveOperation, repoFirmware)
                { UnitOfWork = this };
                return service;
            });
        }

        public ISwMassiveOperationV1Service SwMassiveOperationV1Service => _svcSwMassiveOperationV1.Value;

        public IUserFileV1Service UserFileV1Service => _svcUserFileV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(SwMassiveOperationV1Filters filters)
        {
            SwMassiveOperationV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, SwMassiveOperationV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new SwMassiveOperationV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                SwMassiveOperationService = SwMassiveOperationV1Service
            };

            return contentInfo;
        }
    }
}