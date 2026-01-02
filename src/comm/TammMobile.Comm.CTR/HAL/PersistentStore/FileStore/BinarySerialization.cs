using System;
using System.IO;
using TammMobile.Comm.Ctr.HAL.Common;

namespace TammMobile.Comm.Ctr.HAL.PersistentStore.FileStore
{
    public static class BinarySerialization
    {
        private static readonly TimeSpan MaximumRetryPeriod = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(100);

        //---------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Serialize an object into an already opened FileStream. The FileStream is closed before leaving the method
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="path">FileStream su cui effettuare la serializzazione</param>
        /// <returns>false in caso di errori</returns>
        public static Int32 SerializeObject<T>(T obj, Stream writer)
        {
            if (writer == null)
            {
                LoggerManager.Error("No stream to serialize to!");
                return 0;
            }
            try
            {
                // TODO ProtoBuf.Serializer.SerializeWithLengthPrefix(writer, obj, ProtoBuf.PrefixStyle.Fixed32);
                return 1;
                //COMPRESSION
                //return GenericSerializer.SerializeSingleObject(obj, writer, true);
            }
            catch (System.Exception ex)
            {
                LoggerManager.Error(ex);
                return 0;
            }
        }

        //---------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Reconstruct an object from a binary file
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static Int32 DeserializeObject<T>(Stream reader, out T Result)
        {
            // Deserialize the data and read it from the instance.
            Result = default(T); // TODO ProtoBuf.Serializer.DeserializeWithLengthPrefix<T>(reader, ProtoBuf.PrefixStyle.Fixed32);
            return 1;
            //COMPRESSION
            //return GenericSerializer.DeserializeSingleObject<T>(reader, out Result);
        }

        /// <summary>
        /// Reconstruct an object from a binary file
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static Int32 DeserializeObject<T>(string path, out T Result)
        {
            try
            {
                DateTime fileReceived = DateTime.Now;
                //Se il file non esistesse il metodo FileUploadCompleted mi restituirebbe sempre false, ma 
                //prima di uscire dal metodo si aspetterebbero 10 secondi. Faccio prima il test. Se il file
                //non esiste è inutile tentare di deserializzarlo.
                if (!File.Exists(path))
                {
                    Result = default(T);
                    return 0;
                }

                while (true)
                {
                    //Check if the file has been completed
                    if (Operations.FileAvailable(path))
                    {
                        using (FileStream fs = new FileStream(path, FileMode.Open))
                            return DeserializeObject<T>(fs, out Result);
                    }

                    // Calculate the elapsed time and stop if the maximum retry period has been reached.
                    if (DateTime.Now - fileReceived > MaximumRetryPeriod)
                    {
                        LoggerManager.GetInstance().Write("XMLSerialization -> DeserializeObject : " + string.Format("The file \"{0}\" could not be processed.", path), LoggerLevel.Warning, LoggerTypes.Mail);
                        break;
                    }
                    System.Threading.Thread.Sleep(RetryDelay);
                }
                Result = default(T);
                return 0;
            }
            catch (System.Exception ex)
            {
                LoggerManager.Error(ex);
                Result = default(T);
                return 0;
            }

        }
    }

    //------------------------------------------------------------------------------------------------------------------------

    //Da provare per la compressione

    static class StreamPressor
    {
        public static MemoryStream Decompress(MemoryStream InputStream)
        {
            return Press(InputStream, System.IO.Compression.CompressionMode.Decompress);
        }
        public static MemoryStream Decompress(byte[] InputArray)
        {
            using (MemoryStream InputStream = new MemoryStream(InputArray))
                return Press(InputStream, System.IO.Compression.CompressionMode.Decompress);
        }
        public static MemoryStream Compress(MemoryStream InputStream)
        {
            return Press(InputStream, System.IO.Compression.CompressionMode.Compress);
        }
        public static MemoryStream Compress(byte[] InputArray)
        {
            using (MemoryStream InputStream = new MemoryStream(InputArray))
                return Press(InputStream, System.IO.Compression.CompressionMode.Compress);
        }

        private static MemoryStream Press(MemoryStream InputStream, System.IO.Compression.CompressionMode Mode)
        {
            MemoryStream OutputStream = new MemoryStream();
            using (System.IO.Compression.DeflateStream ds = new System.IO.Compression.DeflateStream(InputStream, Mode))
            {
                ds.CopyTo(OutputStream);
            }
            return OutputStream;
        }
        public static void CopyTo(this Stream input, Stream output)
        {
            const int SIZE = 1024;
            byte[] buffer = new byte[SIZE]; // Fairly arbitrary size
            int bytesRead;
            while ((bytesRead = input.Read(buffer, 0, SIZE)) > 0)
            {
                output.Write(buffer, 0, bytesRead);
            }
        }
    }

    class GenericSerializer
    {
        public static Int32 SerializeSingleObject<T>(T t, Stream stream, bool Compressing)
        {
            Int32 Size = 1;
            if (Compressing)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    // TODO ProtoBuf.Serializer.Serialize<T>(ms, t);
                    using (MemoryStream ms2 = StreamPressor.Compress(ms))
                    {
                        stream.WriteByte(1);
                        Size = (int)ms2.Length;
                        stream.Write(BitConverter.GetBytes(Size), 0, 4);
                        ms2.CopyTo(stream);
                        stream.Flush();
                    }
                }
            }
            else
            {
                // TODO ProtoBuf.Serializer.SerializeWithLengthPrefix<T>(stream, t, ProtoBuf.PrefixStyle.Fixed32);
            }
            return Size;
        }

        public static Int32 DeserializeSingleObject<T>(Stream stream, out T t)
        {
            Int32 Size = 1;
            try
            {
                int BlockType = stream.ReadByte();
                if (BlockType == 1)
                {
                    byte[] buffer = new byte[4];
                    stream.Read(buffer, 0, 4);
                    Size = BitConverter.ToInt32(buffer, 0);
                    buffer = new byte[Size];
                    stream.Read(buffer, 0, buffer.Length);
                    using (MemoryStream ms = StreamPressor.Decompress(buffer))
                        t = default(T); // TODO t = ProtoBuf.Serializer.Deserialize<T>(ms);
                }
                else
                {
                    t = default(T); // TODO t = ProtoBuf.Serializer.DeserializeWithLengthPrefix<T>(stream, ProtoBuf.PrefixStyle.Fixed32);
                }
            }
            catch (Exception)
            {
                t = default(T);
            }
            return Size;
        }
    }

    //------------------------------------------------------------------------------------------------------------------------

}
