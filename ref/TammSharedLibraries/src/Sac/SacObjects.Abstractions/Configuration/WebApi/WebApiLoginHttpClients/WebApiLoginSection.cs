using System.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiLoginHttpClients;

//TMBL [SHARING WebApiLoginSection]
internal class WebApiLoginSection : ConfigurationSection
{
    [ConfigurationProperty("WebApiLoginClientList", IsDefaultCollection = false)]
    [ConfigurationCollection(typeof(WebApiLoginClientConfigElementCollection),
        AddItemName = "add",
        ClearItemsName = "clear",
        RemoveItemName = "remove")]

    public WebApiLoginClientConfigElementCollection Clients
    {
        get
        {
            return (WebApiLoginClientConfigElementCollection)base["WebApiLoginClientList"];
        }
    }
}
