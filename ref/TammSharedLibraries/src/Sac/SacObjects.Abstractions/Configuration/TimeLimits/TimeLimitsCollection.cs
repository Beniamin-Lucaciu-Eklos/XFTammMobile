using System.Configuration;

namespace SACObjects.Abstractions.Configuration.TimeLimits;

//TMBL [SHARING TimeLimitsCollection]
internal class TimeLimitsCollection : ConfigurationElementCollection
{
    public TimeLimitsElement this[int index]
    {
        get { return (TimeLimitsElement)BaseGet(index); }
        set
        {
            if (BaseGet(index) != null)
            {
                BaseRemoveAt(index);
            }
            BaseAdd(index, value);
        }
    }
    protected override ConfigurationElement CreateNewElement()
    {
        return new TimeLimitsElement();
    }

    protected override object GetElementKey(ConfigurationElement element)
    {
        return ((TimeLimitsElement)element).Id;
    }
}