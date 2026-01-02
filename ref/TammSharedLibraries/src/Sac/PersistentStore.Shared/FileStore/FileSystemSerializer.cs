using System;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace PersistentStore.FileStore
{
    public class FileSystemSerializer : IDisposable
    {
        private static readonly TimeSpan MaximumRetryPeriod = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(100);
        private readonly StreamSerialization Serializer;
        public string Name { get; protected set; }

        public FileSystemSerializer(StreamSerialization serializer)
        {
            this.Serializer = serializer;            
        }

        #region Implementazione dell'IDisposable

        bool disposed = false;

        ~FileSystemSerializer()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                // Free any other managed objects here.
                //
            }

            // Free any unmanaged objects here.
        }

        #endregion


        //Serialization

        public bool SerializeObject<T>(T obj, string path, bool overwrite = false)
        {
            const int MAX_ACCESS_TRIES = 3;
            FileStream writer = null;
            for (int i = 0; i < MAX_ACCESS_TRIES && writer == null; i++)
            {
                try
                {
                    using (writer = StreamGenerate(path, overwrite))
                    {
                        if (writer != null)
                        {
                            Name = writer.Name;
                            return Serializer.SerializeObject(writer, obj);
                        }
                    }
                }
                catch (IOException ex)
                {
                    //Per questa eccezione è possibile che qualcun altro stia usando il file, quindi aspetto un poco e poi riprovo per qualche volta
                    LoggerManager.Warn($"Access denied to {path}, {i + 1} try of {MAX_ACCESS_TRIES}: {ex.Message}");
                    System.Threading.Thread.Sleep(RetryDelay);
                }
                catch (Exception ex)
                {
                    //In questo caso è inutile riprovare
                    LoggerManager.Error("XML.SerializeObject -> Error: " + ex.Message, ex);
                    return false;
                }
            }
            if (writer == null)
            {
                LoggerManager.Error("XML.SerializeObject -> Error: writer == null");
            }
            return false;
        }

        private FileStream StreamGenerate(string filePath, bool overwrite)
        {
            if (overwrite)
                return new FileStream(filePath, FileMode.Create);
            else
                return FileOperations.UniqueFileName.GenerateStreamFrom(filePath);
        }

        //Deserialization

        public bool DeserializeObject<T>(string path, out T result)
        {
            try
            {
                DateTime fileReceived = DateTime.Now;
                //Se il file non esistesse il metodo FileUploadCompleted mi restituirebbe sempre false, ma 
                //prima di uscire dal metodo si aspetterebbero 10 secondi. Faccio prima il test. Se il file
                //non esiste è inutile tentare di deserializzarlo.
                if (!File.Exists(path))
                {
                    result = default;
                    return false;
                }

                while (true)
                {
                    //Check if the file has been completed
                    if (Deserialized(path, out result))
                    {
                        return true;
                    }

                    // Calculate the elapsed time and stop if the maximum retry
                    // period has been reached.
                    TimeSpan timeElapsed = DateTime.Now - fileReceived;

                    if (timeElapsed > MaximumRetryPeriod)
                    {
                        LoggerManager.Warn($"XML.DeserializeObject : The file '{path}' could not be processed");
                        break;
                    }
                    System.Threading.Thread.Sleep(RetryDelay);
                }
                result = default;
            }
            catch (Exception ex)
            {
                result = default;
                LoggerManager.Error($"Exception: {ex.Message} | {ex.InnerException} ", ex);
            }
            return false;
        }

        private bool Deserialized<T>(string filename, out T result)
        {
            // The file couldn't be opened for exclusive access if it's still locked by another process
            try
            {
                using (FileStream fs = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return Serializer.DeserializeObject(fs, out result);
                }
            }
            catch (IOException)
            {
                result = default;
                return false;
            }
        }
    }
}
