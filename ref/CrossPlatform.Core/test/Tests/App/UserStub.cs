using Terranova.CrossPlatform.Core.Abstractions.Users;

namespace Terranova.CrossPlatform.Core.Tests
{
    public interface IUserStub : ITrnUser
    {
    }

    public class UserStub : TrnUser, IUserStub
    {
    }
}