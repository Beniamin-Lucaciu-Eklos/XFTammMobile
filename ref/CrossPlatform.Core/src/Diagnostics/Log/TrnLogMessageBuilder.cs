using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnLogMessageBuilder : TrnStringBuilder, ITrnLogMessageBuilder
    {
        private Lazy<ITrnResourcesService> _resources;

        private readonly Lazy<List<string>> _tags = new Lazy<List<string>>(() => new List<string>());

        private readonly Lazy<List<string>> _baggage = new Lazy<List<string>>(() => new List<string>());

        private readonly Lazy<List<TrnPropertyKvp>> _properties = new Lazy<List<TrnPropertyKvp>>(() => new List<TrnPropertyKvp>());

        public TrnLogMessageBuilder()
        {
            DetailsMessageMaskKey = DefaultDetailsMessageMaskKey;
            AdditionalInformationsMaskKey = DefaultAdditionalInformationsMaskKey;
            UnmappedValueMaskKey = DefaultUnmappedValueMaskKey;
        }

        public void Use(Lazy<ITrnResourcesService> dependency)
        {
            _resources = dependency;
        }

        public void Use(ITrnResourcesService dependency)
        {
            _resources = new Lazy<ITrnResourcesService>(() => dependency);
        }

        public virtual ITrnLogMessageBuilder Add(string message)
        {
            base.Add(message);
            return this;
        }

        public new virtual ITrnLogMessageBuilder Add<T>(string description, T value)
        {
            base.Add<T>(description, value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder Add<T>(T value)
        {
            base.Add<T>(value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddFormat(string format, params object[] args)
        {
            base.AddFormat(format, args);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf(Func<string> description, object value)
        {
            base.AddIf(description, value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf(object value)
        {
            base.AddIf(value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value)
        {
            base.AddIf(condition, description, value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value, Func<string> elseDescription, Func<T> elseValue)
        {
            base.AddIf<T>(condition, description, value, elseDescription, elseValue);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value)
        {
            base.AddIf<T>(condition, value);
            return this;
        }

        public virtual ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value, Action<ITrnLogMessageBuilder> elseValue)
        {
            SafeInvoke(b =>
            {
                if (condition)
                    AddCore(null, value());
                else
                {
                    elseValue(this);
                }
            });

            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value, Func<T> elseValue)
        {
            base.AddIf<T>(condition, value, elseValue);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(Func<string> description, T value, Func<T> elseValue)
        {
            base.AddIf<T>(description, value, elseValue);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIf<T>(T value, Func<T> elseValue)
        {
            base.AddIf<T>(value, elseValue);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddIfLazyValueCreated<T>(Lazy<T> value)
        {
            base.AddIfLazyValueCreated<T>(value);
            return this;
        }

        public new virtual ITrnLogMessageBuilder AddLine()
        {
            base.AddLine();
            return this;
        }

        public virtual ITrnLogMessageBuilder AddTag(string tag)
        {
            return AddTagIfNeeded(tag);
        }

        public virtual ITrnLogMessageBuilder AddTags(IEnumerable<string> tags)
        {
            tags?.Each(td => AddTagIfNeeded(td));
            return this;
        }

        protected virtual ITrnLogMessageBuilder AddTagIfNeeded(string tag)
        {
            tag.IfNotNullOrWhiteSpace(t => _tags.Value.Add(tag));
            return this;
        }

        public virtual ITrnLogMessageBuilder AddBaggage(string baggage)
        {
            return AddBaggageIfNeeded(baggage);
        }

        public virtual ITrnLogMessageBuilder AddBaggages(IEnumerable<string> baggages)
        {
            baggages?.Each(td => AddBaggageIfNeeded(td));
            return this;
        }

        protected virtual ITrnLogMessageBuilder AddBaggageIfNeeded(string baggage)
        {
            baggage.IfNotNullOrWhiteSpace(t => _baggage.Value.Add(baggage));
            return this;
        }

        public virtual ITrnLogMessageBuilder SetException(string message)
        {
            return SetException(new TrnCriticalException(message));
        }

        public virtual ITrnLogMessageBuilder SetException(string errorCode, string additionalInformations, CultureInfo culture, Exception innerException, params TrnPropertyKvp[] properties)
        {
            ErrorCode = errorCode.IfNullOrWhiteSpace(() => TrnErrorCode.CriticalServerError);

            try
            {
                ErrorCodeLocalizedResource = TrnErrorCode.GetLocalizedResource(ErrorCode, culture, _resources.Value);

                if (innerException is not null)
                {
                    string innerMessage = GetBaseAndExceptionMessage(innerException);

                    if (!additionalInformations.IsNullOrWhiteSpace())
                        additionalInformations = $"{innerMessage} - {additionalInformations}";
                    else
                        additionalInformations = innerMessage;
                }

                AdditionalInformations = FormatAdditionalInformations(additionalInformations, culture);

                switch (ErrorCode)
                {
                    case TrnErrorCode.MissingParameter:
                    case TrnErrorCode.WrongParameter:
                    case TrnErrorCode.Unauthorized:
                    case TrnErrorCode.UnauthorizedResource:
                    case TrnErrorCode.InvalidLicense:
                    case TrnErrorCode.ResourceNotFound:
                    case TrnErrorCode.InvalidOperation:

                    case TrnErrorCode.CriticalError:
                    case TrnErrorCode.CriticalServerError:
                    case TrnErrorCode.CriticalClientError:
                    case TrnErrorCode.CanceledOperation:
                    case TrnErrorCode.InvalidKey:
                    case TrnErrorCode.DuplicateKey:
                    case TrnErrorCode.InvalidConfiguration:
                    case TrnErrorCode.HostNotFound:
                    case TrnErrorCode.UnmappedValue:
                        DetailsMessage = ComposeProperties(culture, properties);
                        break;

                    default:
                        DetailsMessage = null;
                        break;
                }
            }
            catch (Exception exWithProbableSensitiveData)
            {
                _ = exWithProbableSensitiveData;
                DetailsMessage = $"ErrorCode: {ErrorCode} - Exception while logging";
            }

            Exception = new TrnCriticalException(ErrorCode, _resources.Value, AdditionalInformations, DetailsMessage, innerException);

            return this;
        }

        public virtual ITrnLogMessageBuilder SetException(Exception ex, string additionalInformations = null)
        {
            Exception = ex;
            AdditionalInformations = FormatAdditionalInformations(additionalInformations, CultureInfo.CurrentCulture);
            return this;
        }

        public virtual ITrnLogMessageBuilder SetException<T>(Exception ex, TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder, T entity, IEnumerable<string> tags)
        {
            return SetException(ex, dataOperation.ToString(), queryBuilder.LastQuery, queryBuilder.LastParameters, entity, tags);
        }

        public virtual ITrnLogMessageBuilder SetException<T>(Exception ex, string dataOperation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity, IEnumerable<string> tags)
        {
            Exception = ex;

            try
            {
                string dataOperationDescription = ComposeDataOperation(dataOperation, lastQuery, lastParameters, entity);

                string fullEntityDescription = $"{typeof(T).FullName}:{entity?.TrySerializeAsJsonForLog()}";

                base.Add($"Db Error executing {dataOperation.IfNullOrWhiteSpace(() => "query")} on {fullEntityDescription}").AddLine();

                if (!lastQuery.IsNullOrEmpty())
                {
                    base.Add(lastQuery).AddLine();
                }

                if (lastParameters?.Count > 0)
                {
                    base.Add("LastParameters:").AddLine();
                    string lastParametersJson = lastParameters.TrySerializeAsJsonForLog();
                    base.Add(lastParametersJson).AddLine();
                }

                AddTags(tags);
            }
            catch (Exception exInner)
            {
                AdditionalInformations = FormatAdditionalInformations($"{dataOperation}{Environment.NewLine}{lastQuery}", CultureInfo.CurrentCulture);

                base.Add(AdditionalInformations);

                base.Add(GetExceptionDetailsMessage(exInner));
            }

            return this;
        }

        public virtual string GetBaseAndExceptionMessage(Exception ex)
        {
            StringBuilder sbMessage = new StringBuilder();
            try
            {
                if (ex is not null)
                {
                    if (ex.InnerException is not null)
                    {
                        sbMessage.AppendLine(ex.Message);
                        sbMessage.Append(ex.GetBaseException().Message);
                    }
                    else
                        sbMessage.Append(ex.Message);
                }
                else
                    sbMessage.Append("No exception");
            }
            catch (Exception exFatal)
            {
                sbMessage.Append($"{exFatal.Message}{Environment.NewLine}while logging: {ex?.Message}");
            }

            string message = NormalizeNewLineCharacters(sbMessage.ToString());
            return message;
        }

        public virtual string GetExceptionDetailsMessage(Exception ex)
        {
            StringBuilder sbMessage = new StringBuilder();
            try
            {
                if (ex is not null)
                {
                    Action<Exception> appendException = new Action<Exception>(exception =>
                    {
                        sbMessage.Append(exception.GetType().FullName).AppendLine(":");
                        sbMessage.AppendLine(exception.Message);

                        var exTrn = exception as TrnException;
                        if (exTrn is not null)
                        {
                            sbMessage.AppendLine($"({exTrn.ErrorCode}) {exTrn.DetailsMessage}");
                        }

                        sbMessage.AppendLine(exception.StackTrace);
                    });

                    Action<Exception> appendExceptionAndInner = new Action<Exception>(exception =>
                    {
                        appendException(exception);
                        if (exception.InnerException is not null)
                        {
                            sbMessage.AppendLine("Base Exception:");
                            appendException(exception.GetBaseException());
                        }
                    });

                    if (ex is AggregateException exAggregation)
                    {
                        foreach (var exception in exAggregation.Flatten().InnerExceptions)
                        {
                            appendExceptionAndInner(exception);
                        }
                    }
                    else if (ex is ReflectionTypeLoadException exTypeLoad)
                    {
                        exTypeLoad.LoaderExceptions.Each(_ => appendExceptionAndInner(_));
                    }
                    else
                    {
                        appendExceptionAndInner(ex);
                    }
                }
                else
                    sbMessage.AppendLine("No exception to log");
            }
            catch (Exception exFatal)
            {
                sbMessage.Append($"{exFatal.Message}{Environment.NewLine}while logging: {ex?.Message}");
            }

            string message = sbMessage.ToString();
            return message;
        }

        public virtual string ComposeProperties(CultureInfo culture, params TrnPropertyKvp[] properties)
        {
            if (properties?.Count() > 0)
            {
                var detailsMessage = FormatWithDetailsMessageMask(properties.SafeJoin(TrnSeparators.PropertiesSeparator), culture);
                return detailsMessage;
            }

            return null;
        }

        public virtual string ComposeTags(IEnumerable<string> tags)
        {
            if (tags?.Count() > 0)
            {
                var normalizedTags = tags.Where(x => !x.IsNullOrWhiteSpace())
                                         .Select(x => $"{TrnSeparators.LogTagPrefix}{x}")
                                         .ToList();

                if (normalizedTags.Count > 0)
                {
                    return $"{TrnSeparators.LogBlockPrefix}{normalizedTags.SafeJoin(TrnSeparators.ValuesSeparator)}{TrnSeparators.LogBlockSuffix}";
                }
            }

            return null;
        }

        public virtual string ComposeDataOperation(string dataOperation, ITrnQueryBuilder queryBuilder)
        {
            return ComposeDataOperationCore(dataOperation, queryBuilder?.LastQuery, queryBuilder?.LastParameters, string.Empty);
        }

        public virtual string ComposeDataOperation(TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder)
        {
            return ComposeDataOperationCore(dataOperation.ToString(), queryBuilder?.LastQuery, queryBuilder?.LastParameters, string.Empty);
        }

        public virtual string ComposeDataOperation<T>(TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder, T entity)
        {
            return ComposeDataOperationCore(dataOperation.ToString(), queryBuilder?.LastQuery, queryBuilder?.LastParameters, string.Empty);
        }

        public virtual string ComposeDataOperation<T>(string dataOperation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity)
        {
            return ComposeDataOperationCore(dataOperation, lastQuery, lastParameters, string.Empty);
        }

        protected virtual string ComposeDataOperationCore<T>(string dataOperation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity)
        {
            var sb = new TrnStringBuilder();

            try
            {
                string fullEntityDescription = $"{typeof(T).FullName}:{entity?.TrySerializeAsJsonForLog()}";

                sb.Add($"Data Operation: {dataOperation.IfNullOrWhiteSpace(() => "query")} on {fullEntityDescription}").AddLine();

                if (!lastQuery.IsNullOrEmpty())
                {
                    sb.Add(lastQuery).AddLine();
                }

                if (lastParameters?.Count > 0)
                {
                    sb.Add("LastParameters:").AddLine();
                    string lastParametersJson = lastParameters.TrySerializeAsJsonForLog();
                    sb.Add(lastParametersJson).AddLine();
                }
            }
            catch (Exception exInner)
            {
                sb.Add(GetExceptionDetailsMessage(exInner));
            }

            return sb.ToString();
        }

        public virtual string GetDataOperationErrorMessage<T>(TrnDataOperation operation, T entity)
        {
            Type typeEntity = typeof(T);

            switch (operation)
            {
                case TrnDataOperation.Select:
                    return $"Error on Selecting {typeEntity.Name} ({entity})";

                case TrnDataOperation.Insert:
                    return $"Error on Inserting {typeEntity.Name} ({entity})";

                case TrnDataOperation.Delete:
                    return $"Error on Deleting {typeEntity.Name} ({entity})";

                case TrnDataOperation.Update:
                    return $"Error on Updating {typeEntity.Name} ({entity})";

                default:
                    return $"Error on {typeEntity.Name} ({entity})";
            }
        }

        public virtual string NormalizeDateTime(DateTime value)
        {
            string normalized = value.ToString("yyyy/MM/dd hh:mm:ss", CultureInfo.InvariantCulture);
            return normalized;
        }

        public virtual string NormalizeNewLineCharacters(string message)
        {
            return message;
        }

        public virtual string FormatWithDetailsMessageMask(string detailsMessage, CultureInfo culture)
        {
            string fullDetailsMessage = !detailsMessage.IsNullOrWhiteSpace()
                                            ? string.Format(_resources.Value.GetResource(DetailsMessageMaskKey, culture), detailsMessage)
                                            : null;
            return fullDetailsMessage;
        }

        public virtual string FormatAdditionalInformations(string additionalInformations, CultureInfo culture)
        {
            if (!additionalInformations.IsNullOrWhiteSpace())
            {
                try
                {
                    additionalInformations = string.Format(_resources.Value.GetResource(AdditionalInformationsMaskKey, culture), additionalInformations);
                }
                catch
                {
                    //intentionally empty
                }
            }

            return additionalInformations;
        }

        public virtual string FormatUnmappedValueMessage(string fromValue, string typeFrom, string typeTo, CultureInfo culture)
        {
            string message;

            if (!fromValue.IsNullOrWhiteSpace())
            {
                try
                {
                    message = string.Format(_resources.Value.GetResource(UnmappedValueMaskKey, culture), fromValue, typeFrom, typeTo);
                }
                catch
                {
                    message = $"{fromValue} from {typeFrom} to {typeTo}";
                }
            }
            else
            {
                message = $"from {typeFrom} to {typeTo}";
            }

            return message;
        }

        public virtual string CallingMethodName { get; set; }

        public virtual Exception Exception { get; private set; }

        public virtual string ErrorCode { get; private set; }

        public virtual string ErrorCodeLocalizedResource { get; private set; }

        public virtual string DetailsMessage { get; private set; }

        protected const string DefaultDetailsMessageMaskKey = "DetailsMessageMask";

        public virtual string DetailsMessageMaskKey { get; }

        public virtual string AdditionalInformations { get; private set; }

        protected const string DefaultAdditionalInformationsMaskKey = "AdditionalInformationsMask";

        public virtual string AdditionalInformationsMaskKey { get; }

        protected const string DefaultUnmappedValueMaskKey = "UnmappedValueMask";

        public virtual string UnmappedValueMaskKey { get; }

        public IReadOnlyList<TrnPropertyKvp> Properties => _properties.Value;

        public IReadOnlyList<string> Tags => _tags.Value;

        public IReadOnlyList<string> Baggage => _baggage.Value;

        private string ComposeMessage()
        {
            string composedTags = ComposeTags(Tags);

            List<string> messages = new List<string> { composedTags, AdditionalInformations, base.ToString() };

            string message = string.Join(string.Empty, messages.Select(x => x.IfNotNullOrWhiteSpace(() => $" {x}"))).Trim();

            if (Exception is not null)
            {
                message += Environment.NewLine + GetExceptionDetailsMessage(Exception);
            }

            if (!CallingMethodName.IsNullOrWhiteSpace())
            {
                message = $"{TrnSeparators.LogBlockPrefix}{TrnSeparators.LogMethodPrefix}{CallingMethodName}{TrnSeparators.LogBlockSuffix} {message}";
            }

            message = NormalizeNewLineCharacters(message);

            return message;
        }

        public override string ToString()
        {
            try
            {
                return ComposeMessage();
            }
            catch (Exception ex)
            {
                return $"{base.ToString()}, {GetExceptionDetailsMessage(ex)}";
            }
        }

        public static implicit operator string(TrnLogMessageBuilder sb)
        {
            return sb?.ToString();
        }
    }
}
