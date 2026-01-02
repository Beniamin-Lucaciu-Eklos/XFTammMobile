using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Collections.Immutable;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace SACObjects.Abstractions.Configuration.WebApiSender;

public interface IWebApiSenderOptionsService : ITrnOptionsService<WebApiSenderOptions>
{
    ImmutableDictionary<string, string> Content { get; }
}

public class WebApiSenderOptionsService : TrnOptionsMonitorService<WebApiSenderOptions, string>, IWebApiSenderOptionsService
{
    public WebApiSenderOptionsService(IOptionsMonitor<WebApiSenderOptions> options, string sectionKey)
        : base(options, sectionKey)
    {
    }

    protected override void Acquire(WebApiSenderOptions other)
    {
        if (other is null)
            return;

        base.Acquire(other);

        Content = other.Content?.ToImmutableDictionary() ?? new Dictionary<string, string>().ToImmutableDictionary();
    }

    public ImmutableDictionary<string, string> Content { get; private set; }
}
