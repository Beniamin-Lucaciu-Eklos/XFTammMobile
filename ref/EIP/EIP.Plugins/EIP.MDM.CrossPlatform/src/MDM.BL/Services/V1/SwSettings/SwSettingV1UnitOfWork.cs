using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings
{
    public interface ISwSettingV1UnitOfWork : IMdmUnitOfWork
    {
        ISwSettingV1Service SwSettingV1Service { get; }
    }

    public class SwSettingV1UnitOfWork : MdmV1UnitOfWork, ISwSettingV1UnitOfWork
    {
        private readonly Lazy<ISwSettingV1Service> _svcSwSettingV1;

        public SwSettingV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            _svcSwSettingV1 = new Lazy<ISwSettingV1Service>(BuildSwSettingV1Service);
        }

        public SwSettingV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwSettingV1 = new Lazy<ISwSettingV1Service>(BuildSwSettingV1Service);
        }

        private ISwSettingV1Service BuildSwSettingV1Service()
        {
            var repository = new SwSettingV1DbRepository() { UnitOfWork = this };
            var service = new SwSettingV1Service(repository) { UnitOfWork = this };
            return service;
        }

        public ISwSettingV1Service SwSettingV1Service => _svcSwSettingV1.Value;
    }
}