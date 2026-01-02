using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [DataContract]
    [TrnJsonIncludePrivateFields]
    public class TrnFlagsDictionary<T> : TrnReadonlyFlagsDictionary<T>, 
                                                ITrnAcquireService<TrnFlagsDictionary<T>>, 
                                                ITrnCloneService<TrnFlagsDictionary<T>>,
                                                IEquatable<TrnFlagsDictionary<T>>
    {
        [DataMember]
        [JsonProperty]
        [JsonInclude]
        private bool _enabled { get; set; }
                
        /// <summary>
        /// TrnFlagsDictionary
        /// </summary>
        public TrnFlagsDictionary()
            : this(null)
        {
        }

        public TrnFlagsDictionary(IEnumerable<T> items)
            : base(items)
        {
            Enable(true);
        }

        /// <summary>
        /// Set the specified key and bool value to the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to set.</param>
        /// <param name="value">The bool value of the element to set.</param>
        /// <returns>flags Dictionary after flag was set or not</returns>
        public virtual TrnFlagsDictionary<T> SetFlag(T key)
        {
            return SetFlag(key, true);
        }

        public virtual TrnFlagsDictionary<T> SetFlag(T key, bool value)
        {
            if (Enabled)
                _flags[key] = value;

            return this;
        }

        /// <summary>
        /// SetAllFlags
        /// sets all flags to true
        /// </summary>
        /// <returns>dictionary with all flags with false value</returns>
        public virtual TrnFlagsDictionary<T> SetAllFlags()
        {
            if (Enabled)
            {
                SetAllFlagsCore(true);
            }

            return this;
        }

        public virtual TrnFlagsDictionary<T> ClearFlag(T key)
        {
            return SetFlag(key, false);
        }

        /// <summary>
        /// Clear
        /// clears dictionary, sets all flags to false
        /// </summary>
        /// <returns>dictionary with all flags with false value</returns>
        public virtual TrnFlagsDictionary<T> Clear()
        {
            if (Enabled)
            {
                SetAllFlagsCore(false);
            }

            return this;
        }

        private void SetAllFlagsCore(bool value)
        {
            var items = _flags.Keys.ToList();
            _flags.Clear();
            items.Each(x => _flags.Add(x, value));
        }

        /// <summary>
        /// Acquire
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public TrnFlagsDictionary<T> Acquire(TrnFlagsDictionary<T> other)
        {
            if (other is not null && other != this)
            {
                _flags.Clear();
                other._flags.Each(x => _flags.Add(x.Key, x.Value));
            }

            return this;
        }

        /// <summary>
        /// Clone dictionary
        /// </summary>
        /// <returns>a new instance of TrnFlagsDictionary with the current flags values</returns>
        public virtual TrnFlagsDictionary<T> Clone()
        {
            return new TrnFlagsDictionary<T>().Acquire(this);
        }

        public virtual ImmutableDictionary<T, bool> ToImmutableDictionary()
        {
            return _flags.ToImmutableDictionary();
        }

        public void Enable(bool value)
        {
            _enabled = value;
        }

        /// <summary>
        /// Enabled
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        [System.Text.Json.Serialization.JsonIgnore]
        public override bool Enabled => _enabled;

        public static bool operator ==(TrnFlagsDictionary<T> a, TrnFlagsDictionary<T> b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(TrnFlagsDictionary<T> a, TrnFlagsDictionary<T> b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Equals
        /// check current dictionary flags equals to obj parameter dictionary flags
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>true if dictionary flags is the same, otherwise false</returns>
        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            TrnFlagsDictionary<T> df = obj as TrnFlagsDictionary<T>;
            if ((object)df is null)
                return false;

            return Equals(df);
        }

        /// <summary>
        /// Equals
        /// check current dictionary flags equals to obj parameter dictionary flags
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>true if dictionary flags is the same, otherwise false</returns>
        public bool Equals(TrnFlagsDictionary<T> df)
        {
            if ((object)df is null)
                return false;

            bool isEqual = true;

            foreach (var a in _flags)
            {
                if (a.Value != df.GetFlag(a.Key))
                {
                    isEqual = false;
                    break;
                }
            }

            return isEqual;
        }

        /// <summary>
        /// Serves as the default hash function.
        /// </summary>
        /// <returns>A hash code for the current flags dictionary.</returns>
        public override int GetHashCode()
        {
            return _flags.GetHashCode();
        }
    }
}