using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Tests
{
    public interface IUnitOfWorkStub : ITrnUnitOfWork<IContextStub>
    {
    }

    [TrnDIRegisterService(typeof(IUnitOfWorkStub))]
    public class UnitOfWorkStub : TrnUnitOfWork<IContextStub>, IUnitOfWorkStub
    {
        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            //nothing to do here
        }
    }

    public interface IChildUnitOfWorkStub : IUnitOfWorkStub
    {
    }

    [TrnDIRegisterService(typeof(IChildUnitOfWorkStub))]
    public class ChildUnitOfWorkStub : TrnUnitOfWork<IContextStub>, IChildUnitOfWorkStub
    {
        public override void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName)
        {
            //nothing to do here
        }
    }
}
