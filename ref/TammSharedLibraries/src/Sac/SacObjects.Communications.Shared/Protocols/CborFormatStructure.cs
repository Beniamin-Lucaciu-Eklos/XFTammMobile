using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SacObjects.Communications.Common
{
    public class CborFormatStructure
    {

        public ProtectedHeader ProtectedHeader { get; set; }
        public UnProtectedHeader UnProtectedHeader { get; set; }
        public MessageContent MessageContent { get; set; }

        const int KID = 4;
        const int IDENTIFICATION_ID_TYPE = 2;
        const int DEVICE_TYPE_NUMBER = 3;
        const int PARTIAL_IV = 6;

        public CborFormatStructure(byte[] msg)
        {
            try
            {
                ParseStructure(msg);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        private void ParseStructure(byte[] message)
        {

            //Deserialize CBOR using CborReader
            CborReader reader = new CborReader(message);

            //Start reading the COSE array
            reader.ReadStartArray();

            //Read the protected header as a byte string
            ProtectedHeader = new ProtectedHeader
            {
                ProtectedHeaderFrame = reader.ReadByteString()
            };

            //Read unprotected header,
            UnProtectedHeader = new UnProtectedHeader
            {
                UnprotectedHeaderFrame = CborReaderOutils.ReadReaderOutils(reader)
            };

            //End reading the unprotected header map
            reader.ReadEndMap();

            //Read Message Content
            MessageContent = new MessageContent
            {
                MessageContentFrame = reader.ReadByteString()
            };

            //End the COSE array
            reader.ReadEndArray();

            ParseUnprotectedHeader(UnProtectedHeader);
        }

        public static void ParseUnprotectedHeader(UnProtectedHeader unprotectedHeader)
        {
            //Extract necessary fields from the unprotected header
            unprotectedHeader.PartialIV = unprotectedHeader.UnprotectedHeaderFrame.ContainsKey(PARTIAL_IV) ? unprotectedHeader.UnprotectedHeaderFrame[PARTIAL_IV] as byte[]
                : throw new Exception("PARTIAL_IV not found in unprotected header");

            if (!unprotectedHeader.UnprotectedHeaderFrame.ContainsKey(KID))
                throw new Exception("KID not found in unprotected header");

            //KID is a dictionary that contains IDENTIFICATION_ID_TYPE and DEVICE_TYPE_NUMBER
            Dictionary<int, object> kid = unprotectedHeader.UnprotectedHeaderFrame[KID] as Dictionary<int, object> ?? throw new Exception("Invalid KID structure in unprotected header");
            unprotectedHeader.IdentiIdType = kid.ContainsKey(IDENTIFICATION_ID_TYPE) ? kid[IDENTIFICATION_ID_TYPE] as int? : throw new Exception("IDENTIFICATION_ID_TYPE not found in KID");

            unprotectedHeader.DeviceTypeNumber = kid.ContainsKey(DEVICE_TYPE_NUMBER) ? kid[DEVICE_TYPE_NUMBER] as byte[] : throw new Exception("DEVICE_TYPE_NUMBER not found in KID");
        }

    }

    #region Class

    public class ProtectedHeader
    {
        public byte[] ProtectedHeaderFrame { get; set; }
        public string Alg { get; set; } = "Encrypt0";
    }

    public class UnProtectedHeader
    {
        public Dictionary<int, object> UnprotectedHeaderFrame { get; set; }
        //public int ProtocolIdentification { get; set; }
        //public int ProtocolRevision { get; set; }
        public int? IdentiIdType { get; set; }
        public byte[] DeviceTypeNumber { get; set; }
        public byte[] PartialIV { get; set; }
    }

    public class MessageContent
    {
        public byte[] MessageContentFrame { get; set; }
        public byte[] EncryptedPlaintext { get; set; }
        public byte[] Timestamp { get; set; }
        public byte RSSI { get; set; }
    }

    public static class CborReaderOutils
    {
        public static Dictionary<int, object> ReadReaderOutils(CborReader reader)
        {
            int? mapLength = reader.ReadStartMap();  // Start reading map
            Dictionary<int, object> unprotectedHeader = new Dictionary<int, object>();
            for (int i = 0; i < mapLength; i++)
            {
                int key = reader.ReadInt32();  // Map keys are integers
                object value;

                CborReaderState state = reader.PeekState();
                switch (reader.PeekState())
                {
                    case CborReaderState.ByteString:
                        value = reader.ReadByteString();
                        break;
                    case CborReaderState.UnsignedInteger:
                        value = reader.ReadUInt32();
                        break;
                    case CborReaderState.NegativeInteger:
                        value = reader.ReadInt32();
                        break;
                    case CborReaderState.DoublePrecisionFloat:
                        value = reader.ReadDouble();
                        break;
                    case CborReaderState.StartMap:
                        value = ReadCBorMap(reader);
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported nested CBOR map value type.");
                }

                unprotectedHeader[key] = value;
            }
            return unprotectedHeader;
        }

        private static object ReadCBorMap(CborReader reader)
        {
            //Handle nested maps by recursively reading the map
            int? nestedMapLength = reader.ReadStartMap();
            Dictionary<int, object> nestedMap = new Dictionary<int, object>();
            for (int j = 0; j < nestedMapLength; j++)
            {
                int nestedKey = reader.ReadInt32();  // Map keys are integers
                object nestedValue = null;
                switch (reader.PeekState())
                {

                    case CborReaderState.ByteString:
                        nestedValue = reader.ReadByteString();
                        break;
                    case CborReaderState.UnsignedInteger:
                        nestedValue = reader.ReadInt32();
                        break;
                    case CborReaderState.NegativeInteger:
                        nestedValue = reader.ReadInt32();
                        break;
                    case CborReaderState.DoublePrecisionFloat:
                        nestedValue = reader.ReadDouble();
                        break;
                }
                nestedMap[nestedKey] = nestedValue;
            }
            reader.ReadEndMap();
            return nestedMap;  // Store the nested map as the value
        }
    }

    #endregion
}
