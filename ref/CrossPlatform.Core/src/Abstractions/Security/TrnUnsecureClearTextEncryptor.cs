using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Security;

namespace Terranova.CrossPlatform.Core.Security;

public sealed class TrnUnsecureClearTextEncryptor : ITrnTextEncryptor
{
    private static readonly Lazy<TrnUnsecureClearTextEncryptor> _instance = new Lazy<TrnUnsecureClearTextEncryptor>(() => new TrnUnsecureClearTextEncryptor());

    public static TrnUnsecureClearTextEncryptor Instance => _instance.Value;

    private TrnUnsecureClearTextEncryptor()
    {
    }

    string ITrnTextEncryptor.Decrypt(string text)
    {
        return text;
    }

    string ITrnTextEncryptor.Encrypt(string text)
    {
        return text;
    }

    public string RemoveSensitiveData(string text, ITrnContext context)
    {
        return text;
    }

    public string RemoveSensitiveData(string text, string securitySafeText, ITrnContext context)
    {
        return text;
    }
}