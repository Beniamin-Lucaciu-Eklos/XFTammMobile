using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Newtonsoft json serialization settings
    /// </summary>
    public class TrnJsonSettings : ITrnCloneService<TrnJsonSettings>
    {
        private readonly JsonSerializerSettings _nsSettings;
        private string _timeSpanFormatString;

        public TrnJsonSettings()
            : this(true, null)
        {
        }

        internal TrnJsonSettings(bool withTerranovaDefaults = true, DefaultContractResolver resolver = null)
        {
            _nsSettings = new JsonSerializerSettings();

            AssignContractResolver(resolver ?? new DefaultContractResolver());

            if (withTerranovaDefaults)
                AssignTerranovaDefaults();
            else
                AssignNewtonsoftDefaults();
        }

        public TrnJsonSettings Clone()
        {
            var settings = new TrnJsonSettings();
            settings.ContractResolver = ContractResolver;
            settings.DateFormatString = DateFormatString;
            settings.DateTimeZoneHandling = DateTimeZoneHandling;
            settings.Formatting = Formatting;
            settings.IsCamelCase = IsCamelCase;
            settings.IsIgnoreCase = IsIgnoreCase;
            settings.NullValueHandling = NullValueHandling;
            settings.TimeSpanFormatString = TimeSpanFormatString;
            return settings;
        }

        /// <summary>
        /// Default Newtonsoft settings
        /// </summary>
        public static TrnJsonSettings Legacy { get { return new TrnJsonSettings(false); } }

        /// <summary>
        /// Default settings used by Terranova applications (CamelCase, Null Values ignored, ReferenceLoop ignored, Local DateTime, Enums as strings)
        /// </summary>
        public static TrnJsonSettings Default { get { return new TrnJsonSettings(true); } }

        /// <summary>
        /// Default settings used by Terranova applications with indentation (CamelCase, Null Values ignored, ReferenceLoop ignored, Local DateTime, Enums as strings)
        /// </summary>
        public static TrnJsonSettings ForLog { get { return TrnJsonSettings.Default.With(x => x.Formatting(Formatting.Indented)); } }

        public TrnJsonSettings With(Action<TrnJsonSettingsBuilder> buildSettings)
        {
            var builder = new TrnJsonSettingsBuilder(this);

            buildSettings.Invoke(builder);

            return this;
        }

        internal void AssignTerranovaDefaults()
        {
            _nsSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            _nsSettings.NullValueHandling = NullValueHandling.Ignore;
            _nsSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
            _timeSpanFormatString = TrnJsonTimeSpanConverter.DefaultNewtonsoftTimeSpanFormatString;

            _nsSettings.Converters.Clear();
            _nsSettings.Converters.Add(new StringEnumConverter());

            SetCamelCase();
        }

        internal void AssignNewtonsoftDefaults()
        {
            var newtonsoftDefault = new JsonSerializerSettings();

            _nsSettings.ReferenceLoopHandling = newtonsoftDefault.ReferenceLoopHandling;
            _nsSettings.NullValueHandling = newtonsoftDefault.NullValueHandling;
            _nsSettings.DateTimeZoneHandling = newtonsoftDefault.DateTimeZoneHandling;
            _timeSpanFormatString = TrnJsonTimeSpanConverter.DefaultNewtonsoftTimeSpanFormatString;

            _nsSettings.Converters.Clear();

            SetIgnoreCase();
        }

        internal void AssignContractResolver(DefaultContractResolver resolver)
        {
            _nsSettings.ContractResolver = ContractResolver = resolver;
        }

        private void ChangeTimeSpanFormatting(string timeSpanFormatString)
        {
            TrnJsonTimeSpanConverter timeSpanConverter = _nsSettings.Converters.FirstOrDefault(x =>
                                                                    typeof(TrnJsonTimeSpanConverter).IsAssignableFrom(x.GetType()))
                                                                    as TrnJsonTimeSpanConverter;
            if (!timeSpanFormatString.IsNullOrWhiteSpace()
                && timeSpanFormatString != TrnJsonTimeSpanConverter.DefaultNewtonsoftTimeSpanFormatString)
            {
                if (timeSpanConverter is null)
                {
                    timeSpanConverter = new TrnJsonTimeSpanConverter();
                    _nsSettings.Converters.Add(timeSpanConverter);
                }

                timeSpanConverter.TimeSpanFormatString = timeSpanFormatString;
            }
            else
            {
                if (timeSpanConverter is not null)
                {
                    _nsSettings.Converters.Remove(timeSpanConverter);
                }
            }

            _timeSpanFormatString = timeSpanFormatString;
        }

        private void SetIgnoreCase()
        {
            ContractResolver.NamingStrategy = null;
            IsIgnoreCase = true;
            IsCamelCase = false;
        }

        private void SetCamelCase()
        {
            ContractResolver.NamingStrategy = new CamelCaseNamingStrategy();
            IsIgnoreCase = false;
            IsCamelCase = true;
        }

        public DefaultContractResolver ContractResolver { get; private set; }

        public bool IsIgnoreCase { get; private set; }

        public bool IsCamelCase { get; private set; }

        /// <summary>
        /// Include or ignore null values when serializing and deserializing objects
        /// </summary>
        public NullValueHandling NullValueHandling
        {
            get => _nsSettings.NullValueHandling;
            set => _nsSettings.NullValueHandling = value;
        }

        /// <summary>
        /// Gets or sets how System.DateTime time zones are handled during serialization
        /// and deserialization
        /// </summary>
        public DateTimeZoneHandling DateTimeZoneHandling
        {
            get => _nsSettings.DateTimeZoneHandling;
            set => _nsSettings.DateTimeZoneHandling = value;
        }

        /// <summary>
        /// Gets or sets how System.DateTime and System.DateTimeOffset values are formatted
        /// when writing JSON text, and the expected date format when reading JSON text.
        /// The default value is "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK".
        /// </summary>
        public string DateFormatString
        {
            get => _nsSettings.DateFormatString;
            internal set => _nsSettings.DateFormatString = value;
        }

        /// <summary>
        /// Gets or sets how Timespan values are formatted
        /// when writing JSON text, and the expected format when reading JSON text.
        /// The default value is "hh'-'mm'-'ss.FFFFFFF".
        /// </summary>
        public string TimeSpanFormatString
        {
            get => _timeSpanFormatString;
            internal set => ChangeTimeSpanFormatting(value);
        }

        /// <summary>
        /// Specifies formatting options for the Newtonsoft.Json.JsonTextWriter.
        /// </summary>
        public Formatting Formatting
        {
            get => _nsSettings.Formatting;
            internal set => _nsSettings.Formatting = value;
        }

        public static implicit operator JsonSerializerSettings(TrnJsonSettings settings)
        {
            return settings?._nsSettings;
        }
    }
}