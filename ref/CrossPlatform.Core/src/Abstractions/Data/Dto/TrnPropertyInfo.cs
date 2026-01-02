using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    [DataContract]
    public class TrnPropertyInfo
    {
        private string _name;

        public TrnPropertyInfo()
            : this(null, null, null, null, null, null)
        {
        }

        public TrnPropertyInfo(string pathName)
            : this(pathName, null, null, null, null, null)
        {
        }

        public TrnPropertyInfo(string pathName, string text)
            : this(pathName, text, null, null, null, null)
        {
        }
        public TrnPropertyInfo(string pathName, string text, string textFormat)
            : this(pathName, text, textFormat, null, null, null)
        {
        }

        internal TrnPropertyInfo(Type type)
            : this(null, null, null, null, null, type)
        {
        }

        internal TrnPropertyInfo(string pathName, Type type)
            : this(pathName, null, null, pathName, null, type)
        {
        }

        protected TrnPropertyInfo(string pathName, string text, string textFormat, string uniqueName, IEnumerable<string> namesInUse, Type type)
        {
            Initialize(pathName, text, textFormat, uniqueName, namesInUse, type);
        }

        protected void Initialize(string pathName, string text, string textFormat, string uniqueName, IEnumerable<string> namesInUse, Type type)
        {
            ChangePathName(pathName, uniqueName, namesInUse);
            ChangeText(text, textFormat);
            ChangeType(type);
        }

        internal void ChangePathName(string pathName)
        {
            ChangePathName(pathName, null, null);
        }

        internal void ChangePathName(string pathName, string desiredName, IEnumerable<string> namesInUse)
        {
            if (!PathName.SafeEqualsIgnoreCase(pathName))
            {
                PathName = pathName;
                PathNameElements = PathName.SafeSplit(TrnSeparators.PropertyPathSeparator) ?? new string[] { null };
            }

            _name = desiredName ?? PathNameElements?.Last();
            UniqueName = BuildUniqueName(PathName, namesInUse);
        }

        internal void ChangeText(string text, string textFormat)
        {
            Text = text;
            TypeFormat = textFormat;
        }

        internal void ChangeType(Type type)
        {
            Type = type;
            TypeCode = type is not null ? Type.GetTypeCode(type) : TypeCode.Empty;
        }

        private string BuildUniqueName(string pathName, IEnumerable<string> namesInUse)
        {
            string uniqueName = pathName.SafeSplit(TrnSeparators.PropertyPathSeparator)
                                        .SafeJoin(TrnSeparators.ClassPropertyPathSeparator);

            if (namesInUse is not null && namesInUse.Any(x => x.SafeEqualsIgnoreCase(uniqueName)))
            {
                uniqueName = $"{uniqueName}{TrnSeparators.ClassPropertyPathSeparator}{Guid.NewGuid().ToString("N")}";
            }

            return uniqueName;
        }

        public TrnPropertyInfo Clone()
        {
            var cloned = new TrnPropertyInfo()
            {
                PathName = PathName,
                PathNameElements = PathNameElements,
                Type = Type,
                TypeCode = TypeCode,
                UniqueName = UniqueName,
                _name = _name,
                Text = Text,
                TypeFormat = TypeFormat
            };

            return cloned;
        }

        [DebuggerStepThrough]
        public static implicit operator TrnPropertyInfo(string property)
        {
            if (property.IsNullOrWhiteSpace())
                return null;

            var pi = new TrnPropertyInfo(property);
            return pi;
        }

        public string PathName { get; private set; }

        public IEnumerable<string> PathNameElements { get; private set; }

        public string UniqueName { get; protected set; }

        /// <summary>
        /// Property name
        /// </summary>
        [DataMember]
        public string Name
        {
            get { return _name; }
            set
            {
                if (!_name.SafeEqualsIgnoreCase(value))
                    Initialize(value, Text, TypeFormat, UniqueName, null, Type);
            }
        }

        /// <summary>
        /// Property label, default is null
        /// </summary>
        [DataMember]
        public string Text { get; set; }

        public string TypeFormat { get; set; }

        public string GetFormattedValue(object value, CultureInfo ci)
        {
            string formattedValue;

            try
            {
                if (value.IsNullOrWhiteSpace())
                {
                    formattedValue = null;
                }
                else if (value is string text)
                {
                    formattedValue = text;
                }
                else if (!TypeFormat.IsNullOrWhiteSpace())
                {
                    formattedValue = string.Format(ci, TypeFormat, value);
                }
                else
                {
                    formattedValue = string.Format(ci, "{0}", value);
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                formattedValue = string.Format(ci, "{0}", value);
            }

            return formattedValue;
        }

        public Type Type { get; private set; }

        public TypeCode TypeCode { get; private set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(PathName), PathName)
                .Add(nameof(UniqueName), UniqueName)
                .Add(nameof(Name), Name)
                .Add(nameof(Text), Text)
                .Add(nameof(TypeFormat), TypeFormat)
                .Add(nameof(Type), Type?.Name);
        }
    }

    public static class TrnPropertyInfoExtensions
    {
        public static IEnumerable<TrnPropertyInfo> ToPropertyInfoMany(this IEnumerable<string> propertyNames)
        {
            return new List<TrnPropertyInfo>
            (
                propertyNames.Select(x => (TrnPropertyInfo)x)
            );
        }
    }
}