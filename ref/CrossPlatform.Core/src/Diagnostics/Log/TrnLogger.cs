using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnLogger : ITrnLogger
    {
        public TrnLogger(ITrnTraceSource traceSource, Func<ITrnLogMessageBuilder> createMessageBuilder)
        {
            CreateMessageBuilder = createMessageBuilder;
            Trace = traceSource;
        }

        public virtual ITrnTraceSource Trace { get; }

        //FRM 20 it is always null
        public ITrnDiagnosticSource Diagnostics { get; }

        public Func<ITrnLogMessageBuilder> CreateMessageBuilder { get; private set; }

        protected virtual string GetCallingMethodName()
        {
            string methodName = string.Empty;
            try
            {
                StackFrame[] frames = new StackTrace().GetFrames();

                if (frames is not null)
                {
                    foreach (StackFrame stackFrame in frames)
                    {
                        if (stackFrame is null)
                        {
                            continue;
                        }

                        var method = stackFrame.GetMethod();

                        if (method is null)
                        {
                            // On some platforms (e.g. on mono), StackFrame.GetMethod() may return null
                            // e.g. for this stack frame:
                            // at (wrapper dynamic-method) System.Object:lambda_method (System.Runtime.CompilerServices.Closure,object,object))
                            methodName = "(unknown)";
                            break;
                        }

                        string module = method?.DeclaringType?.FullName;

                        if (module is null)
                        {
                            continue;
                        }

                        if (IsSystemModuleName(module))
                        {
                            continue;
                        }

                        (module, methodName) = DemangleAsyncMethodName(module, method.Name);
                        methodName = DemangleAnonymousMethod(methodName);

                        methodName = $"{module}.{methodName}";

                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                methodName = ex.Message;
                _ = ex;
            }

            return methodName;
        }

        private static bool IsSystemModuleName(string moduleName)
        {
            return !moduleName.IsNullOrWhiteSpace()
                &&
                (
                    moduleName.StartsWith("System.", StringComparison.Ordinal)
                    || moduleName.StartsWith("Microsoft.", StringComparison.Ordinal)
                    || moduleName.StartsWith("Terranova.CrossPlatform.Core.Diagnostics.", StringComparison.Ordinal)
                );
        }

        /// <summary>
        /// Clean up function and module names produced from `async` state machine calls.
        /// </summary>
        /// <para>
        /// When the Microsoft cs.exe compiler compiles some modern C# features,
        /// such as async/await calls, it can create synthetic function names that
        /// do not match the function names in the original source code. Here we
        /// reverse some of these transformations, so that the function and module
        /// names that appears in the Sentry UI will match the function and module
        /// names in the original source-code.
        /// </para>
        private static (string, string) DemangleAsyncMethodName(string module, string method)
        {
            if (!module.IsNullOrWhiteSpace() && method == "MoveNext")
            {
                // Search for the function name in angle brackets followed by d__<digits>.
                var mangled = @"^(.*)\+<(\w*)>d__\d*$";
                var match = Regex.Match(module, mangled);

                if (match.Success && match.Groups.Count == 3)
                {
                    module = match.Groups[1].Value;
                    method = match.Groups[2].Value;
                }
            }

            return (module, method);
        }

        /// <summary>
        /// Clean up function names for anonymous lambda calls.
        /// </summary>
        private static string DemangleAnonymousMethod(string method)
        {
            if (!method.IsNullOrWhiteSpace())
            {
                // Search for the function name in angle brackets followed by b__<digits/letters>.
                var mangled = @"^<(\w*)>b__\w+$";
                var match = Regex.Match(method, mangled);
                if (match.Success && match.Groups.Count == 2)
                {
                    method = match.Groups[1].Value + " { <lambda> }";
                }
            }

            return method;
        }

        public virtual string WriteEntry(ITrnLogEntry entry)
        {
            return WriteEntryCore(entry);
        }

        protected virtual string WriteEntryCore(ITrnLogEntry entry)
        {
            if (entry?.Res == TrnLogEntryResult.Fail && !Trace.Switch.Level.HasFlag(SourceLevels.Error))
            {
                return null;
            }

            if (!(entry?.Res == TrnLogEntryResult.Fail) && !Trace.Switch.Level.HasFlag(SourceLevels.Information))
            {
                return null;
            }

            string message;
            try
            {
                var container = new { ITrnLogEntry = entry };
                string logLine = container.SerializeAsJson(TrnJsonSettings.Default.With(x => x.NullValueHandling(NullValueHandling.Ignore)));

                if (entry.Res == TrnLogEntryResult.Fail)
                    message = WriteError(b => b.SetException(logLine));
                else
                    message = WriteInfo(b => b.Add(logLine));
            }
            catch (Exception ex)
            {
                message = $"Even logging fails with {ex.Message} - {ex.StackTrace}";
            }

            return message;
        }

        public virtual string WriteTrace(Exception ex)
        {
            return WriteCore(SourceLevels.Verbose, ex, b => { });
        }

        public virtual string WriteTrace(Exception ex, params string[] tags)
        {
            return WriteCore(SourceLevels.Verbose, ex, b => b.AddTags(tags));
        }

        public virtual string WriteTrace(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Verbose, ex, build);
        }

        public virtual string WriteTrace(string message, params string[] tags)
        {
            return WriteCore(SourceLevels.Verbose, b => b.Add(message).AddTags(tags));
        }

        public virtual string WriteTrace(Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Verbose, build);
        }

        public IDisposable WriteTraceMethodExecution(Action<ITrnLogMessageBuilder> build)
        {
            var callingMethod = GetCallingMethodName();

            WriteCore(SourceLevels.Verbose, b =>
            {
                b.Add($"Start: {callingMethod}");
                build?.Invoke(b);
            });

            return new TrnDisposableAction(() =>
            {
                WriteCore(SourceLevels.Verbose, b =>
                {
                    b.Add($"End: {callingMethod}");
                    build?.Invoke(b);
                });
            }, callingMethod);
        }

        public virtual string WriteDebug(Exception ex)
        {
            return WriteCore(SourceLevels.Verbose, ex, b => { });
        }

        public virtual string WriteDebug(Exception ex, params string[] tags)
        {
            return WriteCore(SourceLevels.Verbose, ex, b => b.AddTags(tags));
        }

        public virtual string WriteDebug(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Verbose, ex, build);
        }

        public virtual string WriteDebug(string message, params string[] tags)
        {
            return WriteCore(SourceLevels.Verbose, b => b.Add(message).AddTags(tags));
        }

        public virtual string WriteDebug(Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Verbose, build);
        }

        public virtual string WriteWarning(Exception ex)
        {
            return WriteCore(SourceLevels.Warning, ex, b => { });
        }

        public virtual string WriteWarning(Exception ex, params string[] tags)
        {
            return WriteCore(SourceLevels.Warning, ex, b => b.AddTags(tags));
        }

        public virtual string WriteWarning(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Warning, ex, build);
        }

        public virtual string WriteWarning(string message, params string[] tags)
        {
            return WriteCore(SourceLevels.Warning, b => b.Add(message).AddTags(tags));
        }

        public virtual string WriteWarning(Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Warning, build);
        }

        public virtual string WriteInfo(Exception ex)
        {
            return WriteCore(SourceLevels.Information, ex, b => { });
        }

        public virtual string WriteInfo(Exception ex, params string[] tags)
        {
            return WriteCore(SourceLevels.Information, ex, b => b.AddTags(tags));
        }

        public virtual string WriteInfo(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Information, ex, build);
        }

        public virtual string WriteInfo(string message, params string[] tags)
        {
            return WriteCore(SourceLevels.Information, b => b.Add(message).AddTags(tags));
        }

        public virtual string WriteInfo(Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Information, build);
        }

        public virtual string WriteError(Exception ex)
        {
            return WriteCore(SourceLevels.Error, ex, b => { });
        }

        public virtual string WriteError(Exception ex, string additionalInformations, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, ex, b => b
                                .SetException(ex, additionalInformations)
                                .AddTags(tags));
        }

        public virtual string WriteError(Exception ex, string additionalInformations, IEnumerable<string> tags)
        {
            return WriteCore(SourceLevels.Error, ex, b => b.SetException(ex, additionalInformations).AddTags(tags));
        }

        public virtual string WriteError(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Error, ex, build);
        }

        public virtual string WriteError(string message, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b => b.Add(message).AddTags(tags));
        }

        public virtual string WriteError(Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Error, build);
        }

        public virtual string WriteDbError<T>(Exception ex, TrnDataOperation operation, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b =>
            {
                b.SetException(ex, operation.ToString(), null, null, default(T), tags);
            });
        }

        public virtual string WriteDbError<T>(Exception ex, TrnDataOperation operation, T entity, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b =>
            {
                b.SetException(ex, operation.ToString(), null, null, default(T), tags);
            });
        }

        public virtual string WriteDbError(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b =>
            {
                b.SetException(ex, operation.ToString(), qb?.LastQuery, qb?.LastParameters, default(string), tags);
            });
        }

        public virtual string WriteDbError<T>(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b =>
            {
                b.SetException(ex, operation.ToString(), qb?.LastQuery, qb?.LastParameters, default(T), tags);
            });
        }

        public virtual string WriteDbError<T>(Exception ex, TrnDataOperation operation, ITrnQueryBuilder qb, T entity, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, b =>
            {
                b.SetException(ex, operation.ToString(), qb?.LastQuery, qb?.LastParameters, entity, tags);
            });
        }

        public virtual string WriteDbError<T>(Exception ex, string operation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity, params string[] tags)
        {
            return WriteCore(SourceLevels.Error, ex, b => b.SetException(ex, operation, lastQuery, lastParameters, entity, tags));
        }

        public virtual string WriteDbError(Exception ex)
        {
            return WriteCore(SourceLevels.Error, ex, b => { });
        }

        public virtual string WriteDbError<T>(Exception ex)
        {
            return WriteCore(SourceLevels.Error, ex, b => b.SetException(ex, null, null, null, default(T), null));
        }

        public virtual string WriteDbError(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Error, ex, build);
        }

        public virtual string WriteDbError<T>(Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(SourceLevels.Error, ex, b =>
            {
                b.SetException(ex, null, null, null, default(T), null);
                build?.Invoke(b);
            });
        }

        protected virtual string WriteCore(SourceLevels sourceLevels, Exception ex, Action<ITrnLogMessageBuilder> build)
        {
            return WriteCore(sourceLevels, b =>
            {
                b.SetException(ex);
                build?.Invoke(b);
            });
        }

        protected virtual string WriteCore(SourceLevels sourceLevels, Action<ITrnLogMessageBuilder> build)
        {
            if (Trace.Switch.Level.HasFlag(sourceLevels))
            {
                string message;
                try
                {
                    var builder = CreateMessageBuilder();
                    builder.CallingMethodName = GetCallingMethodName();

                    build?.Invoke(builder);

                    message = builder.ToString();

                    TraceEventType eventType = sourceLevels.ToTraceEventType();
                    Trace.TraceEvent(eventType, (int)eventType, message);
                }
                catch (Exception ex)
                {
                    message = $"Even logging fails with {ex.Message} - {ex.StackTrace}";
                }

                return message;
            }

            return null;
        }

        public virtual string ComposeTags(IEnumerable<string> tags)
        {
            return CreateMessageBuilder().ComposeTags(tags);
        }

        protected virtual void AddTagsToActivityIfNeeded(IEnumerable<string> tags, ITrnActivity activity)
        {
            if (tags?.Count() > 0 && activity is not null)
            {
                var activityTags = activity.Tags.Select(x => x.Key).ToList();

                tags.Each(t =>
                {
                    activity.SetTag(t, t);
                });
            }
        }

        protected virtual void AddBaggageToActivityIfNeeded(IEnumerable<string> tags, ITrnActivity activity)
        {
            if (tags?.Count() > 0 && activity is not null)
            {
                var activityBaggage = activity.Baggage.Select(x => x.Key).ToList();

                tags.Each(t =>
                {
                    if (!activityBaggage.Contains(t))
                    {
                        activity.AddBaggage(t, t);
                    }
                });
            }
        }

        public virtual string GetExceptionDetailsMessage(Exception ex)
        {
            return CreateMessageBuilder().GetExceptionDetailsMessage(ex);
        }

        public virtual string GetBaseAndExceptionMessage(Exception ex)
        {
            return CreateMessageBuilder().GetBaseAndExceptionMessage(ex);
        }

        public virtual string NormalizeNewLineCharacters(string message)
        {
            return CreateMessageBuilder().NormalizeNewLineCharacters(message);
        }

        public virtual string NormalizeDateTime(DateTime value)
        {
            return CreateMessageBuilder().NormalizeDateTime(value);
        }
    }
}