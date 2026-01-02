using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Security;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnModelKeyArrayFilter<T> : TrnFilter<List<T>> where T : ITrnModelKey, new()
    {
        public TrnModelKeyArrayFilter(T key, ITrnTextEncryptor encryptor)
            : this(new string[] { key?.GetId(encryptor) }, encryptor)
        {
        }

        public TrnModelKeyArrayFilter(IEnumerable<T> key, ITrnTextEncryptor encryptor)
            : this(key?.Select(x => x.GetId(encryptor)), encryptor)
        {
        }

        public TrnModelKeyArrayFilter(string id, ITrnTextEncryptor encryptor)
            : this(new string[] { id }, encryptor)
        {
        }

        public TrnModelKeyArrayFilter(TrnStringFilter filterId, ITrnTextEncryptor encryptor)
            : this(new string[] { filterId?.Value }, encryptor)
        {
        }

        public TrnModelKeyArrayFilter(TrnStringArrayFilter idItems, ITrnTextEncryptor encryptor)
            : this(idItems?.Value, encryptor)
        {
        }

        public TrnModelKeyArrayFilter(IEnumerable<string> idItems, ITrnTextEncryptor encryptor)
        {
            Initialize(idItems, encryptor);
        }

        private void Initialize(IEnumerable<string> idItems, ITrnTextEncryptor encryptor)
        {
            Mode = TrnFilterMode.Equal;
            Value = new List<T>();

            if (idItems is null)
                return;

            idItems = idItems.Where(x => !x.IsNullOrEmpty());

            if (idItems.Count() == 0)
                return;

            foreach (var id in idItems)
            {
                Value.Add(TrnModelKey.FromId<T>(id, encryptor));
            }
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
        };

        public override bool IsValid => (Value?.Count > 0) && (Value?.All(x => x.IsValid()) ?? false);
    }

    internal class DbModelKeyArrayFilter<T> : TrnFilter<List<List<ITrnFilter>>> where T : ITrnModelKey, new()
    {
        private delegate ITrnFilter BuildFilter(T key);

        public DbModelKeyArrayFilter(ITrnTextEncryptor encryptor, T key, params string[] tableNames)
            : this(new TrnModelKeyArrayFilter<T>(key.GetId(encryptor), encryptor), tableNames)
        {
        }

        public DbModelKeyArrayFilter(TrnModelKeyArrayFilter<T> key, params string[] tableNames)
        {
            Initialize(key, tableNames);
        }

        private void Initialize(TrnModelKeyArrayFilter<T> key, params string[] tableNames)
        {
            Mode = TrnFilterMode.Equal;
            Value = new List<List<ITrnFilter>>();

            if (key is null)
                return;

            var properties = TrnModelKey.GetProperties<T>();

            if (tableNames?.Any(x => x.IsNullOrWhiteSpace()) ?? false)
                throw new ArgumentException("Table Names");

            if (tableNames is not null && tableNames.Count() > 0 && tableNames.Count() != 1 && tableNames.Count() != properties.Count)
                throw new ArgumentException("Table Names Count differs from filter properties count");

            List<string> normalizedTableNames;

            if (tableNames is not null && tableNames.Count() > 0)
            {
                if (tableNames.Count() == 1)
                    normalizedTableNames = new List<string>(Enumerable.Repeat(tableNames.First(), properties.Count));
                else
                    normalizedTableNames = new List<string>(tableNames);
            }
            else
                normalizedTableNames = new List<string>(Enumerable.Repeat(string.Empty, properties.Count));

            var builders = GetFilterBuilders(properties, normalizedTableNames);

            foreach (var model in key.Value)
            {
                var filters = new List<ITrnFilter>();

                builders.ForEach(x =>
                {
                    var filter = x(model);
                    if (filter.IsApplicable())
                        filters.Add(x(model));
                });

                Value.Add(filters);
            }
        }

        private List<BuildFilter> GetFilterBuilders(List<PropertyInfo> properties, List<string> tableNames)
        {
            var filters = new List<BuildFilter>();

            for (int i = 0; i < properties.Count; i++)
            {
                filters.Add(GetFilterBuilder(properties[i], tableNames.ElementAt(i)));
            }

            return filters;
        }

        private BuildFilter GetFilterBuilder(PropertyInfo pi, string tableName)
        {
            BuildFilter builder;

            Func<ITrnFilter, ITrnFilter> touchFilter = filter =>
            {
                filter.Text = !tableName.IsNullOrEmpty() ? $"{tableName}.{pi.Name}" : pi.Name;
                return filter;
            };

            if (pi.PropertyType.IsEnum)
            {
                Type[] typeArguments = { pi.PropertyType };
                Type typeConstructedEnumFilter = typeof(TrnEnumFilter<>).MakeGenericType(typeArguments);
                builder = key => touchFilter((ITrnFilter)Activator.CreateInstance(typeConstructedEnumFilter, pi.GetValue(key)));
            }
            else
            {
                TypeCode tc = Type.GetTypeCode(pi.PropertyType);

                switch (tc)
                {
                    case TypeCode.Char:
                        builder = key => touchFilter(new TrnStringFilter(pi.GetValue(key).ToString()));
                        break;

                    case TypeCode.SByte:
                    case TypeCode.Byte:
                    case TypeCode.Int16:
                    case TypeCode.UInt16:
                    case TypeCode.Int32:
                    case TypeCode.UInt32:
                        builder = key => touchFilter(new TrnIntFilter((int?)pi.GetValue(key)));
                        break;

                    case TypeCode.Int64:
                    case TypeCode.UInt64:
                        builder = key => touchFilter(new TrnLongFilter((long?)pi.GetValue(key)));
                        break;

                    case TypeCode.Single:
                    case TypeCode.Double:
                    case TypeCode.Decimal:
                        builder = key => touchFilter(new TrnFloatFilter((float?)pi.GetValue(key)));
                        break;

                    case TypeCode.DateTime:
                        builder = key => touchFilter(new TrnDateTimeFilter((DateTime?)pi.GetValue(key), pi.GetStringDateMode()));
                        break;

                    case TypeCode.String:
                        builder = key => touchFilter(new TrnStringFilter((string)pi.GetValue(key)));
                        break;

                    case TypeCode.Boolean:
                    default:
                        builder = key => touchFilter(new TrnStringFilter(pi.GetValue(key)?.ToString()));
                        break;
                }
            }

            return builder;
        }

        public override void Validate(TrnFilterMode allowedAndDefaultMode)
        {
            //nothing to do here
        }

        public override void Validate(IEnumerable<TrnFilterMode> allowedModes, TrnFilterMode defaultMode)
        {
            //nothing to do here
        }

        public override IEnumerable<TrnFilterMode> SupportedModes =>
        new TrnFilterMode[]
        {
            TrnFilterMode.Equal,
        };

        public override bool IsValid => (Value?.Count > 0) && (Value?.All(x => x.All(y => y.IsValid)) ?? false);
    }
}