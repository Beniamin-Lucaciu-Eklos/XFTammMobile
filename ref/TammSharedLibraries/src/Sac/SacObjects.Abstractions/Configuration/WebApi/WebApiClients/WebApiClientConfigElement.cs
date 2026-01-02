using System;
using System.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

internal class WebApiClientConfigElement : ConfigurationElement
{
    [ConfigurationProperty("Name", DefaultValue = "", IsRequired = true, IsKey = true)]
    public string Name
    {
        get { return (string)this["Name"]; }
        set { this["Name"] = value; }
    }

    [ConfigurationProperty("LoginClientName", DefaultValue = "", IsRequired = true, IsKey = false)]
    public string LoginClientName
    {
        get { return (string)this["LoginClientName"]; }
        set { this["LoginClientName"] = value; }
    }

    [ConfigurationProperty("User", DefaultValue = "", IsRequired = false, IsKey = false)]
    public string User
    {
        get { return (string)this["User"]; }
        set { this["User"] = value; }
    }

    [ConfigurationProperty("Url", DefaultValue = "", IsRequired = true, IsKey = true)]
    public Uri Url
    {
        get { return (Uri)this["Url"]; }
        set { this["Url"] = value; }
    }


    [ConfigurationProperty("Mode", DefaultValue = "", IsRequired = true, IsKey = true)]
    public string Mode
    {
        get { return (string)this["Mode"]; }
        set { this["Mode"] = value; }
    }

    [ConfigurationProperty("Type", DefaultValue = "Terranova", IsRequired = false, IsKey = true)]
    public string Type
    {
        get { return (string)this["Type"]; }
        set { this["Type"] = value; }
    }

    [ConfigurationProperty("Ppm", DefaultValue = "", IsRequired = false, IsKey = true)]
    public string Ppm
    {
        get { return (string)this["Ppm"]; }
        set { this["Ppm"] = value; }
    }

    [ConfigurationProperty("Token", DefaultValue = "", IsRequired = false, IsKey = true)]
    public string Token
    {
        get { return (string)this["Token"]; }
        set { this["Token"] = value; }
    }

    [ConfigurationProperty("Cert", DefaultValue = "", IsRequired = false, IsKey = true)]
    public string Cert
    {
        get { return (string)this["Cert"]; }
        set { this["Cert"] = value; }
    }

    [ConfigurationProperty("Routes", DefaultValue = "", IsRequired = false, IsKey = true)]
    public string Routes
    {
        get { return (string)this["Routes"]; }
        set { this["Routes"] = value; }
    }

    [ConfigurationProperty("ServiceProviderCode", DefaultValue = "", IsRequired = false, IsKey = true)]
    public string ServiceProviderCode
    {
        get { return (string)this["ServiceProviderCode"]; }
        set { this["ServiceProviderCode"] = value; }
    }

}
