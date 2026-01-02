namespace Terranova.CrossPlatform.Core.Tests.Configuration;

//TMBL [SHARING AccessServerConfigurationSection ]
public class AccessServerConfigurationSection : System.Configuration.ConfigurationSection
{
    [System.Configuration.ConfigurationProperty("AccessServerAccounts", IsDefaultCollection = true, IsKey = false, IsRequired = true)]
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

