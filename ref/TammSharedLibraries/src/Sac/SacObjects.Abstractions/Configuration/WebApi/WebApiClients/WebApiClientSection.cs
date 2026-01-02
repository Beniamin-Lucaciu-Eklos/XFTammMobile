using System.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApi.WebApiClients;

//TMBL [SHARING WebApiClientSection]
internal class WebApiClientSection : ConfigurationSection
{
    [ConfigurationProperty("WebApiClientList", IsDefaultCollection = false)]
    [ConfigurationCollection(typeof(WebApiClientConfigElementCollection),
        AddItemName = "add",
        ClearItemsName = "clear",
        RemoveItemName = "remove")]

    public WebApiClientConfigElementCollection Clients
    {
        get
        {
            return (WebApiClientConfigElementCollection)base["WebApiClientList"];
        }
    }
}
