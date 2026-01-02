using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMassiveOperation;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles
{
    public interface IUserFileV1UnitOfWork : IMdmUnitOfWork
    {
        IUserFileV1Service UserFileV1Service { get; }
    }

    public class UserFileV1UnitOfWork : MdmV1UnitOfWork, IUserFileV1UnitOfWork
    {
        private Lazy<IUserFileV1Service> _svcUserFileV1;

        public UserFileV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
        }

        public UserFileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            _svcUserFileV1 = new Lazy<IUserFileV1Service>(() =>
             {
                 var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = this };
                 var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = this };
                 var repoSwMassiveOperation = new SwMassiveOperationV1DbRepository() { UnitOfWork = this };
                 var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                 var service = new UserFileV1Service(repoAttachments, repoFileStorage, repoSwMassiveOperation, repoFirmware)
                 { UnitOfWork = this };
                 return service;
             });
        }

        public IUserFileV1Service UserFileV1Service => _svcUserFileV1.Value;
    }
}