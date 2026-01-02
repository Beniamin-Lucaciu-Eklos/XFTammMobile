using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    public interface IAuthV1UnitOfWork : IMdmUnitOfWork
    {
        IAuthV1Service AuthV1Service { get; }
        IUserV1Service UserV1Service { get; }
    }
}
