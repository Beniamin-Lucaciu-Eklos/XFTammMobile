using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WfmPackages;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WfmPackages;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WfmPackages
{
    public interface IWfmPackageInfoV1UnitOfWork : IMdmUnitOfWork
    {
        IWfmPackageInfoV1Service WfmPackageInfoV1Service { get; }
    }

    public class WfmPackageInfoV1UnitOfWork : MdmV1UnitOfWork, IWfmPackageInfoV1UnitOfWork
    {
        private readonly Lazy<IWfmPackageInfoV1Service> _svcWfmPackageInfoV1;

        public WfmPackageInfoV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcWfmPackageInfoV1 = new Lazy<IWfmPackageInfoV1Service>(() =>
            {
                var repoIAndroidPackageInfo = new AndroidPackageInfoV1Repository() { UnitOfWork = this };
                var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = this };
                var service = new WfmPackageInfoV1Service(repoIAndroidPackageInfo, repoSwSettings) { UnitOfWork = this };
                return service;
            });
        }

        public IWfmPackageInfoV1Service WfmPackageInfoV1Service => _svcWfmPackageInfoV1.Value;
    }
}
