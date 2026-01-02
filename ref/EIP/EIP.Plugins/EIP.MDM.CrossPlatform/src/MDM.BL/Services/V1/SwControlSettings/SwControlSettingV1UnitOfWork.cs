using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwControlSettings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwControlSettings
{
    public interface ISwControlSettingV1UnitOfWork : IMdmUnitOfWork
    {
        ISwControlSettingV1Service SwControlSettingV1Service { get; }
    }

    public class SwControlSettingV1UnitOfWork : MdmV1UnitOfWork, ISwControlSettingV1UnitOfWork
    {
        private readonly Lazy<ISwControlSettingV1Service> _svcSwControlSettingV1;

        public SwControlSettingV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwControlSettingV1 = new Lazy<ISwControlSettingV1Service>(() =>
             {
                 var repository = new SwControlSettingV1DbRepository() { UnitOfWork = this };
                 var service = new SwControlSettingV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwControlSettingV1Service SwControlSettingV1Service => _svcSwControlSettingV1.Value;
    }
}
