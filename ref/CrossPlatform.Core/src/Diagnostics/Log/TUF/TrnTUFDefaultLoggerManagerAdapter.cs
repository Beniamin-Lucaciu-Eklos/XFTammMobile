using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF;

public class TrnTUFDefaultLoggerManagerAdapter : ITrnTUFLoggerManagerAdapter
{
    private readonly ITrnLogger _logger;

    private readonly ITrnTUFLoggerAdapter _loggerAdapter;

    public TrnTUFDefaultLoggerManagerAdapter(ITrnLogger logger)
    {
        _logger = logger;
        _loggerAdapter = new TrnTUFDefaultLoggerAdapter(_logger);
    }

    public ITrnTUFLoggerAdapter GetLogger(LoggerType loggerType)
    {
        return _loggerAdapter;
    }

    public void ChangeInstanceSettings(LoggerType loggerType, bool enabled, LoggerLevel minLevel, LoggerLevel maxLevel)
    {
        //nothing to do here
    }

    public void Debug(string message, params object[] args)
    {
        _logger.WriteDebug(b => b.AddFormat(message, args));
    }

    public void DebugPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteDebug(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Error(Exception exception)
    {
        _logger.WriteError(exception);
    }

    public void Error(string message, Exception exception, params object[] args)
    {
        if (exception is not null)
            _logger.WriteError(exception, b => b.AddFormat(message, args));
        else
            _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void Error(string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void ErrorPart(string forceIDN, string part, Exception exception)
    {
        _logger.WriteError(exception, b => b.Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void ErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        if (exception is not null)
            _logger.WriteError(exception, b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
        else
            _logger.WriteError(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void ErrorPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Fatal(string message, Exception exception, params object[] args)
    {
        if (exception is not null)
            _logger.WriteError(exception, b => b.AddFormat(message, args));
        else
            _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void Fatal(string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void FatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        if (exception is not null)
            _logger.WriteError(exception, b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
        else
            _logger.WriteError(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void FatalPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Info(string message, params object[] args)
    {
        _logger.WriteInfo(b => b.AddFormat(message, args));
    }

    public void InfoPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteInfo(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Trace(string message, params object[] args)
    {
        _logger.WriteTrace(b => b.AddFormat(message, args));
    }

    public void TracePart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteTrace(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Warn(string message, params object[] args)
    {
        _logger.WriteWarning(b => b.AddFormat(message, args));
    }

    public void WarnPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteWarning(b => b.AddFormat(message, args).Add(nameof(forceIDN), forceIDN).Add(nameof(part), part));
    }

    public void Write(string message, LoggerLevel level, LoggerType loggerTypes)
    {
        _loggerAdapter.Write(message, level);
    }

    public void Write(string message, LoggerLevel level, LoggerType loggerTypes, Exception exception)
    {
        _loggerAdapter.Write(message, level, exception);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes)
    {
        _loggerAdapter.Write(message, level, category);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception)
    {
        _loggerAdapter.Write(message, level, category, exception);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn)
    {
        _loggerAdapter.Write(message, level, category, exception, forceIdn);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn, string partID)
    {
        _loggerAdapter.Write(message, level, category, exception, forceIdn);
    }

    public void WriteAll(string message, LoggerLevel level)
    {
        _loggerAdapter.Write(message, level);
    }

    public void WriteAll(string message, LoggerLevel level, Exception exception)
    {
        _loggerAdapter.Write(message, level, exception);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category)
    {
        _loggerAdapter.Write(message, level, category);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception)
    {
        _loggerAdapter.Write(message, level, category, exception);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn)
    {
        _loggerAdapter.Write(message, level, category, exception, forceIdn);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn, string partID)
    {
        _loggerAdapter.Write($"({partID}) - {message}", level, category, exception, forceIdn);
    }

    public void WriteAllDebug(string message, params object[] args)
    {
        _logger.WriteDebug(b => b.AddFormat(message, args));
    }

    public void WriteAllDebugPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteWarning(b => b.AddFormat("$({part}) - {message}", args).Add(nameof(forceIDN), forceIDN));
    }

    public void WriteAllError(Exception exception)
    {
        _logger.WriteError(exception);
    }

    public void WriteAllError(string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void WriteAllError(string message, Exception exception, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args).SetException(exception));
    }

    public void WriteAllErrorPart(string forceIDN, string part, Exception exception)
    {
        _logger.WriteError(b => b.Add(part).SetException(exception));
    }

    public void WriteAllErrorPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteError(b => BuildMessage(b, forceIDN, part, message, null, args));
    }

    public void WriteAllErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        _logger.WriteError(b => BuildMessage(b, forceIDN, part, message, exception, args));
    }

    public void WriteAllFatal(string message, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args));
    }

    public void WriteAllFatal(string message, Exception exception, params object[] args)
    {
        _logger.WriteError(b => b.AddFormat(message, args).SetException(exception));
    }

    public void WriteAllFatalPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteError(b => BuildMessage(b, forceIDN, part, message, null, args));
    }

    public void WriteAllFatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        _logger.WriteError(b => BuildMessage(b, forceIDN, part, message, exception, args));
    }

    public void WriteAllInfo(string message, params object[] args)
    {
        _logger.WriteInfo(b => b.AddFormat(message, args));
    }

    public void WriteAllInfoPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteInfo(b => BuildMessage(b, forceIDN, part, message, null, args));
    }

    public void WriteAllTrace(string message, params object[] args)
    {
        _logger.WriteTrace(b => b.AddFormat(message, args));
    }

    public void WriteAllTracePart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteTrace(b => BuildMessage(b, forceIDN, part, message, null, args));
    }

    public void WriteAllWarn(string message, params object[] args)
    {
        _logger.WriteWarning(b => b.AddFormat(message, args));
    }

    public void WriteAllWarnPart(string forceIDN, string part, string message, params object[] args)
    {
        _logger.WriteWarning(b => BuildMessage(b, forceIDN, part, message, null, args));
    }

    private static void BuildMessage(ITrnLogMessageBuilder builder, string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        builder
            .AddIf(() => nameof(part), part)
            .AddFormat(message, args)
            .AddIf(() => nameof(forceIDN), forceIDN);

        if (exception is not null)
            builder.SetException(exception);
    }

    public void Dispose()
    {
    }
}