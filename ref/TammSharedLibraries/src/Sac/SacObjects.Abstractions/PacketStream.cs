using System;
using System.IO;

namespace SACObjects.Abstractions
{
    public class PacketStream : MemoryStream
    {
        public enum Endianness
        {
            LittleEndian,
            BigEndian
        }

        public Endianness DefaultEndianess { get; set; }

        /// <summary>
        /// Crea una istanza non scrivibile associata al <paramref name="source"/> specificato.
        /// </summary>
        /// <param name="source">Il byte array sorgente</param>
        public PacketStream(byte[] source, Endianness endianess = Endianness.LittleEndian) : this(source, 0, source.Length, endianess)
        { }

        /// <summary>
        /// Crea una istanza non scrivibile associata al <paramref name="source"/> specificato.
        /// </summary>
        /// <param name="source">Il byte array sorgente</param>
        /// <param name="index">La posizione iniziale nel byte array</param>
        /// <param name="count">Il numero di bytes leggibili</param>
        public PacketStream(byte[] source, int index, int count, Endianness endianess = Endianness.LittleEndian) : base(source, index, count, false)
        {
            DefaultEndianess = endianess;
        }

        public float ReadFloat()
        {
            return ReadFloat(DefaultEndianess);
        }
        public float ReadFloat(Endianness endian)
        {
            byte[] buffer = ReadBytes(sizeof(float));
            if (endian == Endianness.BigEndian)
                Array.Reverse(buffer);
            return BitConverter.ToSingle(buffer, 0);
        }

        public UInt32 ReadUInt32()
        {
            return ReadUInt32(DefaultEndianess);
        }
        public UInt32 ReadUInt32(Endianness endian)
        {
            Span<byte> buffer = new Span<byte>(ReadBytes(sizeof(UInt32)));
            return endian == Endianness.BigEndian
                ? System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(buffer)
                : System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(buffer);
        }
        public Int32 ReadInt32()
        {
            return ReadInt32(DefaultEndianess);
        }
        public Int32 ReadInt32(Endianness endian)
        {
            Span<byte> buffer = new Span<byte>(ReadBytes(sizeof(Int32)));
            return endian == Endianness.BigEndian
                ? System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(buffer)
                : System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(buffer);
        }

        public UInt32 ReadUInt24()
        {
            return ReadUInt24(DefaultEndianess);
        }
        public UInt32 ReadUInt24(Endianness endian)
        {
            //Predispongo un buffer in LittleEndian
            byte[] buffer = new byte[4];
            if (endian == Endianness.LittleEndian)
            {
                buffer[0] = (byte)ReadByte();
                buffer[1] = (byte)ReadByte();
                buffer[2] = (byte)ReadByte();
                buffer[3] = 0;
            }
            else
            {
                buffer[0] = 0;
                buffer[1] = (byte)ReadByte();
                buffer[2] = (byte)ReadByte();
                buffer[3] = (byte)ReadByte();
            }
            return System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(buffer);
        }
        public Int32 ReadInt24()
        {
            return ReadInt24(DefaultEndianess);
        }
        public Int32 ReadInt24(Endianness endian)
        {
            //Predispongo un buffer in LittleEndian
            byte[] buffer = new byte[4];
            if (endian == Endianness.LittleEndian)
            {
                buffer[0] = (byte)ReadByte();
                buffer[1] = (byte)ReadByte();
                buffer[2] = (byte)ReadByte();
            }
            else
            {
                buffer[2] = (byte)ReadByte();
                buffer[1] = (byte)ReadByte();
                buffer[0] = (byte)ReadByte();
            }
            buffer[3] = (byte)(((buffer[2] & 128) > 0) ? 255 : 0);
            return System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(buffer);
        }

        public UInt16 ReadUInt16()
        {
            return ReadUInt16(DefaultEndianess);
        }
        public UInt16 ReadUInt16(Endianness endian)
        {
            Span<byte> buffer = new Span<byte>(ReadBytes(sizeof(UInt16)));
            return endian == Endianness.BigEndian
                ? System.Buffers.Binary.BinaryPrimitives.ReadUInt16BigEndian(buffer)
                : System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(buffer);
        }
        public Int16 ReadInt16()
        {
            return ReadInt16(DefaultEndianess);
        }
        public Int16 ReadInt16(Endianness endian)
        {
            Span<byte> buffer = new Span<byte>(ReadBytes(sizeof(Int16)));
            return endian == Endianness.BigEndian
                ? System.Buffers.Binary.BinaryPrimitives.ReadInt16BigEndian(buffer)
                : System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(buffer);
        }

        public byte ReadUByte()
        {
            int v = ReadByte();
            if (v == -1)
                throw new EndOfStreamException();
            return (byte)v;
        }
        public sbyte ReadSByte()
        {
            int v = ReadByte();
            if (v == -1)
                throw new EndOfStreamException();
            return (sbyte)v;
        }

        /// <summary>
        /// Legge un array di bytes della lunghezza richiesta
        /// </summary>
        /// <param name="fieldSize">Numero di byte da leggere</param>
        /// <returns>L'array letto</returns>
        public byte[] ReadBytes(int fieldSize)
        {
            byte[] Buf = new byte[fieldSize];
            if (Read(Buf, 0, fieldSize) != fieldSize)
                throw new EndOfStreamException();
            return Buf;
        }

        /// <summary>
        /// Legge un array di bytes svuotando il buffer
        /// </summary>
        /// <param name="fieldSize">Numero di byte da lasciare nel buffer</param>
        /// <returns>L'array letto</returns>
        public byte[] ReadAllRemainingBytes(int leaving = 0)
        {
            int size = (int)(Length - Position - leaving);
            return ReadBytes(size);

        }
        /// <summary>
        /// Legge un array di bytes e ne rovescia l'ordine
        /// </summary>
        /// <param name="fieldSize">Numero di bytesda leggere</param>
        /// <returns>L'array di byte rovesciato</returns>
        public byte[] ReadReversedBytes(int fieldSize)
        {
            byte[] Buf = ReadBytes(fieldSize);
            Array.Reverse(Buf);
            return Buf;
        }

        public void SkipBytes(int fieldSize)
        {
            Seek(fieldSize, SeekOrigin.Current);
        }
    }
}
