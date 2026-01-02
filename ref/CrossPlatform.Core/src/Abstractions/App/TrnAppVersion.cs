using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

[ExcludeFromCodeCoverage]
public class TrnAppVersion : ITrnAcquireService<TrnAppVersion>, ITrnAcquireService<string, TrnAppVersion>
{
    /// <summary>
    /// Major
    /// </summary>
    public virtual int Major { get; set; }

    /// <summary>
    /// Minor
    /// </summary>
    public virtual int Minor { get; set; }

    /// <summary>
    /// Build
    /// </summary>
    public virtual int Build { get; set; }

    /// <summary>
    /// Revision
    /// </summary>
    public virtual string Revision { get; set; }

    /// <summary>
    /// FullVersion 
    /// returns Major.Minor.Build.Revision
    /// </summary>
    public virtual string FullVersion => $"{Major}.{Minor}.{Build}.{Revision}";

    /// <summary>
    /// Acquire
    /// updates ITrnAppVersion properties from other ITrnAppVersion 
    /// </summary>
    /// <param name="other">ITrnAppVersion other</param>
    /// <returns>new updated ITrnAppVersion</returns>
    public virtual TrnAppVersion Acquire(TrnAppVersion other)
    {
        if (other is not null && other != this)
        {
            Major = other.Major;
            Minor = other.Minor;
            Build = other.Build;
            Revision = other.Revision;
        }

        return this;
    }

    public TrnAppVersion Acquire(string other)
    {
        try
        {
            var items = other.Split('.');
            Major = int.Parse(items[0]);
            Minor = int.Parse(items[1]);
            Build = int.Parse(items[2]);
            Revision = items[3];
        }
        catch
        {
            Major = 0;
            Minor = 0;
            Build = 0;
            Revision = null;
        }

        return this;
    }

    /// <summary>
    /// ToString
    /// </summary>
    /// <returns>FullVersion property value</returns>
    public override string ToString()
    {
        return FullVersion;
    }
}
