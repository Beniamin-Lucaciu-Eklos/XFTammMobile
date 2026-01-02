using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnLogger
    {
        ITrnTraceSource Trace { get; }

        ITrnDiagnosticSource Diagnostics { get; }

        Func<ITrnLogMessageBuilder> CreateMessageBuilder { get; }

        string ComposeTags(IEnumerable<string> tags);

        string GetExceptionDetailsMessage(Exception ex);

        string GetBaseAndExceptionMessage(Exception ex);

        string NormalizeDateTime(DateTime value);
        string NormalizeNewLineCharacters(string message);

        string WriteEntry(ITrnLogEntry entry);

        string WriteTrace(Exception ex);
        string WriteTrace(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteTrace(Action<ITrnLogMessageBuilder> build);
        string WriteTrace(Exception ex, params string[] tags);
        string WriteTrace(string message, params string[] tags);
        IDisposable WriteTraceMethodExecution(Action<ITrnLogMessageBuilder> build);


        string WriteDebug(Exception ex);
        string WriteDebug(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteDebug(Action<ITrnLogMessageBuilder> build);
        string WriteDebug(Exception ex, params string[] tags);
        string WriteDebug(string message, params string[] tags);

        string WriteWarning(Exception ex);
        string WriteWarning(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteWarning(Action<ITrnLogMessageBuilder> build);
        string WriteWarning(Exception ex, params string[] tags);
        string WriteWarning(string message, params string[] tags);

        string WriteInfo(Exception ex);
        string WriteInfo(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteInfo(Action<ITrnLogMessageBuilder> build);
        string WriteInfo(string message, params string[] tags);

        string WriteError(Exception ex);
        string WriteError(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteError(Action<ITrnLogMessageBuilder> build);
        string WriteError(Exception ex, string additionalInformations, params string[] tags);
        string WriteError(string message, params string[] tags);

        string WriteDbError(Exception ex);
        string WriteDbError<T>(Exception ex);
        string WriteDbError(Exception ex, Action<ITrnLogMessageBuilder> build);
        string WriteDbError<T>(Exception ex, Action<ITrnLogMessageBuilder> build);

        string WriteDbError<T>(Exception ex, TrnDataOperation operation, params string[] tags);
        string WriteDbError<T>(Exception ex, TrnDataOperation operation, T entity, params string[] tags);
        string WriteDbError(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, params string[] tags);
        string WriteDbError<T>(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, params string[] tags);
        string WriteDbError<T>(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, T entity, params string[] tags);
        string WriteDbError<T>(Exception ex, string operation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity, params string[] tags);
    }
}
