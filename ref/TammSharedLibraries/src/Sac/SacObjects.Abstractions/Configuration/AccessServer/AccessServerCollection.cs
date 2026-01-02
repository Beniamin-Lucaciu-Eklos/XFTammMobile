namespace SACObjects.Abstractions.Configuration.AccessServer;
using System.Configuration;

//TMBL [SHARING AccessServerCollection]
internal class AccessServerCollection : ConfigurationElementCollection
{
    protected override ConfigurationElement CreateNewElement()
    {
        return new AccessServerAccountElement();
    }

    protected override object GetElementKey(ConfigurationElement element)
    {
        return ((AccessServerAccountElement)element).Name;
    }

    protected override string ElementName
    {
        get
        {
            return "AccessServerAccount";
        }
    }

    protected override bool IsElementName(string elementName)
    {
        return !string.IsNullOrEmpty(elementName) && elementName == "AccessServerAccount";
    }

    public override ConfigurationElementCollectionType CollectionType
    {
        get
        {
            return ConfigurationElementCollectionType.BasicMap;
        }
    }

    public AccessServerAccountElement this[int index]
    {
        get
        {
            return BaseGet(index) as AccessServerAccountElement;
        }
    }

    public new AccessServerAccountElement this[string key]
    {
        get
        {
            return BaseGet(key) as AccessServerAccountElement;
        }
    }
}

