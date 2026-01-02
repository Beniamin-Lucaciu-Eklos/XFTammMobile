namespace Terranova.CrossPlatform.Core.Tests.Configuration;

//TMBL [SHARING AccessServerCollection]
public class AccessServerCollection : System.Configuration.ConfigurationElementCollection
{
    protected override System.Configuration.ConfigurationElement CreateNewElement()
    {
        return new AccessServerAccountElement();
    }

    protected override object GetElementKey(System.Configuration.ConfigurationElement element)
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

    public override System.Configuration.ConfigurationElementCollectionType CollectionType
    {
        get
        {
            return System.Configuration.ConfigurationElementCollectionType.BasicMap;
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

