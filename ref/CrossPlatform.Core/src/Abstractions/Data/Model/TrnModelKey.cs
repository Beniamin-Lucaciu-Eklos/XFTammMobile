using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Security;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public abstract class TrnModelKey : ITrnModelKey
    {
        public abstract bool IsValid();

        protected abstract string[] GetKeys();

        public abstract void MapKeys(string[] keys);

        protected abstract string GetCode();

        public string GetId(ITrnTextEncryptor encryptor)
        {
            string id = $"{GetKeys().SafeJoin(TrnSeparators.PropertiesSeparator)}{TrnSeparators.ValuesSeparator}{GetCode()}";
            return encryptor.Encrypt(id);
        }

        public static IEnumerable<T> FromId<T>(IEnumerable<string> id, ITrnTextEncryptor encryptor) where T : ITrnModelKey, new()
        {
            List<T> items = new List<T>();

            id?.Each(x => items.Add(FromId<T>(x, encryptor)));

            return items;
        }

        public static T FromId<T>(string id, ITrnTextEncryptor encryptor) where T : ITrnModelKey, new()
        {
            T dto = new T();

            if (!id.IsNullOrEmpty())
            {
                id = encryptor.Decrypt(id);

                string[] parameters = id.SafeSplit(TrnSeparators.ValuesSeparator);

                string[] keys = parameters[0].SafeSplit(TrnSeparators.PropertiesSeparator);

                dto.MapKeys(keys);
            }

            return dto;
        }

        public static List<PropertyInfo> GetProperties<T>() where T : ITrnModelKey
        {
            return typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
        }

        public static string ExtractCode(string id, ITrnTextEncryptor encryptor)
        {
            string code = null;

            if (!id.IsNullOrEmpty())
            {
                id = encryptor.Decrypt(id);

                string[] parameters = id.SafeSplit(TrnSeparators.ValuesSeparator);

                if (parameters.Length > 1)
                    code = parameters[1];
            }

            return code;
        }

        protected static string KeyToString(string key)
        {
            return key;
        }

        protected static string KeyToString(DateTime key, StringDateMode stringDateMode)
        {
            return key.GetDbValue(stringDateMode);
        }

        protected static string KeyToString(int key)
        {
            return key.ToString(CultureInfo.InvariantCulture);
        }

        protected static string KeyToString(long key)
        {
            return key.ToString(CultureInfo.InvariantCulture);
        }

        protected static string KeyToString(Guid key)
        {
            return key.ToString();
        }

        protected static string KeyEnumToString<T>(T key) where T : struct, IConvertible
        {
            return key.GetDbValue();
        }

        protected static string ToStringKey(string key)
        {
            return key;
        }

        protected static Guid ToGuidKey(string key)
        {
            return Guid.Parse(key);
        }

        protected static DateTime ToDateTimeKey(string value, StringDateMode stringDateMode)
        {
            return value.ParseDbValue(stringDateMode);
        }

        protected static long ToLongKey(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        protected static int ToIntKey(string value)
        {
            return int.Parse(value, CultureInfo.InvariantCulture);
        }

        protected static T? ToEnumKey<T>(string value) where T : struct, IConvertible
        {
            return value.ParseDbValue<T>();
        }

        protected static bool IsKeyValid(string key)
        {
            return !key.IsNullOrEmpty();
        }

        protected static bool IsKeyValid(DateTime key)
        {
            return true;
        }

        protected static bool IsKeyValid(Guid key)
        {
            return key != Guid.Empty;
        }

        protected static bool IsKeyValid(int key)
        {
            return true;
        }

        protected static bool IsKeyValid(short key)
        {
            return true;
        }

        protected static bool IsKeyValid(byte key)
        {
            return true;
        }

        protected static bool IsKeyValid(long key)
        {
            return true;
        }

        protected static bool IsKeyValid<T>(T key) where T : struct, IConvertible
        {
            return Enum.IsDefined(typeof(T), key);
        }

        public override string ToString()
        {
            return new TrnStringBuilder(GetId(TrnUnsecureClearTextEncryptor.Instance));
        }
    }
}