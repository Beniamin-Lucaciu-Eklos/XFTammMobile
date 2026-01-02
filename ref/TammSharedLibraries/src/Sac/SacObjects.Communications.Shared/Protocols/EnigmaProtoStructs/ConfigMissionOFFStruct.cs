using SharedDataStore;
using System.IO;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ConfigMissionOffStruct : EnigmaStructure
    {
        byte qualifier;
        byte missionEnabled; //0-1 sostituire con boolean
        uint missionActivationDateTime;
        uint missionEndDateTime;
        ushort readingDelay;
        ushort samplingTime;
        byte offPeriod;
        byte numberOfSamples;

        public ConfigMissionOffStruct(EnigmaDeviceType devType) : base(EnigmaStructID.MissionOffParameters, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            //Leggo l'abilitazione della missione
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            missionEnabled = (byte)temp;

            //Leggo il date time di attivazione della missione
            missionActivationDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il date time di fine missione
            missionEndDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il ritardo di prima lettura
            readingDelay = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo il tempo di campionamento
            samplingTime = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo il periodo di OFF
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            offPeriod = (byte)temp;

            //Leggo il numero di campioni
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            numberOfSamples = (byte)temp;
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte(qualifier);

            //Scrivo l'abilitazione della missione
            dst.WriteByte(missionEnabled);

            //Scrivo il date time di attivazione della missione
            dst.WriteUInt(missionActivationDateTime, Endianess.Big); //Era WriteBEUInt

            //Scrivo il date time di fine missione
            dst.WriteUInt(missionEndDateTime, Endianess.Big); //Era WriteBEUInt

            //Scrivo il ritardo di prima lettura
            dst.WriteUShort(readingDelay, Endianess.Big); //Era WriteBEUShort

            //Scrivo il tempo di campionamento
            dst.WriteUShort(samplingTime, Endianess.Big); //Era WriteBEUShort

            //Scrivo il periodo di off
            dst.WriteByte(offPeriod);

            //Scrivo il numero di campioni
            dst.WriteByte(numberOfSamples);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.MissionOFFEnabling:
                    missionEnabled = (byte)value;
                    break;

                case EnigmaObject.MissionOFFActivationDateTime:
                    missionActivationDateTime = (uint)value;
                    break;

                case EnigmaObject.MissionOFFEndDateTime:
                    missionEndDateTime = (uint)value;
                    break;

                case EnigmaObject.MissionOFFReadingDelay:
                    readingDelay = (ushort)value;
                    break;

                case EnigmaObject.MissionOFFSamplingTime:
                    samplingTime = (ushort)value;
                    break;

                case EnigmaObject.MissionOFFPeriod:
                    offPeriod = (byte)value;
                    break;

                case EnigmaObject.MissionOFFNumberOfSamples:
                    numberOfSamples = (byte)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //Se qualcosa va storto viene generata un'eccezione, purtroppo non ho altro modo di segnalare l'errore
            //perchè il booleano ritornato dalla funzione non lo legge nessuno
            EnigmaDeviceConfiguration edc = sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration;
            edc.MissionOFFConfig.Enable = missionEnabled == 0 ? MissionEnable.Disabled : MissionEnable.Enabled;
            //Per ora le date si lasciano così come sono perchè non si capisce se sono UTC o millenium.
            edc.MissionOFFConfig.missionActivationDateTime = EnigmaProtocol.ConvertSecondsToDateTime(missionActivationDateTime, deviceType);
            edc.MissionOFFConfig.missionEndDateTime = EnigmaProtocol.ConvertSecondsToDateTime(missionEndDateTime, deviceType);
            edc.MissionOFFConfig.readingDelay = readingDelay;
            edc.MissionOFFConfig.samplingTime = samplingTime;
            edc.MissionOFFConfig.offPeriod = offPeriod;
            edc.MissionOFFConfig.numberOfSamples = numberOfSamples;
            return true;
        }
    }
}
