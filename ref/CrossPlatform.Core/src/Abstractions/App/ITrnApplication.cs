using System;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

public interface ITrnApplication : ITrnDIDependent<IServiceProvider>
{
    string Name { get; }

    string Title { get; }

    TrnAppVersion Version { get; }

    ITrnConfiguration Configuration { get; }

    ITrnPlatformService PlatformService { get; }

    ITrnAppOptionsService Options { get; }

    ITrnFileStorageOptionsService FileStorageOptions { get; }

    ITrnLogger Logger { get; }

    /// <summary>
    /// The application's configured services.
    /// </summary>
    IServiceProvider Services { get; }

    bool IsAppToApp { get; }

    bool IsOnline { get; }

    void Terminate();
}