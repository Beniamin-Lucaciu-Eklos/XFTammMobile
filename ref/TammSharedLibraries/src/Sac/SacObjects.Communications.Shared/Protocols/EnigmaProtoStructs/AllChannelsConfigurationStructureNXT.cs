using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class AllChannelsConfigurationStructureNxt : EnigmaStructure
    {
        public ChannelsConfigurationStructureNxt[] Channels;

        public AllChannelsConfigurationStructureNxt(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigReadingChannels, devType)
        {
            Channels = new ChannelsConfigurationStructureNxt[12];
            for (int i = 0; i < Channels.Length; i++)
            {
                EnigmaStructID tmp = (EnigmaStructID)((int)EnigmaStructID.ConfigChannel1 + i);
                Channels[i] = (ChannelsConfigurationStructureNxt)CreateEnigmaStructure(tmp, devType);
            }
        }

        public override void ReadFrom(Stream src)
        {
            for (byte i = 0; i < Channels.Length; i++)
            {
                //Attenzione: nella documentazione si dice che nella struttura 0x8E, prima di ogni struttura di canale c'è il numero di canale.
                //Dalle prove fatte con il Next vedo che non è vero. Il numero di canale non deve essere inviato e non è nemmeno nella risposta.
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
                //Dalle prove fatte con il Next vedo che non è vero. Il numero di canale non deve essere inviato e non è nemmeno nella risposta.
                //dst.WriteByte((byte)(i + 1));
                Channels[i].WriteTo(dst);
            }
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}