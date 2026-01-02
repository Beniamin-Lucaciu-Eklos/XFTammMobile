using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Security;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations
{
    public static class SwMassiveOperationV1Encryptor
    {
        /// <summary>
        /// Select a value from a KeyValuePair list by a certain index
        /// </summary>
        public static KeyValuePair<K, V> Selector<K, V>(this List<KeyValuePair<K, V>> item, int valueIndex)
        {
            KeyValuePair<K, V> value = new(default, default);

            if ((item.Count() - 1) >= valueIndex)
                value = item[valueIndex];

            return value;
        }

        public static List<KeyValuePair<string, object>> Encrypt<T>(List<KeyValuePair<string, object>> file, List<T> sensitiveFields, ITrnTextEncryptor encryptor) where T : Enum
        {
            List<KeyValuePair<string, object>> result = new();

            foreach (var item in file)
            {
                if (IsSensitiveField(file, sensitiveFields, item))
                {
                    result.Add(new KeyValuePair<string, object>(item.Key, encryptor.Encrypt(item.Value.ToString())));
                }
                else
                    result.Add(new KeyValuePair<string, object>(item.Key, item.Value));
            }

            if (file.Count() != result.Count())
                throw new Exception("Error trying to encrypt fields");

            return result;
        }

        public static List<KeyValuePair<string, string>> Decrypt<T>(List<KeyValuePair<string, string>> file, List<T> sensitiveFields, ITrnTextEncryptor encryptor) where T : Enum
        {
            List<KeyValuePair<string, string>> result = new();

            foreach (var item in file)
            {
                if (IsSensitiveField(file, sensitiveFields, item))
                {
                    result.Add(new KeyValuePair<string, string>(item.Key, encryptor.Decrypt(item.Value.ToString())));
                }
                else
                    result.Add(new KeyValuePair<string, string>(item.Key, item.Value));
            }

            if (file.Count() != result.Count())
                throw new Exception("Error trying to decrypt fields");

            return result;
        }

        public static List<KeyValuePair<string, string>> Hide<T>(List<KeyValuePair<string, string>> file, List<T> sensitiveFields) where T : Enum
        {
            List<KeyValuePair<string, string>> result = new();

            foreach (var item in file)
            {
                if (IsSensitiveField(file, sensitiveFields, item) && !string.IsNullOrEmpty(item.Value))
                {
                    result.Add(new KeyValuePair<string, string>(item.Key, "****"));
                }
                else
                    result.Add(new KeyValuePair<string, string>(item.Key, item.Value));
            }

            if (file.Count() != result.Count())
                throw new Exception("Error trying to hide fields");

            return result;
        }

        private static bool IsSensitiveField<V, T>(List<KeyValuePair<string, V>> importedFile, List<T> sensitiveFields, KeyValuePair<string, V> currentFiled) where T : Enum
        {
            Type enumType = typeof(T);

            foreach (string enumValue in Enum.GetNames(enumType))
            {
                if (sensitiveFields.Any(el => el.ToString() == enumValue))
                {
                    int fieldToBeEncyptedIndex = (int)Enum.Parse(enumType, enumValue);

                    int importedFileFiledIndex = importedFile.IndexOf(currentFiled);

                    if (fieldToBeEncyptedIndex == importedFileFiledIndex)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}