namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class LoginInfoUrmet
{
    /// <summary>
    /// User name
    /// </summary>
    public string user { get; set; }
    /// <summary>
    /// Password (clear text)
    /// </summary>
    public string password { get; set; }
}
