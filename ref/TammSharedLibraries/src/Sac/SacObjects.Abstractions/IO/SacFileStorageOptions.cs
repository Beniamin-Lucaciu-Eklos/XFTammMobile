using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;

namespace SACObjects.Abstractions.IO;

public class SacFileStorageOptions : TrnFileStorageOptions<SacFileStorageOptions>,
                                            ITrnAcquireService<SacFileStorageOptions>,
                                            ITrnCloneService<SacFileStorageOptions>
{
    public override SacFileStorageOptions Acquire(SacFileStorageOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            PdrStorePath = other.PdrStorePath;
            ResultsPath = other.ResultsPath;
            CommunicationsPath = other.CommunicationsPath;
            DirectivesPath = other.DirectivesPath;
            NetworkPath = other.NetworkPath;
            PushPath = other.PushPath;
            CommandsPath = other.CommandsPath;
            AfterNotifyAction = other.AfterNotifyAction;
        }

        return this;
    }

    public const string SectionKey = nameof(SacFileStorageOptions);

    internal const string KEY_PDRSTOREFOLDER = "FSSerializables.PDRStoreFolder";

    internal const string KEY_DIRECTIVESFOLDER = "FSSerializables.DirectivesFolder";

    internal const string KEY_COMMUNICATIONSFOLDER = "FSSerializables.CommunicationsFolder";

    internal const string KEY_RESULTSFOLDER = "FSSerializables.ResultsFolder";

    internal const string KEY_NETWORKFOLDER = "FSSerializables.NetworkFolder";

    public const string KEY_PUSHFOLDER = "FSSerializables.PushFolder";

    public const string KEY_COMMANDFOLDER = "FSSerializables.CommandsFolder";

    internal const string KEY_AFTERNOTIFYACTION = "FSSerializables.AfterNotifyAction";
    public const string VALUE_DELETE_AFTERNOTIFYACTION = "Delete";
    public const string VALUE_MOVE_AFTERNOTIFYACTION = "Move";

    public string PdrStorePath { get; set; }

    public string ResultsPath { get; set; }

    public string CommunicationsPath { get; set; }

    public string DirectivesPath { get; set; }

    public string NetworkPath { get; set; }

    public string PushPath { get; set; }

    public string CommandsPath { get; set; }

    public string AfterNotifyAction { get; set; }
}
