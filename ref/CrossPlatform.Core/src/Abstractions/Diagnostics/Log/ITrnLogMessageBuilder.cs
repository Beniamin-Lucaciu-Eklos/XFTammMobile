using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnLogMessageBuilder : ITrnDIDependent<ITrnResourcesService>
    {
        ITrnLogMessageBuilder Add(string message);

        ITrnLogMessageBuilder Add<T>(string description, T value);

        ITrnLogMessageBuilder Add<T>(T value);

        ITrnLogMessageBuilder AddFormat(string format, params object[] args);

        ITrnLogMessageBuilder AddIf(Func<string> description, object value);

        ITrnLogMessageBuilder AddIf(object value);

        ITrnLogMessageBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value);

        ITrnLogMessageBuilder AddIf<T>(bool condition, Func<string> description, Func<T> value, Func<string> elseDescription, Func<T> elseValue);

        ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value);

        ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value, Action<ITrnLogMessageBuilder> elseValue);

        ITrnLogMessageBuilder AddIf<T>(bool condition, Func<T> value, Func<T> elseValue);

        ITrnLogMessageBuilder AddIf<T>(Func<string> description, T value, Func<T> elseValue);

        ITrnLogMessageBuilder AddIf<T>(T value, Func<T> elseValue);

        ITrnLogMessageBuilder AddIfLazyValueCreated<T>(Lazy<T> value);

        ITrnLogMessageBuilder AddLine();

        ITrnLogMessageBuilder AddTag(string tag);
        ITrnLogMessageBuilder AddTags(IEnumerable<string> tags);

        ITrnLogMessageBuilder AddBaggage(string baggage);
        ITrnLogMessageBuilder AddBaggages(IEnumerable<string> baggages);

        string AdditionalInformations { get; }

        string AdditionalInformationsMaskKey { get; }

        string CallingMethodName { get; set; }

        string DetailsMessage { get; }

        string DetailsMessageMaskKey { get; }

        string ErrorCode { get; }

        string ErrorCodeLocalizedResource { get; }

        Exception Exception { get; }

        IReadOnlyList<TrnPropertyKvp> Properties { get; }

        IReadOnlyList<string> Tags { get; }

        string GetDataOperationErrorMessage<T>(TrnDataOperation operation, T entity);

        string ComposeDataOperation(string dataOperation, ITrnQueryBuilder queryBuilder);
        string ComposeDataOperation(TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder);
        string ComposeDataOperation<T>(string dataOperation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity);
        string ComposeDataOperation<T>(TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder, T entity);
        string ComposeProperties(CultureInfo culture, params TrnPropertyKvp[] properties);
        string ComposeTags(IEnumerable<string> tags);

        string FormatAdditionalInformations(string additionalInformations, CultureInfo culture);
        string FormatWithDetailsMessageMask(string detailsMessage, CultureInfo culture);
        string FormatUnmappedValueMessage(string fromValue, string typeFrom, string typeTo, CultureInfo culture);

        string GetBaseAndExceptionMessage(Exception ex);
        string GetExceptionDetailsMessage(Exception ex);

        string NormalizeDateTime(DateTime value);

        string NormalizeNewLineCharacters(string message);

        ITrnLogMessageBuilder SetException(Exception ex, string additionalInformations = null);
        ITrnLogMessageBuilder SetException(string message);
        ITrnLogMessageBuilder SetException(string errorCode, string additionalInformations, CultureInfo culture, Exception innerException, params TrnPropertyKvp[] properties);
        ITrnLogMessageBuilder SetException<T>(Exception ex, string dataOperation, string lastQuery, List<TrnQueryParameter> lastParameters, T entity, IEnumerable<string> tags);
        ITrnLogMessageBuilder SetException<T>(Exception ex, TrnDataOperation dataOperation, ITrnQueryBuilder queryBuilder, T entity, IEnumerable<string> tags);
    }
}
