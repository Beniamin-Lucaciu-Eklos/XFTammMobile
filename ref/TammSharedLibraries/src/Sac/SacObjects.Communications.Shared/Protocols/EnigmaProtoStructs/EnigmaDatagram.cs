using SharedDataStore;
using System;
using System.IO;

namespace SACObjects.Communications.Protocols.EnigmaProtoStructs
{
    public class EnigmaDatagram
    {
        public EnigmaFunction function;
        public byte flags;
        public EnigmaStructID structId;
        public EnigmaStructure enigmaStruct;
        public byte[] signature = new byte[3]; //3 bytes
        public byte[] crc = new byte[2];       //2 bytes

        public MemoryStream datagramStream;

        //Costruttore usato per la ricezione degli SMS.
        public EnigmaDatagram(byte[] datagramByteArray, EnigmaDeviceType devType)
        {
            if (!Enum.IsDefined(typeof(EnigmaFunction), datagramByteArray[0]))
            {
                throw new Exception($"Invalid value {datagramByteArray[0]} for function ID");
            }
            function = (EnigmaFunction)datagramByteArray[0];

            flags = datagramByteArray[1];
            if (!Enum.IsDefined(typeof(EnigmaStructID), datagramByteArray[2]))
            {
                throw new Exception($"Invalid value {datagramByteArray[2]} for structure ID");
            }
            structId = (EnigmaStructID)datagramByteArray[2];

            int datastructLen = datagramByteArray.Length - 8;
            byte[] dataStruct = new byte[datastructLen];
            datagramStream = new MemoryStream(dataStruct);

            Array.Copy(datagramByteArray, 3, dataStruct, 0, datastructLen);

            enigmaStruct = EnigmaStructure.CreateEnigmaStructure(structId, devType);

            Array.Copy(datagramByteArray, 3 + datastructLen, signature, 0, 3);
            Array.Copy(datagramByteArray, 6 + datastructLen, crc, 0, 2);
        }

        //Costruttore usato per l'invio degli SMS.
        public EnigmaDatagram(EnigmaFunction function, EnigmaStructure enigmaStruct)
        {
            this.function = function;
            flags = 0;
            structId = enigmaStruct.structureID;
            this.enigmaStruct = enigmaStruct;
            //signature
            //CRC

            datagramStream = new MemoryStream();
            enigmaStruct.WriteTo(datagramStream);
        }

    }
}
