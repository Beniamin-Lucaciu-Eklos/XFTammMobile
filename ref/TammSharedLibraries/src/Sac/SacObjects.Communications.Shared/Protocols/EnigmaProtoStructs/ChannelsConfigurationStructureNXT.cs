using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class ChannelsConfigurationStructureNxt : EnigmaStructure
    {
        public TShieldQualifiedByteArray QChannelNature = new TShieldQualifiedByteArray(4);
        public ChannelConfigStruct ChannelConfiguration = new ChannelConfigStruct();
        public TShieldQualifiedByteArray QChannelCalibration = new TShieldQualifiedByteArray(48);

        public ChannelsConfigurationStructureNxt(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType)
        {
            ChannelConfiguration.deviceType = devType;
        }

        public override void ReadFrom(Stream src)
        {
            QChannelNature.ReadFrom(src);
            ChannelConfiguration.ReadFrom(src);
            QChannelCalibration.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QChannelNature.WriteTo(dst);
            ChannelConfiguration.WriteTo(dst);
            QChannelCalibration.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            //switch (dkObject)
            //{
            //    case EnigmaObject.ChannelConfiguration:
            //        QChannelConfiguration.Value = (byte[])value;
            //        break;
            //}
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }

    }
}