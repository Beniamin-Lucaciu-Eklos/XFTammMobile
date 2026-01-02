using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.IO;
using TammMobile.Core.App;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.NLog;

namespace TammMobile.Core.Diagnostics;

public class TMLogFactory : TrnNLogFactory
{
    public TMLogFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    public override Lazy<ITrnLogger> Create()
    {
        return base.Create();
    }

    public override Lazy<ITrnLogger> Create(Action<TrnNLogBuilder> build)
    {
        return base.Create(build);
    }

    protected override ITrnLogger OnCreate()
    {
        return base.OnCreate();
    }

    protected override ITrnLogger OnCreate(Action<TrnNLogBuilder> build)
    {
        return base.OnCreate(build);
    }

    protected override ITrnLogger CreateCore(TrnNLogOptions options)
    {
        var svcAppSettings = ServiceProvider.GetRequiredService<ITMAppOptionsService>();
        var svcFileStorageSettings = ServiceProvider.GetRequiredService<ITMFileStorageOptionsService>();
        var svcDiagnosticsSettings = ServiceProvider.GetRequiredService<ITMDiagnosticsSettingsService>();

        var fileName = svcAppSettings.Name + "_${date:format=yyyyMMdd}.log";
        options.PathFileName = Path.Combine(svcFileStorageSettings.LogPath, fileName);

        options.IsDailyArchive = true;

        options.IsTraceEnabled = true;

        var logger = base.CreateCore(options);

#if DEBUG_TEST_FEATURES
        var svcDebugSettings = ServiceProvider.GetRequiredService<Debugging.ITMDebugSettingsService>();
        logger.Trace.Listeners.Add(new TMTestTraceListener(false, svcDebugSettings.IsBreakOnError, svcDebugSettings.IsBreakOnTag));
#endif
        var logTags = svcDiagnosticsSettings.GetOptions().LogTags;

        foreach (TraceListener l in logger.Trace.Listeners)
        {
            l.Filter = new TMTagTraceFilter(logTags);
        }

        Tsm.TsmFactory.Logger = new TsmLogListener();

        TsmLogListener.Logger = svcDiagnosticsSettings.LogTags.GetFlag(TMLogTag.DeviceIO) ? logger : null;

        return logger;
    }
}
