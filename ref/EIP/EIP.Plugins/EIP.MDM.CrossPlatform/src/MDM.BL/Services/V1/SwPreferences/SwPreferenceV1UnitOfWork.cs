using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwPreferences;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwPreferences
{
    public interface ISwPreferenceV1UnitOfWork : IMdmUnitOfWork
    {
        ISwPreferenceV1Service SwPreferenceV1Service { get; }
    }

    public class SwPreferenceV1UnitOfWork : MdmV1UnitOfWork, ISwPreferenceV1UnitOfWork
    {
        private readonly Lazy<ISwPreferenceV1Service> _svcSwPreferenceV1;

        public SwPreferenceV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcSwPreferenceV1 = new Lazy<ISwPreferenceV1Service>(() =>
             {
                 var repository = new SwPreferenceV1DbRepository() { UnitOfWork = this };
                 var service = new SwPreferenceV1Service(repository) { UnitOfWork = this };
                 return service;
             });
        }

        public ISwPreferenceV1Service SwPreferenceV1Service => _svcSwPreferenceV1.Value;
    }
}