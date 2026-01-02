using System;
using System.IO;

namespace PersistentStore.FileStore
{
    public class StreamSerializationProtoBuffer : StreamSerialization
    {
        public int LastReceivedSize { get; protected set; }
        public int LastSentSize { get; protected set; }

        protected override bool SpecificDeSerialization<T>(Stream reader, out T obj)
        {
            if (ProtoBuf.Serializer.TryReadLengthPrefix(reader, ProtoBuf.PrefixStyle.Fixed32, out int n))
            {
                byte[] buffer = ReadExact(reader, n);
                obj = ProtoBuf.Serializer.Deserialize<T>(new ReadOnlyMemory<byte>(buffer));
                LastReceivedSize = n + 4;
                return true;
            }
            else
            {
                obj = default;
                return false;
            }
        }

        protected override bool SpecificSerialization<T>(Stream writer, T obj)
        {
            if (writer.CanSeek)
            {
                long x = writer.Position;
                ProtoBuf.Serializer.SerializeWithLengthPrefix(writer, obj, ProtoBuf.PrefixStyle.Fixed32);
                x = writer.Position - x;
                LastSentSize = (Int32)x;
            }
            else
            {
                ProtoBuf.Serializer.SerializeWithLengthPrefix(writer, obj, ProtoBuf.PrefixStyle.Fixed32);
                LastSentSize = -1;
            }
            return true;
        }

        public static byte[] ReadExact(Stream ss, int n)
        {
            byte[] result = new byte[n];
            int i = 0;
            while (i < n)
            {
                int d = ss.ReadAsync(result, i, n - i).Result;
                if (d == 0)
                    throw new IOException("Mancano byte sullo stream");
                i += d;
            }
            return result;
        }
    }
}
