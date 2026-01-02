using SlimCryptoLib2;
using SlimCryptoLib2.CipherObjects;
using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Communications
{
    public class CborFormatStructure
    {

        public ProtectedHeader ProtectedHeader { get; set; }
        public byte[] Nonce { get; set; }
        public UnProtectedHeader UnProtectedHeader { get; set; }
        public PlaintextMsg PlaintextM { get; set; }

        public byte[] CipherWithTag { get; set; }

        //public Command Command { get; set; }

        public byte[] Command { get; set; } = new byte[] { 0x80 }; // Simple Ack
        public byte[] Tek { get; set; }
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
            CborReaderWriterOutils.ParseCborData(reader, out Dictionary<int, object> UnpHeader);
            UnProtectedHeader = new UnProtectedHeader
            {
                UnprotectedHeaderFrame = UnpHeader,
            };

            //Read Plaintext Content
            PlaintextM = new PlaintextMsg
            {
                Plaintext = reader.ReadByteString()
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
            unprotectedHeader.IdentiIdType = kid.ContainsKey(IDENTIFICATION_ID_TYPE) ? kid[IDENTIFICATION_ID_TYPE] as ulong? : throw new Exception("IDENTIFICATION_ID_TYPE not found in KID");

            unprotectedHeader.DeviceTypeNumber = kid.ContainsKey(DEVICE_TYPE_NUMBER) ? kid[DEVICE_TYPE_NUMBER] as byte[] : throw new Exception("DEVICE_TYPE_NUMBER not found in KID");
        }

        #region Encrypt / Decrypt

        public static byte[] ComposeCborNonce(UnProtectedHeader unprotectedHeader)
        {
            //Assemble the Nonce
            byte[] nonce = new byte[13];
            nonce[0] = (byte)unprotectedHeader.IdentiIdType;
            Array.Copy(unprotectedHeader.DeviceTypeNumber, 0, nonce, 1, 6);
            Array.Copy(unprotectedHeader.PartialIV, 0, nonce, 7, 6);

            return nonce;
        }

        public static byte[] DecryptCBorDatagram(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        {
            byte[] aad = EncodeCBorWriter(CborStructure, nonce, key);

            CcmBlockCipher cipher = CipherInit(nonce, key, aad, false);
            byte[] plaintext = new byte[cipher.GetOutputSize(CborStructure.PlaintextM.Plaintext.Length)];
            int len = cipher.ProcessBytes(CborStructure.PlaintextM.Plaintext, 0, CborStructure.PlaintextM.Plaintext.Length, plaintext, 0);
            cipher.DoFinal(plaintext, len);

            return plaintext;
        }

        public static byte[] EncryptCBorDatagram(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        {
            byte[] aad = EncodeCBorWriter(CborStructure, nonce, key);
            CcmBlockCipher cipher = CipherInit(nonce, key, aad, true);
            byte[] ciphertext = new byte[cipher.GetOutputSize(CborStructure.Command.Length)];
            int len = cipher.ProcessBytes(CborStructure.Command, 0, CborStructure.Command.Length, ciphertext, 0);
            cipher.DoFinal(ciphertext, len);

            return ciphertext;
        }

        private static byte[] EncodeCBorWriter(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        {
            // Aes Ccm Decrypt also checks the authentication tag
            if (nonce.Length != 13 || key.Length != 32)
                throw new Exception("Invalid nonce or decryption key length");

            byte[] aad;  // Empty AAD Array
            CborWriter writer = new CborWriter();
            writer.WriteStartArray(3);
            writer.WriteTextString(CborStructure.ProtectedHeader.Alg);
            writer.WriteByteString(CborStructure.ProtectedHeader.ProtectedHeaderFrame);
            writer.WriteByteString(Array.Empty<byte>());
            writer.WriteEndArray();
            aad = writer.Encode();
            return aad;
        }

        private static CcmBlockCipher CipherInit(byte[] nonce, byte[] key, byte[] aad, bool encrypt)
        {
            CcmBlockCipher cipher = new CcmBlockCipher(new AesEngine());
            AeadParameters parameters = new AeadParameters(new KeyParameter(key), 8 * 8, nonce, aad);
            cipher.Init(encrypt, parameters);  // false = decrypt / true = Encrypt
            return cipher;
        }

        public static byte[] CborCommand(byte[] utcNow, ulong timeConcept, TimeSpan utcOffset)
        {
            byte[] End;
            byte[] Header = new byte[] { 0x82, 0xA1, 0x03, 0xA2, 0x00, 0x1A };
            if (timeConcept == 0)
                End = new byte[] { 0X01, 0x01, 0xA1, 0x06, 0xA1, 0x00, 0x00 }; // Utc senza offset
            else
            {
                sbyte timezoneOffset = (sbyte)(((utcOffset.Hours * 60) + utcOffset.Minutes) / 15);
                End = new byte[] { 0X01, (byte)(timezoneOffset & 0xFF), 0xA1, 0x06, 0xA1, 0x00, 0x0C }; // Utc + offset
            }
            return Header.Concat(utcNow).Concat(End).ToArray();
        }

        //public static byte[] Encrypt(byte[] protectedHeader, byte[] plaintext, byte[] nonce, byte[] encKey)
        //{
        //    if (nonce.Length != 13 || encKey.Length != 32)
        //        throw new Exception("Invalid nonce or encryption key length");

        //    // Write the AAD (empty array here)
        //    byte[] aad;
        //    var writer = new CborWriter();
        //    writer.WriteStartArray(3);
        //    writer.WriteTextString("Encrypt0");
        //    writer.WriteByteString(protectedHeader);
        //    writer.WriteByteString(Array.Empty<byte>());  // Empty AAD
        //    writer.WriteEndArray();
        //    aad = writer.Encode();

        //    var cipher = new CcmBlockCipher(new AesEngine());
        //    var parameters = new AeadParameters(new KeyParameter(encKey), 8 * 8, nonce, aad);

        //    cipher.Init(true, parameters);  // true = encrypt
        //    byte[] ciphertext = new byte[cipher.GetOutputSize(plaintext.Length)];
        //    int len = cipher.ProcessBytes(plaintext, 0, plaintext.Length, ciphertext, 0);
        //    cipher.DoFinal(ciphertext, len);

        //    return ciphertext;
        //}

        //public static byte[] DecryptCBorDatagram(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        //{
        //    byte[] aad = EncodeCBorWriter(CborStructure, nonce, key);
        //    return RetrieveMessage(CborStructure, nonce, key, aad, false);
        //}

        //public static byte[] EncryptCBorDatagram(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        //{
        //    byte[] aad = EncodeCBorWriter(CborStructure, nonce, key);
        //    return RetrieveMessage(CborStructure, nonce, key, aad, true);
        //}

        //private static byte[] EncodeCBorWriter(CborFormatStructure CborStructure, byte[] nonce, byte[] key)
        //{
        //    // Aes Ccm Decrypt also checks the authentication tag
        //    if (nonce.Length != 13 || key.Length != 32)
        //        throw new Exception("Invalid nonce or decryption key length");

        //    byte[] aad;  // Empty AAD Array
        //    CborWriter writer = new CborWriter();
        //    writer.WriteStartArray(3);
        //    writer.WriteTextString(CborStructure.ProtectedHeader.Alg);
        //    writer.WriteByteString(CborStructure.ProtectedHeader.ProtectedHeaderFrame);
        //    writer.WriteByteString(Array.Empty<byte>());
        //    writer.WriteEndArray();
        //    aad = writer.Encode();
        //    return aad;
        //}

        //private static byte[] RetrieveMessage(CborFormatStructure CborStructure, byte[] nonce, byte[] key, byte[] aad, bool enc)
        //{
        //    var cipher = new CcmBlockCipher(new AesEngine());
        //    AeadParameters parameters = new AeadParameters(new KeyParameter(key), 8 * 8, nonce, aad);

        //    cipher.Init(enc, parameters);  // true = encrypt
        //    byte[] text = new byte[cipher.GetOutputSize(CborStructure.Command.Length)];
        //    int len = cipher.ProcessBytes(CborStructure.Command, 0, CborStructure.Command.Length, text, 0);
        //    cipher.DoFinal(text, len);

        //    return text;
        //}

        #endregion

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
        public ulong? IdentiIdType { get; set; }
        public byte[] DeviceTypeNumber { get; set; }
        public byte[] PartialIV { get; set; }
    }

    public class PlaintextMsg
    {
        public byte[] Plaintext { get; set; }
        public MessageContent MessageContent { get; set; }
    }

    public class MessageContent
    {
        public byte[] MessageContentFrame { get; set; }
        public bool OptionaleData { get; set; }
        public byte[] MessageContentTimestamp { get; set; }
        public byte[] FirmwareVersion { get; set; }  // Stringa
        public UInt64 MaxMTDUData { get; set; }
        public byte[] LastResetTimestamp { get; set; }
        public UInt64 DeviceTimeConc { get; set; }
        public string CellDeviceInfo { get; set; }
        public string TransOffset { get; set; }
        public MbusDataMessage MbusDataMessage { get; set; }
    }

    public class MbusDataMessage
    {
        public byte[] MBusEncryptedPacket { get; set; }
        public byte[] MBusDecryptedPacket { get; set; }
        public byte[] Timestamp { get; set; }
        public byte RSSI { get; set; }
        public FrameKind FrameKind { get; set; }
    }

    //public class Command 
    //{
    //    public byte[] CommandPlaintext { get; set; } = new byte[] { 0x80 }; // Simple Ack
    //    public byte[] EncryptedCommand { get; set; } 
    //}

    public static class CborReaderWriterOutils
    {
        public static void ParseCborData(CborReader reader, out Dictionary<int, object> dictionary)
        {
            // De-serialize to CBOR using CborWriter
            dictionary = new Dictionary<int, object>();
            // Ensure the CBOR structure is an array or map
            if (reader.PeekState() == CborReaderState.StartArray)
            {
                reader.ReadStartArray();
                while (reader.PeekState() != CborReaderState.EndArray)
                {
                    var tmp = ReadCborValue(reader);
                    dictionary[ReadMapKey(tmp)] = tmp;
                }
                reader.ReadEndArray();
            }
            else if (reader.PeekState() == CborReaderState.StartMap)
            {
                reader.ReadStartMap();
                while (reader.PeekState() != CborReaderState.EndMap)
                {
                    var key = reader.ReadInt32();
                    var value = ReadCborValue(reader);
                    dictionary[key] = value;
                }
                reader.ReadEndMap();
            }
            else
            {
                throw new CborContentException("Unsupported CBOR structure");
            }
        }

        static int ReadMapKey(object readerCBor)
        {
            return ((Dictionary<int, object>)readerCBor).Keys.First();
        }

        static object ReadCborValue(CborReader reader)
        {
            switch (reader.PeekState())
            {
                case CborReaderState.UnsignedInteger:
                    return reader.ReadUInt64();
                case CborReaderState.NegativeInteger:
                    return reader.ReadInt64();
                case CborReaderState.TextString:
                    return reader.ReadTextString();
                case CborReaderState.ByteString:
                    return reader.ReadByteString();
                case CborReaderState.StartArray:
                    var array = new List<object>();
                    reader.ReadStartArray();
                    while (reader.PeekState() != CborReaderState.EndArray)
                    {
                        array.Add(ReadCborValue(reader));
                    }
                    reader.ReadEndArray();
                    return array;
                case CborReaderState.StartMap:
                    var map = new Dictionary<int, object>();
                    reader.ReadStartMap();
                    while (reader.PeekState() != CborReaderState.EndMap)
                    {
                        int key = reader.ReadInt32();
                        var value = ReadCborValue(reader);
                        map[key] = value;
                    }
                    reader.ReadEndMap();
                    return map;
                case CborReaderState.Null:
                    reader.ReadNull();
                    return null;
                default:
                    throw new CborContentException($"Unsupported CBOR type: {reader.PeekState()}");
            }
        }


        public static byte[] SerializeCBorData(CborFormatStructure cborStructure) // Add Try catch
        {
            // Re-serialize to CBOR using CborWriter
            var writer = new CborWriter();
            writer.WriteStartArray(3);
            writer.WriteByteString(cborStructure.ProtectedHeader.ProtectedHeaderFrame);

            // Directly write the unprotected header map instead of encoding it as a byte string
            writer.WriteStartMap(cborStructure.UnProtectedHeader.UnprotectedHeaderFrame.Count);

            var unprotectedHeader = cborStructure.UnProtectedHeader.UnprotectedHeaderFrame;

            // Sort the keys to ensure consistent order during re-encoding
            foreach (var kvp in (unprotectedHeader).OrderBy(k => k.Key))
            {
                writer.WriteInt32(kvp.Key);  // Assuming the keys are integers

                if (kvp.Value is byte[] byteArray)
                {
                    writer.WriteByteString(byteArray);
                }
                else if (kvp.Value is int intValue)
                {
                    writer.WriteInt32(intValue);
                }
                else if (kvp.Value is Dictionary<int, object> nestedMap)
                {
                    // Handle nested maps by recursively encoding them
                    writer.WriteStartMap(nestedMap.Count);
                    foreach (var nestedKvp in nestedMap.OrderBy(k => k.Key))
                    {
                        writer.WriteInt32(nestedKvp.Key);
                        var tt = nestedKvp.Value.GetType();
                        if (nestedKvp.Value is byte[] nestedByteArray)
                        {
                            writer.WriteByteString(nestedByteArray);
                        }
                        else if (nestedKvp.Value is int nestedIntValue)
                        {
                            writer.WriteInt32(nestedIntValue);
                        }
                        else if (nestedKvp.Value is ulong nestedlongValue)
                        {
                            writer.WriteUInt64(nestedlongValue);
                        }
                        else if (nestedKvp.Value is double nestedDoubleValue)
                        {
                            writer.WriteDouble(nestedDoubleValue);
                        }
                        else
                        {
                            throw new InvalidOperationException("Unsupported nested map value type.");
                        }
                    }
                    writer.WriteEndMap();
                }
                else if (kvp.Value is double doubleValue)
                {
                    writer.WriteDouble(doubleValue);
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported CBOR map value type: {kvp.Value.GetType()}");
                }
            }

            writer.WriteEndMap();  // End the unprotected header map
            writer.WriteByteString(cborStructure.CipherWithTag);
            writer.WriteEndArray();
            return writer.Encode();
        }
    }

    #endregion

    #region Enum

    /// <summary>
    /// 0: wM-Bus, Mode C, Frame format B
    /// 1: Extended Link Layer, wM-Bus, Mode C, Frame format B
    /// 2: wM-Bus, Mode C, Frame format A
    /// 3: Extended Link Layer, wM-Bus, Mode C, Frame format A
    /// 4: wM-Bus, Mode T, Frame format B
    /// </summary>
    public enum FrameKind
    {
        // Describes the formatting of the wireless M-Bus data. The Device supports the following Frame kinds:
        wMBusModeCFFB = 0,
        wMBusExtModeCFFB = 1,
        wMBusModeCFFA = 2,
        wMBusExtModeCFFA = 3,
        wMBusModeTFFB = 4
    }

    public enum CommandValue
    {
        //The device supports the following values for command ID’s: 
        TimeSynchronization = 0,
        NoMoreDatToSend = 1,
        NotDefined = 2
    }

    #endregion
}
