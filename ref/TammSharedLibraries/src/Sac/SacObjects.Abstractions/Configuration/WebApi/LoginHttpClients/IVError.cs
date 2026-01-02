namespace SACObjects.Abstractions.Configuration.WebApi.LoginHttpClients;

public class IVError
{
    public bool error { get; set; }

    public ApiResult apiResult { get; set; }

    public string errorCode { get; set; }
    public string errorMessage { get; set; }
    public string errorStack { get; set; }
}