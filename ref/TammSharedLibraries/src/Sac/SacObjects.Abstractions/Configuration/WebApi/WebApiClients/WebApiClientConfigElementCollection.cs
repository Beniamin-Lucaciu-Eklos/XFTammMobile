using System;
using System.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

internal class WebApiClientConfigElementCollection : ConfigurationElementCollection
{
    protected override ConfigurationElement CreateNewElement()
    {
        return new WebApiClientConfigElement();
    }

    protected override object GetElementKey(ConfigurationElement element)
    {
        return ((WebApiClientConfigElement)element).Name;
    }

    protected override string ElementName
    {
        get
        {
            return "WebApiClient";
        }
    }

    protected override bool IsElementName(string elementName)
    {
        return !string.IsNullOrEmpty(elementName) && elementName == "WebApiClient";
    }

    public override ConfigurationElementCollectionType CollectionType
    {
        get
        {
            return ConfigurationElementCollectionType.BasicMap;
        }
    }

    public WebApiClientConfigElement this[int index]
    {
        get
        {
            return BaseGet(index) as WebApiClientConfigElement;
        }
    }

    public new WebApiClientConfigElement this[string key]
    {
        get
        {
            return BaseGet(key) as WebApiClientConfigElement;
        }
    }
}
