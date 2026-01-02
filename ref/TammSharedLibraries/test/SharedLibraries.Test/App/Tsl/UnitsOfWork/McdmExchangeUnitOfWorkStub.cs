using Microsoft.Extensions.DependencyInjection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions.App;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MCDM;

namespace Terranova.Tamm.SharedLibraries.Test.App.UnitsOfWork
{
    [TrnDIRegisterService(typeof(IMcdmExchangeUnitOfWork), Lifetime = ServiceLifetime.Scoped)]
    public class McdmExchangeUnitOfWorkStub : TrnUnitOfWork<ITslContext>, IMcdmExchangeUnitOfWork
    {
        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            //nothing to do here
        }
    }
}
