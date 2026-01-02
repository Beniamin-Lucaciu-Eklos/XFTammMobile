using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class ChannelsConfigurationStructureDk : EnigmaStructure
    {
        public TShieldQualifiedByteArray QUnused = new TShieldQualifiedByteArray(4);
        public ChannelConfigStruct ChannelConfiguration = new ChannelConfigStruct();
        public TShieldQualifiedByte QChannelAdcGain = new TShieldQualifiedByte();
        public TShieldQualifiedByte QUnusedByte = new TShieldQualifiedByte();

        public ChannelsConfigurationStructureDk(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType) //TODO usare un enumerativo per l'index
        {
            ChannelConfiguration.deviceType = devType;
            //QUnused.Value = new byte[4];
        }

        public override void ReadFrom(Stream src)
        {
            QUnused.ReadFrom(src);
            ChannelConfiguration.ReadFrom(src);
            QChannelAdcGain.ReadFrom(src);
            QUnusedByte.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QUnused.WriteTo(dst);
            ChannelConfiguration.WriteTo(dst);
            QChannelAdcGain.WriteTo(dst);
            QUnusedByte.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                //case EnigmaObject.ChannelConfiguration:
                //    ChannelConfiguration.Value = (byte[])value;
                //    break;

                case EnigmaObject.ChannelAdcGain:
                    QChannelAdcGain.Value = (byte)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //if(((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration == null)
            //{
            //    ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration = new List<EnigmaDeviceConfiguration.ChannelConfiguration>();
            //}

            byte chanNumber = (byte)((byte)structureID - (byte)EnigmaStructID.ConfigChannel1 + 1);
            ChannelConfiguration chanConf = null;

            //Se la lista non è vuota vedo se è presente la entry per il canale che sto aggiornando.
            if (((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration.Count > 0)
            {
                //chanConf = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration.Where(cc => cc.channelNumber == chanNumber).First();
                ChannelConfiguration[] channels = ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration.Where(cc => cc.channelNumber == chanNumber).ToArray();
                if ((channels != null) && (channels.Length > 0))
                    chanConf = channels[0];
            }

            if (chanConf == null)
            {
                chanConf = new ChannelConfiguration();
                chanConf.channelNumber = chanNumber;
                ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).ChannelsConfiguration.Add(chanConf); //Avrei preferito farlo in fondo.
            }

            //if (EnigmaHelper.isAcceptable(ChannelConfiguration.qualifier))
            {
                //anche se ho un errore nella estrazione di un campo vado avanti nella estrazione degli altri
                //extractChannelConfiguration(QChannelConfiguration.Value, chanConf);
                ChannelConfiguration.ExtractData(chanConf);
            }

            //if (EnigmaHelper.isAcceptable(QChannelAdcGain.Q))
            {
                ExtractChannelAdcGain(QChannelAdcGain.Value, chanConf);
            }

            return true;
        }


        private bool ExtractChannelAdcGain(byte value, ChannelConfiguration chanConf)
        {
            if (((byte[])(Enum.GetValues(typeof(DkAdcGain)))).ToList().Contains(value))
            {
                chanConf.adcGain = (DkAdcGain)value;
            }

            return true;
        }

    }
}