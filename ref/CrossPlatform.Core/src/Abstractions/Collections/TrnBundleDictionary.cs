using System;
using System.Collections.Generic;
using System.Globalization;

namespace Terranova.CrossPlatform.Core.Abstractions.Collections
{
    /// <summary>
    /// Represents a dictionary-like bundle for storing and retrieving various types of values.
    /// </summary>
    public interface ITrnBundleDictionary
    {
        /// <summary>
        /// Determines whether the dictionary contains the specified key.
        /// </summary>
        /// <param name="key">The key to locate in the dictionary.</param>
        /// <returns>true if the dictionary contains an element with the specified key; otherwise, false.</returns>
        bool ContainsKey(string key);

        /// <summary>
        /// Gets the string value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The string value if the dictionary contains an element with the specified key; otherwise, null.</returns>
        string TryGetString(string key);

        /// <summary>
        /// Adds the specified key and string value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The string value of the element to add.</param>
        void PutString(string key, string value);

        /// <summary>
        /// Adds the specified key and string value to the dictionary if the value is not null or whitespace.
        /// </summary>
        /// <param name="key">A function that returns the key of the element to add.</param>
        /// <param name="value">The string value of the element to add.</param>
        void PutStringIfNotNull(Func<string> key, string value);

        /// <summary>
        /// Gets the string array value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The string array if the dictionary contains an element with the specified key; otherwise, null.</returns>
        string[] TryGetStringArray(string key);

        /// <summary>
        /// Adds the specified key and string array value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The string array value of the element to add.</param>
        void PutStringArray(string key, string[] value);

        /// <summary>
        /// Gets the byte array value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The byte array if the dictionary contains an element with the specified key; otherwise, null.</returns>
        byte[] TryGetByteArray(string key);

        /// <summary>
        /// Adds the specified key and byte array value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The byte array value of the element to add.</param>
        void PutByteArray(string key, byte[] value);

        /// <summary>
        /// Gets the nullable int value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The int value if the dictionary contains an element with the specified key; otherwise, null.</returns>
        int? TryGetInt(string key);

        /// <summary>
        /// Adds the specified key and int value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The int value of the element to add.</param>
        void PutInt(string key, int value);

        /// <summary>
        /// Adds the specified key and int value to the dictionary if the value is not null.
        /// </summary>
        /// <param name="key">A function that returns the key of the element to add.</param>
        /// <param name="value">The nullable int value of the element to add.</param>
        void PutIntIfNotNull(Func<string> key, int? value);

        /// <summary>
        /// Gets the nullable double value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The double value if the dictionary contains an element with the specified key; otherwise, null.</returns>
        double? TryGetDouble(string key);

        /// <summary>
        /// Adds the specified key and double value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The double value of the element to add.</param>
        void PutDouble(string key, double value);

        /// <summary>
        /// Adds the specified key and double value to the dictionary if the value is not null.
        /// </summary>
        /// <param name="key">A function that returns the key of the element to add.</param>
        /// <param name="value">The nullable double value of the element to add.</param>
        void PutDoubleIfNotNull(Func<string> key, double? value);

        /// <summary>
        /// Gets the nullable boolean value associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The boolean value if the dictionary contains an element with the specified key; otherwise, null.</returns>
        bool? TryGetBoolean(string key);

        /// <summary>
        /// Adds the specified key and boolean value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The boolean value of the element to add.</param>
        void PutBoolean(string key, bool value);

        /// <summary>
        /// Adds the specified key and boolean value to the dictionary if the value is not null.
        /// </summary>
        /// <param name="key">A function that returns the key of the element to add.</param>
        /// <param name="value">The nullable boolean value of the element to add.</param>
        void PutBooleanIfNotNull(Func<string> key, bool? value);

        /// <summary>
        /// Gets the nullable <see cref="DateTime"/> value formatted as ddMMyyHHmmss associated with the specified key.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <returns>The <see cref="DateTime"/> value if the dictionary contains an element with the specified key; otherwise, null.</returns>
        DateTime? TryGetddMMyyHHmmss(string key);

        /// <summary>
        /// Adds the specified key and <see cref="DateTime"/> value to the dictionary if the value is not null, formatted as ddMMyyHHmmss.
        /// </summary>
        /// <param name="key">A function that returns the key of the element to add.</param>
        /// <param name="value">The nullable <see cref="DateTime"/> value of the element to add.</param>
        void PutddMMyyHHmmssIfNotNull(Func<string> key, DateTime? value);

        /// <summary>
        /// Adds the specified key and <see cref="ITrnBundle"/> value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The <see cref="ITrnBundle"/> value of the element to add.</param>
        void PutBundle(string key, ITrnBundle value);

        /// <summary>
        /// Returns the contents of the dictionary as a <see cref="Dictionary{TKey, TValue}"/>.
        /// </summary>
        /// <returns>A dictionary containing all elements.</returns>
        Dictionary<string, object> ToDictionary();

        /// <summary>
        /// Serializes the dictionary to a JSON string.
        /// </summary>
        /// <returns>A JSON string representing the dictionary.</returns>
        string SerializeAsJson();
    }

    public abstract class TrnBundleDictionary : ITrnBundleDictionary
    {
        public abstract bool ContainsKey(string key);

        public abstract string TryGetString(string key);

        public abstract void PutString(string key, string value);

        public virtual void PutStringIfNotNull(Func<string> key, string value)
        {
            value.IfNotNullOrWhiteSpace(x => PutString(key(), x));
        }

        public abstract string[] TryGetStringArray(string key);

        public abstract void PutStringArray(string key, string[] value);

        public abstract byte[] TryGetByteArray(string key);

        public abstract void PutByteArray(string key, byte[] value);

        public abstract int? TryGetInt(string key);

        public abstract void PutInt(string key, int value);

        public virtual void PutIntIfNotNull(Func<string> key, int? value)
        {
            value.IfNotNull(x => PutInt(key(), x.Value));
        }

        public abstract double? TryGetDouble(string key);

        public abstract void PutDouble(string key, double value);

        public virtual void PutDoubleIfNotNull(Func<string> key, double? value)
        {
            value.IfNotNull(x => PutDouble(key(), x.Value));
        }

        public abstract bool? TryGetBoolean(string key);

        public abstract void PutBoolean(string key, bool value);

        public virtual void PutBooleanIfNotNull(Func<string> key, bool? value)
        {
            value.IfNotNull(x => PutBoolean(key(), x.Value));
        }

        public virtual DateTime? TryGetddMMyyHHmmss(string key)
        {
            return TryGetString(key).TryUnPackDateTimeddMMyyHHmmss();
        }

        public virtual void PutddMMyyHHmmssIfNotNull(Func<string> key, DateTime? value)
        {
            value.IfNotNull(x => PutString(key(), x.Value.ToString("ddMMyyHHmmss", CultureInfo.InvariantCulture)));
        }

        public abstract void PutBundle(string key, ITrnBundle value);

        public abstract Dictionary<string, object> ToDictionary();

        public abstract string SerializeAsJson();
    }
}