using System.Configuration;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

//TMBL [SHARING ConfigurationSectionTimeLimits]
internal class TimeLimitsElement : ConfigurationElement
{
    [ConfigurationProperty("id", IsKey = true, IsRequired = true)]
    public string Id
    {
        get { return (string)this["id"]; }
        set { this["id"] = value; }
    }

    [ConfigurationProperty("disco", IsRequired = true)]
    public string Disco
    {
        get { return (string)this["disco"]; }
        set { this["disco"] = value; }
    }

    [ConfigurationProperty("type", IsRequired = true)]
    public string Type
    {
        get { return (string)this["type"]; }
        set { this["type"] = value; }
    }

    [ConfigurationProperty("upperLimitOfMinutes", IsRequired = true)]
    public int UpperLimitOfMinutes
    {
        get { return (int)this["upperLimitOfMinutes"]; }
        set { this["upperLimitOfMinutes"] = value; }
    }

    [ConfigurationProperty("lowerLimitOfMinutes", IsRequired = true)]
    public int LowerLimitOfMinutes
    {
        get { return (int)this["lowerLimitOfMinutes"]; }
        set { this["lowerLimitOfMinutes"] = value; }
    }
}