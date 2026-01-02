using Microsoft.Extensions.DependencyInjection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.UnitsOfWork;

namespace Terranova.Tamm.SharedLibraries.Test
{
    public interface ITslUnitOfWorkStub : ITslUnitOfWork<ITslContextStub>
    {
    }

    [TrnDIRegisterService(typeof(ITslUnitOfWorkStub), Lifetime = ServiceLifetime.Scoped)]
    public class TslUnitOfWork : TrnUnitOfWork<ITslContextStub>, ITslUnitOfWorkStub
    {
        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            //nothing to do here
        }
    }
}
