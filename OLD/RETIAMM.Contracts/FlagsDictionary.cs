using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts
{
    public class FlagsDictionary<T> : IEnumerable<KeyValuePair<T, bool>> where T : struct
    {
        protected Dictionary<T, bool> _flags;

        public FlagsDictionary()
        {
            _flags = new Dictionary<T, bool>();
            Clear();
        }

        public void SetFlag(T key, bool value)
        {
            _flags[key] = value;
        }

        public bool GetFlag(T key)
        {
            return _flags[key];
        }

        public void Clear()
        {
            _flags.Clear();

            foreach (var item in DBEnum<T>.GetConstants())
                _flags.Add(item, false);
        }

        public virtual FlagsDictionary<T> Clone()
        {
            FlagsDictionary<T> cloned = new FlagsDictionary<T>();

            foreach (var item in this)
                cloned.SetFlag(item.Key, item.Value);

            return cloned;
        }

        public static bool operator ==(FlagsDictionary<T> a, FlagsDictionary<T> b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(FlagsDictionary<T> a, FlagsDictionary<T> b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            FlagsDictionary<T> df = obj as FlagsDictionary<T>;
            if ((object)df == null)
                return false;

            return Equals(df);
        }

        public bool Equals(FlagsDictionary<T> df)
        {
            if ((object)df == null)
                return false;

            bool isEqual = true;

            foreach (var a in this)
            {
                if (a.Value != df.GetFlag(a.Key))
                {
                    isEqual = false;
                    break;
                }
            }

            return isEqual;
        }

        public override int GetHashCode()
        {
            return _flags.GetHashCode();
        }

        public IEnumerator<KeyValuePair<T, bool>> GetEnumerator()
        {
            return _flags.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return _flags.GetEnumerator();
        }
    }
}