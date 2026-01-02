using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm;

namespace TammMobile.Comm.Enigma.Types
{
    public abstract class QualifiedFieldValue<T> : IReadable, IWriteable, IEquatable<T>
    {
        public QualifiedFieldValue(Stream src, int rawSize)
        {
            RawSize = rawSize;
            ReadFrom(src);
        }

        public int RawSize { get; private set; }

        public byte[] RawValue { get; set; }

        public void ReadFrom(Stream src)
        {
            long position = src.Position;

            // RawValue = src.ReadBytes(RawSize);

            src.Seek(position, SeekOrigin.Begin);
            ReadInnerValues(src);
        }

        protected abstract void ReadInnerValues(Stream src);

        protected abstract void WriteInnerValues(Stream dst);

        public void WriteTo(Stream dst)
        {
            WriteInnerValues(dst);
        }

        public abstract bool Equals(T other);
    }
}
