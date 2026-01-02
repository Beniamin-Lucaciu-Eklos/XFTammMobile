using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class MissionsLogEContConfStructure : EnigmaStructure
    {
        public MissionsLogEContConfChannel[] channels = new MissionsLogEContConfChannel[4];

        public MissionsLogEContConfStructure(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType)
        {
            for (int i = 0; i < 4; i++)
            {
                channels[i] = new MissionsLogEContConfChannel(deviceType);
            }
        }

        public override void ReadFrom(Stream src)
        {
            for (int i = 0; i < 4; i++)
            {
                channels[i].ReadFrom(src);
            }
        }

        public override void WriteTo(Stream dst)
        {

            for (int i = 0; i < 4; i++)
            {
                channels[i].WriteTo(dst);
            }
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {

        }

        public override bool ExtractData(IStrategyResult sr)
        {

            for (int i = 0; i < 4; i++)
            {
                channels[i].ExtractData(sr, i, structureID);
            }
            return true;
        }
    }
}
