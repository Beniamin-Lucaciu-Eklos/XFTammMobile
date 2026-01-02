namespace Terranova.CrossPlatform.Core.Tests.Configuration;

//TMBL [SHARING AccessServerAccount] 
public class AccessServerAccountElement : System.Configuration.ConfigurationElement
{
    [System.Configuration.ConfigurationProperty("name", IsRequired = true)]
    public string Name
    {
        get { return (string)this["name"]; }
        set { this["name"] = value; }
    }

    [System.Configuration.ConfigurationProperty("disco", IsRequired = true)]
    public string Disco
    {
        get { return (string)this["disco"]; }
        set { this["disco"] = value; }
    }

    [System.Configuration.ConfigurationProperty("addr", IsRequired = true)]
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

