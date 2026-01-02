using Terranova.CrossPlatform.Core.Abstractions.Security;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public interface ITrnModelKey
    {
        string GetId(ITrnTextEncryptor encryptor);

        void MapKeys(string[] keys);

        bool IsValid();
    }
}
