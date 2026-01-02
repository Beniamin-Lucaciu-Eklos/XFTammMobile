using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class AllChannelsConfigurationStructureDk : EnigmaStructure
    {
        public ChannelsConfigurationStructureDk[] Channels;

        public AllChannelsConfigurationStructureDk(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigReadingChannels, devType)
        {
            Channels = new ChannelsConfigurationStructureDk[12];
            for (byte i = 0; i < Channels.Length; i++)
            {
                Channels[i] = (ChannelsConfigurationStructureDk)CreateEnigmaStructure((EnigmaStructID)((byte)(EnigmaStructID.ConfigChannel1 + i)), devType);

                //Channels[i].QUnused.Value = new byte[4];
                //Channels[i].QChannelConfiguration.Value = new byte[21];
                //Channels[i].QChannelAdcGain.Value = 0;
                //Channels[i].QUnusedByte.Value = 0;
            }
        }

        public override void ReadFrom(Stream src)
        {
            for (byte i = 0; i < Channels.Length; i++)
            {
                //Attenzione: nella documentazione si dice che nella struttura 0x8E, prima di ogni struttura di canale c'è il numero di canale.
                //Dalle prove fatte con il DRONE vedo che non è vero. Il numero di canale non deve essere inviato e non è nemmeno nella risposta.
                //int temp = src.ReadByte();
                //if (temp == -1)
                //    throw new EndOfStreamException();
                Channels[i].ReadFrom(src);
            }
        }

        public override void WriteTo(Stream dst)
        {
            for (byte i = 0; i < Channels.Length; i++)
            {
                //Attenzione: nella documentazione si dice che nella struttura 0x8E, prima di ogni struttura di canale c'è il numero di canale.
                //Dalle prove fatte con il DRONE vedo che non è vero. Il numero di canale non deve essere inviato e non è nemmeno nella risposta.
                //dst.WriteByte((byte)(i + 1));
                Channels[i].WriteTo(dst);
            }
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            for (byte i = 0; i < Channels.Length; i++)
            {
                Channels[i].ExtractData(sr);
            }
            return true;
        }
    }
}