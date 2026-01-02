using Terranova.CrossPlatform.Core.Abstractions.Users;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface ITslUser : ITrnUser
{
}

public class TslUser : TrnUser, ITslUser
{
}