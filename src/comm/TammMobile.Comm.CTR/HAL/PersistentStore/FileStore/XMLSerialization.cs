using System;
using System.IO;
using System.Xml;
using System.Runtime.Serialization;
using TammMobile.Comm.Ctr.HAL.Common;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore.FileStore
{
    public static class XMLSerialization
    {

        private static readonly double MaximumRetryPeriodInSeconds = 10;
        private static readonly int RetryDelayInMilliseconds = 100;

        /// <summary>
        /// Serialize an object into an already opened FileStream. The FileStream is closed before leaving the method
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="path">FileStream su cui effettuare la serializzazione</param>
        /// <returns>false in caso di errori</returns>
        public static bool SerializeObject<T>(T obj, Stream writer)
        {
            return SerializeObject<T>(obj, writer, true);
        }
        public static bool SerializeObject<T>(T obj, Stream writer, bool CloseStream)
        {
            if (writer == null)
            {
                LoggerManager.GetInstance().Write("SerializeObject -> Error ", LoggerLevel.Error, LoggerTypes.TextFile);
                return false;
            }
            try
            {
                DataContractSerializer ser = new DataContractSerializer(typeof(T));
                ser.WriteObject(writer, obj);
                if (CloseStream)
                    writer.Close();
                return true;
            }
            catch (System.Exception ex)
            {
                LoggerManager.GetInstance().Write("SerializeObject -> Errore: " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                return false;
            }
        }

        /// <summary>
        /// Serialize an object into an XML file. Several attempts are made before desist
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="path">Nome del file che si vuole usare, se presente verrà SOVRASCRITTO</param>
        /// <returns>false in caso di errori</returns>
        public static bool SerializeObject<T>(T obj, string path)
        {
            const int MAX_ACCESS_TRIES = 3;
            FileStream writer = null;
            for (int i = 0; i < MAX_ACCESS_TRIES && writer == null; i++)
            {
                try
                {
                    writer = new FileStream(path, FileMode.Create);
                }
                catch (IOException ex)
                {
                    //Per questa eccezione è possibile che qualcun altro stia usando il file, quindi aspetto un poco e poi riprovo per qualche volta
                    LoggerManager.GetInstance().Write(string.Format("Access denied to {0}, {1} try of {2}: {3}", path, i + 1, MAX_ACCESS_TRIES, ex.Message), LoggerLevel.Information, LoggerTypes.TextFile);
                    System.Threading.Thread.Sleep(100);
                }
                catch (Exception ex)
                {
                    //In questo caso è inutile riprovare
                    LoggerManager.GetInstance().Write("SerializeObject -> Error ", LoggerLevel.Error, LoggerTypes.TextFile, ex);
                    return false;
                }
            }
            if (writer == null)
            {
                LoggerManager.GetInstance().Write("SerializeObject -> Error ", LoggerLevel.Error, LoggerTypes.TextFile);
                return false;
            }
            return SerializeObject(obj, writer);
        }

        /// <summary>
        /// Reconstruct an object from an XML file
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static T DeserializeObject<T>(string path)
        {
            FileStream fs = null;
            XmlDictionaryReader reader = null;

            try
            {
                DateTime fileReceived = DateTime.Now;
                //Se il file non esistesse il metodo FileUploadCompleted mi restituirebbe sempre false, ma 
                //prima di uscire dal metodo si aspetterebbero 10 secondi. Faccio prima il test. Se il file
                //non esiste è inutile tentare di deserializzarlo.
                if (!File.Exists(path))
                {
                    return default(T);
                }

                while (true)
                {
                    //Check if the file has been completed
                    if (FileUploadCompleted(path))
                    {
                        fs = new FileStream(path, FileMode.Open);
                        reader = XmlDictionaryReader.CreateTextReader(fs, new XmlDictionaryReaderQuotas());
                        DataContractSerializer ser = new DataContractSerializer(typeof(T));

                        // Deserialize the data and read it from the instance.
                        T deserializedObj = (T)ser.ReadObject(reader, true);
                        reader.Close();
                        fs.Close();

                        return deserializedObj;
                    }

                    // Calculate the elapsed time and stop if the maximum retry
                    // period has been reached.
                    TimeSpan timeElapsed = DateTime.Now - fileReceived;

                    if (timeElapsed.TotalSeconds > MaximumRetryPeriodInSeconds)
                    {
                        LoggerManager.GetInstance().Write("XMLSerialization -> DeserializeObject : " + string.Format("The file \"{0}\" could not be processed.", path), LoggerLevel.Warning, LoggerTypes.Mail);
                        break;
                    }
                    System.Threading.Thread.Sleep(RetryDelayInMilliseconds);
                }
                return default(T);

            }
            catch (System.Exception ex)
            {
                if (reader != null)
                {
                    reader.Close();
                }
                if (fs != null)
                {
                    fs.Close();
                }
                LoggerManager.Error("Exception: {0} | {1} ", ex, ex.Message, ex.InnerException);
                return default(T);
            }

        }


        /// <summary>
        /// Check if the file upload has been completed.
        /// </summary>
        /// <param name="filename">The name of file to check.</param>
        /// <returns>
        /// Returns true if the specified file has completed uploading and 
        /// is ready for processing.
        /// </returns>
        private static bool FileUploadCompleted(string filename)
        {
            // If the file can be opened for exclusive access it means that the file
            // is no longer locked by another process.
            try
            {
                using (FileStream inputStream = File.Open(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                /* Con il codice seguente DOVREBBE essere possibile distinguere l'eccezione di SHARING_VIOLATION
                 * La prima procedura utilizza la chiamata a GetLastWin32Error(), la seconda il valore di HResult dell'Exception
                 * Dovrebbero essee equivalenti na .... NON SONO STATE PROVATE !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                 
                const int ERROR_SHARING_VIOLATION = 32;
                int err = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                if (err != ERROR_SHARING_VIOLATION)
                    LoggerManager.GetInstance().Write("FileUploadCompleted -> Error " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
                 
                const int ERROR_SHARING_VIOLATION = (int)0x80070020;
                if (System.Runtime.InteropServices.Marshal.GetHRForException(ex) == ERROR_SHARING_VIOLATION)
                    LoggerManager.GetInstance().Write("FileUploadCompleted -> Error " + ex.Message, LoggerLevel.Error, LoggerType.TextFile, ex);
                 */
                return false;
            }
        }
    }
}
