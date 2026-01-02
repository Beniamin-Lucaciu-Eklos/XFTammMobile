using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF;

public class TrnTUFDefaultLoggerAdapter : ITrnTUFLoggerAdapter
{
    private readonly ITrnLogger _underlyingLogger;

    public TrnTUFDefaultLoggerAdapter(ITrnLogger underlyingLogger)
    {
        _underlyingLogger = underlyingLogger;
    }

    public bool Enabled => true;

    public LoggerType LoggerType => LoggerType.TextFile;

    public LoggerLevel MaxLoggerLevel => LoggerLevel.Fatal;

    public LoggerLevel MaxTempLoggerLevel => LoggerLevel.Fatal;

    public LoggerLevel MinLoggerLevel => LoggerLevel.Trace;

    public LoggerLevel MinTempLoggerLevel => LoggerLevel.Trace;

    public void Write(string message, LoggerLevel level)
    {
        WriteCore(message, level, null, null, null);
    }

    public void Write(string message, LoggerLevel level, Exception exception)
    {
        WriteCore(message, level, null, exception, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category)
    {
        WriteCore(message, level, category, null, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, Exception exception)
    {
        WriteCore(message, level, category, exception, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn)
    {
        WriteCore(message, level, category, exception, forceIdn);
    }

    private void WriteCore(string message, LoggerLevel level, MessageCategory? category, Exception exception, string forceIdn)
    {
        void buildMessage(ITrnLogMessageBuilder builder)
        {
            builder.Add(message);

            if (category is not null)
                builder.AddTag($"{category}");

            if (exception is not null)
                builder.SetException(exception);

            builder.AddIf(() => nameof(forceIdn), forceIdn);
        }

        switch (level)
        {
            case LoggerLevel.Information:
                _underlyingLogger.WriteInfo(b => buildMessage(b));
                break;

            case LoggerLevel.Warning:
                _underlyingLogger.WriteWarning(b => buildMessage(b));
                break;

            case LoggerLevel.Error:
                _underlyingLogger.WriteError(b => buildMessage(b));
                break;

            case LoggerLevel.Trace:
                _underlyingLogger.WriteTrace(b => buildMessage(b));
                break;

            case LoggerLevel.Debug:
                _underlyingLogger.WriteDebug(b => buildMessage(b));
                break;

            default:
                _underlyingLogger.WriteDebug(b => buildMessage(b));
                break;
        }
    }

    public void Dispose()
    {
        //nothing to do here
    }
}
