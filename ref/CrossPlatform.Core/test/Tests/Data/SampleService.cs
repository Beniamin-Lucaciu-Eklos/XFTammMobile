using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Services;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public interface ISampleService : ITrnService<IUnitOfWorkStub>
    { 
    }

    [TrnDIRegisterService(typeof(ISampleService))]
    public class SampleService : ITrnService<IUnitOfWorkStub>, ISampleService
    {
        public SampleService(IUnitOfWorkStub uow)
        {
            UnitOfWork = uow;
        }

        public void Use(Lazy<IUnitOfWorkStub> dependency)
        {
            UnitOfWork = dependency.Value;
        }

        public void Use(IUnitOfWorkStub dependency)
        {
            UnitOfWork = dependency;
        }

        public IUnitOfWorkStub UnitOfWork { get; private set; }

        ITrnUnitOfWork ITrnService.UnitOfWork => UnitOfWork;
    }
}
