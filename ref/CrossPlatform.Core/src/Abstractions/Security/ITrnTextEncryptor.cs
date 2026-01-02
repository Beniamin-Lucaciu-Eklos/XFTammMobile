namespace Terranova.CrossPlatform.Core.Abstractions.Security;

public interface ITrnTextEncryptor
{
    string Encrypt(string text);
    string Decrypt(string text);

    string RemoveSensitiveData(string text, ITrnContext context);
    string RemoveSensitiveData(string text, string securitySafeText, ITrnContext context);
}
