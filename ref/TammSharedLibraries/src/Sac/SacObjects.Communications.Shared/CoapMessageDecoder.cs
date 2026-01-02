using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SACObjects.Communications
{
    public enum CoapVersion
    {
        UNKNOWN = -1,
        V0 = 0,
        V1 = 1,
        V2 = 2,
        V3 = 3
    }

    public enum CoapType
    {
        UNKNOWN = -1,
        CON = 0,
        NON = 1,
        ACK = 2,
        RST = 3
    }

    public enum CoapMethod
    {
        GET = 1,
        POST = 2,
        PUT = 3,
        DELETE = 4
    }

    public enum CoapOptionType
    {
        UNKNOWN = -1,

        //Codes from rfc7252
        //RESERVED = 0,
        IFMATCH = 1,
        URIHOST = 3,
        ETAG = 4,
        IFNONEMATCH = 5,
        OBSERVE = 6,
        URIPORT = 7,
        LOCATIONPATH = 8,
        URIPATH = 11,
        CONTENTFORMAT = 12,
        MAXAGE = 14,
        URIQUERY = 15,
        ACCEPT = 17,
        LOCATIONQUERY = 20,
        PROXYURI = 35,
        PROXYSCHEME = 39,
        SIZE1 = 60,
        //RESERVED1 = 128,
        //RESERVED2 = 132,
        //RESERVED3 = 136,
        //RESERVED4 = 140,

        //These codes where present on another open source implementation of Coap Messages
        TOKEN = 0x13,
        BLOCK2 = 0x17,
        BLOCK1 = 0x1B,
        SIZE2 = 0x1C,

    }

    public enum CodeClassOption
    {
        Request = 0,
        Successful = 2,
        ClientError = 4,
        ServerError = 5
    }

    public enum CodeDetailOption
    {
        unknown = 0,
        Get = 1,
        Post = 2,
        Put = 3,
        Delete = 4,
    }

    public class CodeOption
    {
        public CodeOption(CodeClassOption codeClassOption, CodeDetailOption codeDetailOption)
        {
            CodeClassOption = codeClassOption;
            CodeDetailOption = codeDetailOption;
        }

        public CodeClassOption CodeClassOption { get; protected set; }
        public CodeDetailOption CodeDetailOption { get; protected set; }  // Detail Of Coap
    }

    public class CoapOption
    {
        public CoapOption(CoapOptionType type, byte[] value)
        {
            OptionType = type;
            OptionValue = value;
        }

        #region [PUBLIC MEMBERS]

        public CoapOptionType OptionType { get; protected set; }
        public byte[] OptionValue { get; protected set; }
        public bool IsValid => (int)OptionType < (65535 + 269);
        

        public bool Repeatable
        {
            get
            {
                switch (OptionType)
                {
                    case CoapOptionType.IFMATCH:
                    case CoapOptionType.ETAG:
                    case CoapOptionType.LOCATIONPATH:
                    case CoapOptionType.URIQUERY:
                    case CoapOptionType.URIPATH:
                    case CoapOptionType.LOCATIONQUERY:
                        return true;
                    default:
                        return false;
                }

            }
        }
        //public bool Critical { get { return IsCritical(OptionType); } }
        //public bool Unsafe { get { return IsUnsafe(OptionType); } }
        //public bool NoCacheKey { get { return IsNoCacheKey(OptionType); } }

        //public long ValueLong { get { return BitConverter.ToInt64(OptionValue, 0); } }
        //public int ValueInt { get { return BitConverter.ToInt32(OptionValue, 0); } }
        //public string ValueString { get { return StringByteHelper.ByteArrayToString(OptionValue); } }
        public string ValueASCIIString => Encoding.ASCII.GetString(OptionValue);

        #region [STATIC METHODS]
        public static CoapOption Create(CoapOptionType type, int val)
        {
            return new CoapOption(type, BitConverter.GetBytes(val));
        }

        public static CoapOption Create(CoapOptionType type, string val)
        {
            return new CoapOption(type, Encoding.ASCII.GetBytes(val));
        }

        public static CoapOption Create(CoapOptionType type, long val)
        {
            return new CoapOption(type, BitConverter.GetBytes(val));
        }

        //public static bool IsRepeatable(CoapOptionType type)
        //{
        //    switch (type)
        //    {
        //        case CoapOptionType.IFMATCH:
        //        case CoapOptionType.ETAG:
        //        case CoapOptionType.LOCATIONPATH:
        //        case CoapOptionType.URIQUERY:
        //        case CoapOptionType.URIPATH:
        //        case CoapOptionType.LOCATIONQUERY:
        //            return true;
        //        default:
        //            return false;
        //    }
        //}

        //public static bool IsCritical(CoapOptionType type)
        //{
        //    switch (type)
        //    {
        //        case CoapOptionType.IFMATCH:
        //        case CoapOptionType.URIHOST:
        //        case CoapOptionType.IFNONEMATCH:
        //        case CoapOptionType.URIPORT:
        //        case CoapOptionType.URIPATH:
        //        case CoapOptionType.URIQUERY:
        //        case CoapOptionType.ACCEPT:
        //        case CoapOptionType.PROXYURI:
        //        case CoapOptionType.PROXYSCHEME:
        //            return true;
        //        default:
        //            return false;
        //    }
        //}

        //public static bool IsUnsafe(CoapOptionType type)
        //{
        //    switch (type)
        //    {
        //        case CoapOptionType.URIHOST:
        //        case CoapOptionType.URIPORT:
        //        case CoapOptionType.URIPATH:
        //        case CoapOptionType.MAXAGE:
        //        case CoapOptionType.URIQUERY:
        //        case CoapOptionType.PROXYURI:
        //        case CoapOptionType.PROXYSCHEME:
        //            return true;
        //        default:
        //            return false;
        //    }
        //}

        //public static bool IsNoCacheKey(CoapOptionType type)
        //{
        //    switch (type)
        //    {
        //        case CoapOptionType.SIZE1:
        //            return true;
        //        default:
        //            return false;
        //    }
        //}

        public static int GetOption4Bits(int value)
        {
            if (value <= 12)
                return value;
            else if (value <= 255 + 13)
                return 13;
            else if (value <= 65535 + 269)
                return 14;
            return -1;
        }

        #endregion

        #region [OVERRIDES]
        public override bool Equals(object obj)
        {
            if (obj is CoapOption)
            {
                return (obj as CoapOption).OptionType == OptionType && (obj as CoapOption).OptionValue.SequenceEqual(OptionValue);
            }
            return false;
        }

        public override int GetHashCode()
        {
            int result = OptionType.GetHashCode();
            foreach (byte item in OptionValue)
            {
                result ^= item.GetHashCode();
            }
            return result;
        }

        #endregion

        #endregion
    }

    public class CoapMessage
    {
        private byte[] _Token;

        #region [PRIVATE METHODS]

        private void InvalidateMessage()
        {
            Version = CoapVersion.UNKNOWN;
            //Instanzio eventuali oggetti nulli per evitare possibili eccezioni ma  preferisco
            //lasciare gli eventuali valori trovati nella speranza di semplificare il debug
            if (_Token == null)
                _Token = new byte[0];
            if (Payload == null)
                Payload = new byte[0];
        }

        private void ParseHeader(byte[] data)
        {
            Version = (CoapVersion)((data[0] & 0xC0) >> 6);
            Type = (CoapType)((data[0] & 0x30) >> 4);

            TKL = data[0] & 0x0F;
            //HeaderClass = (data[1] >> 5) & 0x07;
            //HeaderCode = data[1] & 0x1F;
            CodeOption = new CodeOption((CodeClassOption)((data[1] >> 5) & 0x07), (CodeDetailOption)(data[1] & 0x1F));
            MessageId = (data[2] << 8) | (data[3]);

            //can add here a check for validity and return false when header is not valid
        }

        private int ParseOptions(byte[] data)
        {
            int option_offset = 0;
            int option_length = 0;

            int lastOptionNumber = 0;

            if (data.Length != 0)
            {
                //read options
                while ((option_length = ParseOption(data.Skip(option_offset).ToArray(), ref lastOptionNumber)) != 0)
                {
                    option_offset += option_length;
                }
            }
            return option_offset;
        }

        private int ParseOption(byte[] data, ref int lastOptionNumber)
        {
            //there are no options nor payload
            if (data.Length == 0)
                return 0;
            //found payload delimiter
            if (data[0] == 0xff)
                return 0;

            //first byte contains optiondelta and optionlength
            int delta = data[0] >> 4;
            int length = data[0] & 0x0F;

            int offset_delta = 0;
            int offset_length = 0;

            //if delta = 13 then there is a 1 byte extension
            if (delta == 0x0D)
            {
                delta = data[1] + 13;
                offset_delta = 1;
            }
            //if delta = 14 there there is a 2 byte extension in network byte order
            else if (delta == 0x0E)
            {
                delta = ((data[1] << 8) | (data[2])) + 269;
                offset_delta = 2;
            }

            delta = delta + lastOptionNumber;
            //no delta extensions

            if (length == 0x0D)
            {
                length = data[1 + offset_delta] + 13;
                offset_length = 1;
            }
            else if (length == 0x0E)
            {
                length = ((data[1 + offset_delta] << 8) | (data[2 + offset_delta])) + 269;
                offset_length = 2;
            }

            CoapOptionType opt_type = (CoapOptionType)delta;
            lastOptionNumber = delta;

            CoapOption opt = new CoapOption(opt_type, data.Skip(1 + offset_length + offset_delta).Take(length).ToArray());

            Options.Add(opt);

            return 1 + offset_length + offset_delta + length;
        }

        #endregion

        #region [PUBLIC MEMBERS]

        public int TKL
        {
            get { return _Token.Length; }
            set
            {
                if (value > 8)
                    InvalidateMessage();
                _Token = new byte[value];
            }
        }

        public byte[] Token
        {
            get { return _Token; }
            set
            {
                if (value != null && value.Length > 8)
                    InvalidateMessage();
                _Token = value.ToArray();  //Faccio una copia per essere sicuro che non vengaa modificato per sbaglio
            }
        }

        public CoapVersion Version { get; set; }
        public CoapType Type { get; set; }
        public CodeOption CodeOption { get; set; }
        //public int HeaderCode { get; set; }
        public int MessageId { get; set; }
        public byte[] Payload { get; set; }
        public List<CoapOption> Options { get; private set; } = new List<CoapOption>();

        public void AddOption(CoapOption option)
        {
            Options.Add(option);
            //Keep options in order by type
            Options = Options.OrderBy(q => q.OptionType).ToList();
        }

        public byte[] Encode()
        {
            List<byte> res = new List<byte>
            {
                (byte)(((int)Version << 6) | ((int)(Type) << 4) | TKL),
                //(byte)((HeaderClass << 5) | HeaderCode),
                (byte)(((int)CodeOption.CodeClassOption << 5) | (int)CodeOption.CodeDetailOption),
                (byte)(MessageId >> 8),
                (byte)(MessageId & 0xff)
            };
            res.AddRange(Token);

            int lastOptionNumber = 0;

            foreach (CoapOption opt in Options)
            {
                int opt_num = (int)opt.OptionType;
                int opt_delta = opt_num - lastOptionNumber;
                int opt_four_bits = CoapOption.GetOption4Bits(opt_delta);

                int opt_len = opt.OptionValue.Length;
                int len_four_bits = CoapOption.GetOption4Bits(opt_len);

                byte option_header = (byte)((opt_four_bits << 4) | (len_four_bits));
                res.Add(option_header);

                if (opt_four_bits == 13)
                {
                    res.Add((byte)(opt_delta - 13));
                }
                else if (opt_four_bits == 14)
                {
                    res.Add((byte)((opt_delta - 269) >> 8));
                    res.Add((byte)((opt_delta - 269) & 0xff));
                }

                if (len_four_bits == 13)
                {
                    res.Add((byte)(opt_len - 13));
                }
                else if (len_four_bits == 14)
                {
                    res.Add((byte)((opt_len - 269) >> 8));
                    res.Add((byte)((opt_len - 269) & 0xff));
                }

                res.AddRange(opt.OptionValue);
                lastOptionNumber = opt_num;

            }
            if (!(Payload == null || Payload.Length == 0))
            {
                res.Add(0xff);
                res.AddRange(Payload);
            }


            return res.ToArray();
        }

        //public byte[] Encode()
        //{
        //    byte[] encode = CreateEncode();
        //    if (!(Payload == null || Payload.Length == 0))
        //        return encode.Concat(Payload).ToArray();
        //    return encode;
        //}

        //public byte[] CreateEncode()
        //{
        //    List<byte> res = new List<byte>
        //    {
        //        (byte)(((int)Version << 6) | ((int)(Type) << 4) | TKL),
        //        //res.Add((byte)((HeaderClass << 5) | HeaderCode));
        //        (byte)(((int)(CodeOption.CodeClassOption) << 5) | (int)(CodeOption.CodeDetailOption)),
        //        (byte)(MessageId >> 8),
        //        (byte)(MessageId & 0xff)
        //    };
        //    res.AddRange(Token);

        //    int lastOptionNumber = 0;

        //    foreach (CoapOption opt in Options)
        //    {
        //        int opt_num = (int)opt.OptionType;
        //        int opt_delta = opt_num - lastOptionNumber;
        //        int opt_four_bits = CoapOption.GetOption4Bits(opt_delta);

        //        int opt_len = opt.OptionValue.Length;
        //        int len_four_bits = CoapOption.GetOption4Bits(opt_len);

        //        byte option_header = (byte)((opt_four_bits << 4) | (len_four_bits));
        //        res.Add(option_header);

        //        if (opt_four_bits == 13)
        //        {
        //            res.Add((byte)(opt_delta - 13));
        //        }
        //        else if (opt_four_bits == 14)
        //        {
        //            res.Add((byte)((opt_delta - 269) >> 8));
        //            res.Add((byte)((opt_delta - 269) & 0xff));
        //        }

        //        if (len_four_bits == 13)
        //        {
        //            res.Add((byte)(opt_len - 13));
        //        }
        //        else if (len_four_bits == 14)
        //        {
        //            res.Add((byte)((opt_len - 269) >> 8));
        //            res.Add((byte)((opt_len - 269) & 0xff));
        //        }

        //        res.AddRange(opt.OptionValue);
        //        lastOptionNumber = opt_num;

        //    }
        //    res.Add(0xFF);

        //    return res.ToArray();
        //}

        public bool IsValid()
        {
            HashSet<CoapOptionType> options = new HashSet<CoapOptionType>();
            foreach (CoapOption opt in Options.Where(q => !q.Repeatable))
            {
                if (!options.Add(opt.OptionType))
                    return false;
            }
            return
                   Enum.IsDefined(typeof(CoapVersion), Version)     //Valid Version
                && Enum.IsDefined(typeof(CoapType), Type)           //Valid Type
                && Version != CoapVersion.UNKNOWN                   //NOT UNKNOWN Version
                && Type != CoapType.UNKNOWN                         //NOT UNKNOWN Type
                && Options.All(q => q.IsValid);                     //Every option is valid
        }

        #endregion

        #region [CONSTRUCTORS]

        public CoapMessage(byte[] msg)
        {
            try
            {
                ParseHeader(msg);
                Array.Copy(msg, 4, Token, 0, Token.Length);
                int options_bytes = ParseOptions(msg.Skip(4 + TKL).ToArray());
                Payload = msg.Skip(4 + TKL + options_bytes + 1).ToArray();
            }
            catch (Exception)
            {
                //if any error happen invalidate packet
                InvalidateMessage();
            }
        }

        public CoapMessage()
        {
            _Token = new byte[0];
            Version = CoapVersion.UNKNOWN;
            CodeOption = new CodeOption(CodeClassOption.Request, CodeDetailOption.unknown);
            Type = CoapType.UNKNOWN;
            Payload = new byte[0];
        }

        #endregion
    }

    public class CoapMessageManager
    {
        public static CoapMessage Decode(byte[] msg)
        {
            return new CoapMessage(msg);
        }

        public static byte[] Encode(CoapMessage msg)
        {
            return msg.Encode();
        }

        public static bool IsValid(CoapMessage msg)
        {
            return msg.IsValid();
        }
    }
}
