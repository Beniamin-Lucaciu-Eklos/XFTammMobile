using System.Configuration;

namespace SACObjects.Abstractions.Configuration.AccessServer;

//TMBL [SHARING AccessServerConfigurationSection]
internal class AccessServerSection : ConfigurationSection
{
    [ConfigurationProperty("AccessServerAccounts", IsDefaultCollection = true, IsKey = false, IsRequired = true)]
    public AccessServerCollection AccessServerMembers
    {
        get
        {
            return base["AccessServerAccounts"] as AccessServerCollection;
        }

        set
        {
            base["AccessServerAccounts"] = value;
        }
    }
}

