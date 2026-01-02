using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Abstractions.Configuration.WebApiSender;

public class WebApiSenderOptions : ITrnAcquireService<WebApiSenderOptions>
{
    public const string MdmSectionKey = "MDMSenderSettings";
    public const string PatavinaSectionKey = "PatavinaSenderSettings";
    public const string TtsSectionKey = "TTSSenderSettings";
    public const string ChsSectionKey = "CHSSenderSettings";
    public const string TPSManagerSectionKey = "TPSManagerSettings";
    public const string URMSenderSectionKey = "URMSenderSettings";
    public const string NTMSenderSectionKey = "NTMSenderSettings";

    public WebApiSenderOptions Acquire(WebApiSenderOptions other)
    {
        if (other is not null && other != this)
        {
            var otherContent = other.Content ?? new Dictionary<string, string>();
            Content = new Dictionary<string, string>(otherContent);
        }

        return this;
    }

    public Dictionary<string, string> Content { get; set; }
}
