namespace SACObjects.Abstractions.Configuration.WebApi;

public class ApiReplyOutcome<T>
{
    public string error { get; set; }
    public System.Net.HttpStatusCode status { get; set; }
    public T reply { get; set; }
}

