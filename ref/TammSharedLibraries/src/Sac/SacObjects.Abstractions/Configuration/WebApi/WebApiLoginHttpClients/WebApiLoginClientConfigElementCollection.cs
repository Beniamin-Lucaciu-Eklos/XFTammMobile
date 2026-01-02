using System;
using System.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

internal class WebApiLoginClientConfigElementCollection : ConfigurationElementCollection
{
    protected override ConfigurationElement CreateNewElement()
    {
        return new WebApiLoginClientConfigElement();
    }

    protected override object GetElementKey(ConfigurationElement element)
    {
        return ((WebApiLoginClientConfigElement)element).Name;
    }

    protected override string ElementName
    {
        get
        {
            return "WebApiLoginClient";
        }
    }

    protected override bool IsElementName(string elementName)
    {
        return !string.IsNullOrEmpty(elementName) && elementName == "WebApiLoginClient";
    }

    public override ConfigurationElementCollectionType CollectionType
    {
        get
        {
            return ConfigurationElementCollectionType.BasicMap;
        }
    }

    public WebApiLoginClientConfigElement this[int index]
    {
        get
        {
            return BaseGet(index) as WebApiLoginClientConfigElement;
        }
    }

    public new WebApiLoginClientConfigElement this[string key]
    {
        get
        {
            return BaseGet(key) as WebApiLoginClientConfigElement;
        }
    }
}