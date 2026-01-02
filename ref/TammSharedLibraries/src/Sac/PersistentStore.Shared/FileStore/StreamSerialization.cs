using System;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore.FileStore
{
    public abstract class StreamSerialization
    {
        protected abstract bool SpecificSerialization<T>(Stream writer, T obj);
        protected abstract bool SpecificDeSerialization<T>(Stream reader, out T obj);

        protected bool DeserializeObjectLogged = false;
        protected bool SerializeObjectLogged = false;

        public bool SerializeObject<T>(Stream writer, T obj)
        {
            if (writer == null)
            {
                LoggerManager.Error("No stream to serialize to!");
            }
            else
            {
                try
                {
                    return SpecificSerialization(writer, obj);
                }
                catch (Exception ex)
                {
                    if (!SerializeObjectLogged)
                    {
                        LoggerManager.Error($"Exception serializing <{obj.GetType()}>: {ex.Message}");
                        SerializeObjectLogged = true;
                    }
                }
            }
            return false;
        }


        /// <summary>
        /// Reconstruct an object from a binary file
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public bool DeserializeObject<T>(Stream reader, out T result)
        {
            if (reader == null)
            {
                result = default;
                LoggerManager.Error("No stream to deserialize from!");
            }
            else
            {
                try
                {
                    return SpecificDeSerialization(reader, out result);
                }
                catch (Exception ex)
                {
                    result = default;
                    if (!DeserializeObjectLogged)
                    {
                        LoggerManager.Error($"Exception deserializing <{typeof(T)}>: {ex.Message}");
                        DeserializeObjectLogged = true;
                    }
                }
            }
            return false;
        }
    }
}
