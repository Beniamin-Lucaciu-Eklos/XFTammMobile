using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class StreamExtensions
{
    public static Stream ToStream(this string value)
    {
        var stream = new MemoryStream();
        
        var streamWriter = new StreamWriter(stream);
        
        streamWriter.Write(value);
        
        streamWriter.Flush();
        
        stream.Seek(0, SeekOrigin.Begin);

        return stream;
    }

    public static string ToString(this Stream stream)
    {
        stream.Seek(0, SeekOrigin.Begin);
        
        var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    public static byte[] ToArray(this Stream stream)
    {
        if (stream is MemoryStream)
            return ((MemoryStream)stream).ToArray();
        else
        {
            MemoryStream ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
    }

    public static MemoryStream Clone(this MemoryStream stream)
    {
        MemoryStream openedStream = new MemoryStream(stream.ToArray());
        return openedStream;
    }
}
