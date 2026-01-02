using System;
using System.Configuration;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

internal class WebApiLoginClientConfigElement : ConfigurationElement
{
    [ConfigurationProperty("Name", DefaultValue = "", IsRequired = true, IsKey = true)]
    public string Name
    {
        get { return (string)this["Name"]; }
        set { this["Name"] = value; }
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


    [ConfigurationProperty("Auth", DefaultValue = "", IsRequired = true, IsKey = false)]
    public string Auth
    {
        get { return (string)this["Auth"]; }
        set { this["Auth"] = value; }
    }


    [ConfigurationProperty("Application", DefaultValue = "", IsRequired = true, IsKey = false)]
    public string Application
    {
        get { return (string)this["Application"]; }
        set { this["Application"] = value; }
    }


    [ConfigurationProperty("AuthKind", DefaultValue = TrnAuthenticationKind.Form, IsRequired = true, IsKey = false)]
    public TrnAuthenticationKind AuthKind
    {
        get { return (TrnAuthenticationKind)this["AuthKind"]; }
        set { this["AuthKind"] = value; }
    }

    [ConfigurationProperty("Type", DefaultValue = "Terranova", IsRequired = false, IsKey = true)]
    public string Type
    {
        get { return (string)this["Type"]; }
        set { this["Type"] = value; }
    }

    [ConfigurationProperty("Cert", DefaultValue = "", IsRequired = false, IsKey = false)]
    public string Cert
    {
        get { return (string)this["Cert"]; }
        set { this["Cert"] = value; }
    }

    [ConfigurationProperty("Routes", DefaultValue = "", IsRequired = false, IsKey = false)]
    public string Routes
    {
        get { return (string)this["Routes"]; }
        set { this["Routes"] = value; }
    }
}
