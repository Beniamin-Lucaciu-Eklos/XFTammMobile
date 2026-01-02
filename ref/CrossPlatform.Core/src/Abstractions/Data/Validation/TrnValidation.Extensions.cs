using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class TrnValidationExtensions
    {
        public static void WrongParameter(this ITrnValidation validation, bool condition,
                                            Func<ITrnResourcesService> resources,
                                            Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection)
        {
            WrongParameter(validation, condition, resources, null, null, buildKvpCollection);
        }

        public static void WrongParameter(this ITrnValidation _, bool condition,
                                            Func<ITrnResourcesService> resources,
                                            Func<string> additionalInformations, Func<string> detailsMessage,
                                            Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection)
        {
            if (condition)
            {
                var kvpBuilder = new TrnPropertyKvpCollectionBuilder();
                buildKvpCollection?.Invoke(kvpBuilder);
                throw new TrnWrongParameterException(resources?.Invoke(), additionalInformations?.Invoke(), detailsMessage?.Invoke(), kvpBuilder.Values.ToArray());
            }
        }

        public static void MissingParameter<T>(this ITrnValidation validation, T value, Func<ITrnResourcesService> resources = null,
                                                    Action<TrnStringListBuilder> buildPropertyNameCollection = null)
        {
            bool condition = value.IsNullOrWhiteSpace();
            MissingParameter(validation, condition, resources, buildPropertyNameCollection);
        }

        public static void MissingParameter<T>(this ITrnValidation validation, T[] value, Func<ITrnResourcesService> resources = null,
                                                    Action<TrnStringListBuilder> buildPropertyNameCollection = null)
        {
            bool condition = value is null || value.Count() == 0;
            MissingParameter(validation, condition, resources, buildPropertyNameCollection);
        }

        public static void MissingParameter<T>(this ITrnValidation validation, IEnumerable value, Func<ITrnResourcesService> resources = null,
                                                    Action<TrnStringListBuilder> buildPropertyNameCollection = null)
        {
            bool condition = value is null || value.Count() == 0;
            MissingParameter(validation, condition, resources, buildPropertyNameCollection);
        }

        public static void MissingParameter<T>(this ITrnValidation validation, IEnumerable<T> value, Func<ITrnResourcesService> resources = null,
                                                Action<TrnStringListBuilder> buildPropertyNameCollection = null)
        {
            bool condition = value is null || value.Count() == 0;
            MissingParameter(validation, condition, resources, buildPropertyNameCollection);
        }

        public static void MissingParameter(this ITrnValidation validation, bool condition, Func<ITrnResourcesService> resources,
                                                Action<TrnStringListBuilder> buildPropertyNameCollection)
        {
            if (condition)
            {
                var propertyNamesBuilder = new TrnStringListBuilder();
                buildPropertyNameCollection?.Invoke(propertyNamesBuilder);
                throw new TrnMissingParameterException(resources?.Invoke(), propertyNamesBuilder.Values.ToArray());
            }
        }

        public static void InvalidModelKey<T>(this ITrnValidation validation, T value, Func<ITrnResourcesService> resources = null)
            where T : ITrnModelKey
        {
            bool isInvalid = !(value?.IsValid() ?? false);
            if (isInvalid)
                throw new TrnDataInvalidKeyException(resources?.Invoke(), value);
        }

        public static void InvalidKey<T>(this ITrnValidation validation, T value, Func<ITrnResourcesService> resources = null,
                                            Action<TrnStringListBuilder> buildPropertyNameCollection = null)
        {
            bool isInvalid = value.IsNullOrWhiteSpace();
            if (isInvalid)
            {
                var propertyNamesBuilder = new TrnStringListBuilder();
                buildPropertyNameCollection?.Invoke(propertyNamesBuilder);
                throw new TrnDataInvalidKeyException(resources?.Invoke(), propertyNamesBuilder.Values.ToArray());
            }
        }

        public static void NotFound<T>(this ITrnValidation validation, T value, Func<ITrnResourcesService> resources = null,
                                            Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection = null)
        {
            bool condition = value.IsNullOrWhiteSpace();
            NotFound(validation, condition, resources, buildKvpCollection);
        }

        public static void NotFound(this ITrnValidation validation, bool condition, Func<ITrnResourcesService> resources = null,
                                        Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection = null)
        {
            NotFound(validation, condition, resources, null, null, null, buildKvpCollection);
        }

        public static void NotFound<T>(this ITrnValidation validation, T value, Func<ITrnResourcesService> resources,
                                            Func<string> errorCode = null, Func<string> additionalInformations = null,
                                            Func<string> detailsMessage = null, Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection = null)
        {
            bool condition = value.IsNullOrWhiteSpace();
            NotFound(validation, condition, resources, errorCode, additionalInformations, detailsMessage, buildKvpCollection);
        }

        public static void NotFound(this ITrnValidation validation, bool condition, Func<ITrnResourcesService> resources,
                                        Func<string> errorCode = null, Func<string> additionalInformations = null,
                                        Func<string> detailsMessage = null, Action<TrnPropertyKvpCollectionBuilder> buildKvpCollection = null)
        {
            if (condition)
            {
                var kvpBuilder = new TrnPropertyKvpCollectionBuilder();
                buildKvpCollection?.Invoke(kvpBuilder);
                throw new TrnResourceNotFoundException(resources?.Invoke(), errorCode?.Invoke(), additionalInformations?.Invoke(), detailsMessage?.Invoke(),
                                                kvpBuilder.Values.ToArray());
            }
        }
    }
}