using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using ProtoBuf;

namespace SharedDataStore
{
    [DataContract]
    [Serializable]
    //[KnownType(typeof(UNITS_MacAddress))]
    [KnownType(typeof(Binary_MacAddress))]
    [KnownType(typeof(ASCII_MacAddress))]
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    //[ProtoInclude(100, typeof(UNITS_MacAddress))]
    [ProtoInclude(200, typeof(Binary_MacAddress))]
    [ProtoInclude(300, typeof(ASCII_MacAddress))]
    //public abstract class MacAddress
    public class MacAddress : IEquatable<MacAddress>
    {
        public MacAddress()
        {
            Indirizzo = null;
        }
        public MacAddress(byte[] array)
        {
            Indirizzo = new byte[array.Length];
            Array.Copy(array, Indirizzo, array.Length);
        }
        public MacAddress(string IDTLT)
        {
            Indirizzo = ConvertIDTLT2MAC(IDTLT);
        }

        [DataMember]
        public byte[] Indirizzo { get; set; }

        public string AsIDTLT
        {
            get
            {
                return ConvertMAC2IDTLT();
            }
            //private set { }                      //Questa set dovrebbe servire per protobuf
            private set                          //Questa set dovrebbe servire per protobuf
            {
                throw new InvalidOperationException(); //[csharpsquid:S3237] "value" parameters should be used
            }
        }

        public override string ToString()
        {
            StringBuilder hex = new StringBuilder(Indirizzo.Length * 2);
            foreach (byte b in Indirizzo)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        protected virtual string ConvertMAC2IDTLT()
        {
            return ConvertFromMACWithUNITS(Indirizzo);
        }

        protected virtual byte[] ConvertIDTLT2MAC(string LDN)
        {
            return ConvertFromLDNWithUNITS(LDN);
        }

        const string HexAlphabet = "0123456789ABCDEF";

        public static string ConvertFromMACWithUNITS(byte[] Indirizzo)
        {
            int mid = (Indirizzo[1] << 8) | (Indirizzo[0]);
            StringBuilder sb = new StringBuilder(16);
            sb.Append((char)(((mid >> 10) & 0x1F) + 64));
            sb.Append((char)(((mid >> 5) & 0x1F) + 64));
            sb.Append((char)((mid & 0x1F) + 64));
            sb.Append('*');

            sb.Append(HexAlphabet[Indirizzo[7] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[7] & 0xF]);
            sb.Append(HexAlphabet[Indirizzo[6] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[6] & 0xF]);
            sb.Append(HexAlphabet[Indirizzo[5] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[5] & 0xF]);
            sb.Append(HexAlphabet[Indirizzo[4] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[4] & 0xF]);
            sb.Append(HexAlphabet[Indirizzo[3] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[3] & 0xF]);
            sb.Append(HexAlphabet[Indirizzo[2] >> 4]);
            sb.Append(HexAlphabet[Indirizzo[2] & 0xF]);
            return sb.ToString();
        }

        public static readonly IReadOnlyList<int> HexValue = new List<int> { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F }.AsReadOnly();

        public static byte[] ConvertFromLDNWithUNITS(string LDN)
        {
            if (LDN == null || LDN.Trim().Length != 16)
                return new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 };

            byte[] __s = Encoding.ASCII.GetBytes(LDN.ToUpper());
            byte[] __d = new byte[8];
            UInt16 __mid = (UInt16)(((((__s[0] - 64) << 5) | (__s[1] - 64)) << 5) | (__s[2] - 64));
            __d[0] = (byte)(__mid);
            __d[1] = (byte)(__mid >> 8);
            __d[2] = (byte)(HexValue[__s[14] - 0x30] << 4 | HexValue[__s[15] - 0x30]);
            __d[3] = (byte)(HexValue[__s[12] - 0x30] << 4 | HexValue[__s[13] - 0x30]);
            __d[4] = (byte)(HexValue[__s[10] - 0x30] << 4 | HexValue[__s[11] - 0x30]);
            __d[5] = (byte)(HexValue[__s[8] - 0x30] << 4 | HexValue[__s[9] - 0x30]);
            __d[6] = (byte)(HexValue[__s[6] - 0x30] << 4 | HexValue[__s[7] - 0x30]);
            __d[7] = (byte)(HexValue[__s[4] - 0x30] << 4 | HexValue[__s[5] - 0x30]);
            return __d;
        }

        #region Codice usato in assenza della AnagraficaMeter per distinguere due MAC Address
        //Da usare anche da parte del Receiving service??
        public override int GetHashCode()
        {
            if (Indirizzo == null || Indirizzo.Length == 0)
                return 0;
            int hash = 0;
            foreach (byte item in Indirizzo)
            {
                hash = (hash << 3) | (hash >> (29)) ^ item;
            }
            return hash;
        }

        public override bool Equals(object obj) => this == (obj as MacAddress);

        public virtual bool Equals(MacAddress other) => this == other;

        public static bool operator ==(MacAddress a, MacAddress b)
        {
            // If both are null, or both are same instance, return true.
            if (System.Object.ReferenceEquals(a, b))
                return true;

            // If one is null, but not both, return false.
            if (((object)a == null) || ((object)b == null))
                return false;

            // Return true if the fields match:
            return Enumerable.SequenceEqual(a.Indirizzo, b.Indirizzo);
        }

        public static bool operator !=(MacAddress a, MacAddress b) => !(a == b);

        #endregion
    }
    /*
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    [Serializable]
    public class UNITS_MacAddress : MacAddress
    {
        public UNITS_MacAddress(byte[] array) : base(array) { }
        public UNITS_MacAddress(string idtlt) : base(idtlt) { }

        protected override string ConvertMAC2IDTLT()
        {
            return ConvertFromMAC(Indirizzo);
        }

        protected override byte[] ConvertIDTLT2MAC(string LDN)
        {
            return ConvertFromLDN(LDN);
        }

        public static string ConvertFromMAC(byte[] Indirizzo)
        {
            int mid = (Indirizzo[1] << 8) | (Indirizzo[0]);
            StringBuilder sb = new StringBuilder(16);
            sb.Append((char)(((mid >> 10) & 0x1F) + 64));
            sb.Append((char)(((mid >> 5) & 0x1F) + 64));
            sb.Append((char)((mid & 0x1F) + 64));
            sb.Append('*');

            string HexAlphabet = "0123456789ABCDEF";
            sb.Append(HexAlphabet[(int)(Indirizzo[7] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[7] & 0xF)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[6] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[6] & 0xF)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[5] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[5] & 0xF)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[4] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[4] & 0xF)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[3] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[3] & 0xF)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[2] >> 4)]);
            sb.Append(HexAlphabet[(int)(Indirizzo[2] & 0xF)]);
            return sb.ToString();
        }

        public static byte[] ConvertFromLDN(string LDN)
        {
            if (LDN == null || LDN.Trim().Length != 16)
                return new byte[] { 0, 0, 0, 0, 0, 0, 0, 0 };

            byte[] __s = Encoding.ASCII.GetBytes(LDN.ToUpper());
            byte[] __d = new byte[8];
            UInt16 __mid = (UInt16)(((((__s[0] - 64) << 5) | (__s[1] - 64)) << 5) | (__s[2] - 64));
            __d[0] = (byte)(__mid);
            __d[1] = (byte)(__mid >> 8);
            int[] HexValue = new int[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F }; //Rendere statica in ByteStringHelper?
            __d[2] = (byte)(HexValue[__s[14] - 0x30] << 4 | HexValue[__s[15] - 0x30]);
            __d[3] = (byte)(HexValue[__s[12] - 0x30] << 4 | HexValue[__s[13] - 0x30]);
            __d[4] = (byte)(HexValue[__s[10] - 0x30] << 4 | HexValue[__s[11] - 0x30]);
            __d[5] = (byte)(HexValue[__s[8] - 0x30] << 4 | HexValue[__s[9] - 0x30]);
            __d[6] = (byte)(HexValue[__s[6] - 0x30] << 4 | HexValue[__s[7] - 0x30]);
            __d[7] = (byte)(HexValue[__s[4] - 0x30] << 4 | HexValue[__s[5] - 0x30]);
            return __d;
        }
    }
    */
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    [Serializable]
    public class Binary_MacAddress : MacAddress
    {
        public Binary_MacAddress(byte[] array) : base(array) { }

        protected override string ConvertMAC2IDTLT()
        {
            return ToString();
        }

        protected override byte[] ConvertIDTLT2MAC(string LDN)
        {
            //StringToByteArray
            int NumberChars = LDN.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(LDN.Substring(i, 2), 16);
            return bytes;
        }
    }

    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    [Serializable]
    public class ASCII_MacAddress : MacAddress
    {
        public ASCII_MacAddress(byte[] array) : base(array) { }

        protected override string ConvertMAC2IDTLT()
        {
            return Encoding.ASCII.GetString(Indirizzo);
        }

        protected override byte[] ConvertIDTLT2MAC(string LDN)
        {
            return Encoding.ASCII.GetBytes(LDN);
        }
    }


    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    [DataContract]
    [Serializable]
    public class CustomMacAddress : MacAddress
    {
        public CustomMacAddress(byte[] array) : base(array) { }

        protected override string ConvertMAC2IDTLT()
        {
            return "AXI" + ToString();
        }

        protected override byte[] ConvertIDTLT2MAC(string LDN)
        {
            string ldnToConvert = LDN.Substring(2, LDN.Length - 3);
            //StringToByteArray
            int NumberChars = ldnToConvert.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(ldnToConvert.Substring(i, 2), 16);
            return bytes;
        }
    }
}
