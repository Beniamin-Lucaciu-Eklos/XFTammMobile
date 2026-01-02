using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public class TrnJsonSettingsBuilder
    {
        internal TrnJsonSettingsBuilder(TrnJsonSettings settings)
        {
            Settings = settings;
        }

        internal TrnJsonSettings Settings { get; private set; }

        /// <summary>
        /// Include private properties
        /// </summary>
        /// <returns></returns>
        public TrnJsonSettingsBuilder PrivateProperties()
        {
            ((JsonSerializerSettings)Settings).ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor;
            return ContractResolver(new TrnJsonContractResolverWithPrivates());
        }

        /// <summary>
        /// Includes dictionary keys
        /// </summary>
        public TrnJsonSettingsBuilder DictionaryKeys()
        {
            Settings.ContractResolver.NamingStrategy.ProcessDictionaryKeys = true;
            Settings.ContractResolver.NamingStrategy.OverrideSpecifiedNames = true;

            return this;
        }

        /// <summary>
        /// <see cref="TrnJsonSettings.Legacy"/>
        /// </summary>
        public TrnJsonSettingsBuilder NewtonsoftDefault()
        {
            Settings.AssignNewtonsoftDefaults();
            return this;
        }

        /// <summary>
        /// <see cref="TrnJsonSettings.Default"/>
        /// </summary>
        public TrnJsonSettingsBuilder TerranovaDefault()
        {
            Settings.AssignTerranovaDefaults();
            return this;
        }

        public TrnJsonSettingsBuilder ContractResolver(DefaultContractResolver contractResolver)
        {
            Settings.AssignContractResolver(contractResolver);
            return this;
        }

        /// <summary>
        /// Include or ignore null values when serializing and deserializing objects
        /// </summary>
        public TrnJsonSettingsBuilder NullValueHandling(NullValueHandling handling)
        {
            Settings.NullValueHandling = handling;
            return this;
        }

        /// <summary>
        /// Gets or sets how System.DateTime time zones are handled during serialization
        /// and deserialization
        /// </summary>
        public TrnJsonSettingsBuilder DateTimeZoneHandling(DateTimeZoneHandling dateTimeZoneHandling)
        {
            Settings.DateTimeZoneHandling = dateTimeZoneHandling;
            return this;
        }

        /// <summary>
        /// Gets or sets how System.DateTime and System.DateTimeOffset values are formatted
        /// when writing JSON text, and the expected date format when reading JSON text.
        /// The default value is "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK".
        /// </summary>
        public TrnJsonSettingsBuilder DateFormatString(string dateFormatString)
        {
            Settings.DateFormatString = dateFormatString;
            return this;
        }

        /// <summary>
        /// Gets or sets how Timespan values are formatted
        /// when writing JSON text, and the expected format when reading JSON text.
        /// The default value is "hh'-'mm'-'ss.FFFFFFF".
        /// </summary>
        public TrnJsonSettingsBuilder TimeSpanFormatString(string timeSpanFormatString)
        {
            Settings.TimeSpanFormatString = timeSpanFormatString;
            return this;
        }

        /// <summary>
        /// Specifies formatting options for the Newtonsoft.Json.JsonTextWriter.
        /// </summary>
        public TrnJsonSettingsBuilder Formatting(Formatting formatting)
        {
            Settings.Formatting = formatting;
            return this;
        }
    }
}