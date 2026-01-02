using System.Configuration;

namespace SACObjects.Abstractions.Configuration.AccessServer;

//TMBL [SHARING AccessServerAccount] 
internal class AccessServerAccountElement : ConfigurationElement
{
    [ConfigurationProperty("name", IsRequired = true)]
    public string Name
    {
        get { return (string)this["name"]; }
        set { this["name"] = value; }
    }

    [ConfigurationProperty("disco", IsRequired = true)]
    public string Disco
    {
        get { return (string)this["disco"]; }
        set { this["disco"] = value; }
    }

    [ConfigurationProperty("addr", IsRequired = true)]
    public string Addr
    {
        get { return (string)this["addr"]; }
        set { this["addr"] = value; }
    }

    public override string ToString()
    {
        return $"Url: {Addr} ";
    }
}

