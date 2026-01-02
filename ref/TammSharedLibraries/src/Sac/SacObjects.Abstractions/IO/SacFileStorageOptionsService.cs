using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace SACObjects.Abstractions.IO;

public interface ISacFileStorageOptionsService : ITrnFileStorageOptionsService
{
    string PdrStorePath { get; }

    string ResultsPath { get; }

    string CommunicationsPath { get; }

    string DirectivesPath { get; }

    string NetworkPath { get; }

    string PushPath { get; }

    string CommandsPath { get; }

    string AfterNotifyAction { get; }
}

public class SacFileStorageOptionsService : TrnFileStorageOptionsService<SacFileStorageOptions>, ISacFileStorageOptionsService
{
    public SacFileStorageOptionsService(IOptionsMonitor<SacFileStorageOptions> options)
        : base(options)
    {
    }

    public string PdrStorePath => Options.PdrStorePath;

    public string ResultsPath => Options.ResultsPath;

    public string CommunicationsPath => Options.CommunicationsPath;

    public string DirectivesPath => Options.DirectivesPath;

    public string NetworkPath => Options.NetworkPath;

    public string PushPath => Options.PushPath;

    public string CommandsPath => Options.CommandsPath;

    public string AfterNotifyAction => Options.AfterNotifyAction;
}
