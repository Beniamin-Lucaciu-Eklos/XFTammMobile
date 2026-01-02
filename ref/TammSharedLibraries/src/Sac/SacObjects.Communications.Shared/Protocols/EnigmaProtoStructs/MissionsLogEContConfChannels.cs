using SharedDataStore;
using System.IO;
using Tsm.Comm;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class MissionsLogEContConfChannel : IReadable, IWriteable
    {
        public byte qualifier;
        public byte logEnabled; //0-1 sostituire con boolean
        public uint activationDateTime;
        public byte numberOfSamples;
        public uint reActivationHours;
        public ushort samplingSeconds;
        public uint endRegistration;

        private EnigmaDeviceType deviceType;

        public MissionsLogEContConfChannel(EnigmaDeviceType devType)
        {
            deviceType = devType;
        }

        public MissionsLogEContConfChannel Clone()
        {
            MissionsLogEContConfChannel retVal = new MissionsLogEContConfChannel(deviceType);
            retVal.qualifier = this.qualifier;
            retVal.logEnabled = this.logEnabled;
            retVal.activationDateTime = this.activationDateTime;
            retVal.numberOfSamples = this.numberOfSamples;
            retVal.reActivationHours = this.reActivationHours;
            retVal.samplingSeconds = this.samplingSeconds;
            retVal.endRegistration = this.endRegistration;
            retVal.deviceType = this.deviceType;
            return retVal;
        }

        public void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            //Leggo l'abilitazione log
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            logEnabled = (byte)temp;

            //Leggo il date time di attivazione
            activationDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il numero di campioni per pagina
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            numberOfSamples = (byte)temp;

            //Leggo l'ora di attivazione: 3 bytes
            reActivationHours = src.ReadU24(Endianess.Big); //Era ReadBEU24

            //Leggo i secondi di durata del campionamento
            samplingSeconds = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //leggo il date time di fine registrazione
            endRegistration = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
        }

        public void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte(qualifier);

            //Scrivo l'abilitazione 
            dst.WriteByte(logEnabled);

            //Scrivo il date time di attivazione
            dst.WriteUInt(activationDateTime, Endianess.Big); //Era WriteBEUInt

            //Scrivo il numero di campioni per pagina 
            dst.WriteByte(numberOfSamples);

            //Scrivo l'ora di attivazione: 3 bytes
            dst.WriteU24(reActivationHours, Endianess.Big); //Era WriteBEU24

            //Scrivo i minuti di durata del campionamento
            dst.WriteUShort(samplingSeconds, Endianess.Big); //Era WriteBEUShort

            //Scrivo il date time di fine registrazione
            dst.WriteUInt(endRegistration, Endianess.Big); //Era WriteBEUInt
        }

        public void SetValue(EnigmaObject dkObject, object value)
        {
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.EContLogEnabling:
                    logEnabled = (byte)value;
                    break;

                case EnigmaObject.EContLogActivationDateTime:
                    activationDateTime = (uint)value;
                    break;

                case EnigmaObject.EContLogNumberOfSamplesPerPage:
                    numberOfSamples = (byte)value;
                    break;

                case EnigmaObject.EContLogActivationTime:
                    reActivationHours = (uint)value;
                    break;

                case EnigmaObject.EContLogSamplingSeconds:
                    samplingSeconds = (ushort)value;
                    break;

                case EnigmaObject.EContLogEndRegistrationDateTime:
                    endRegistration = (uint)value;
                    break;
            }
        }

        public bool ExtractData(IStrategyResult sr, int channel, EnigmaStructID structureID)
        {
            MissionConfiguration mc = new MissionConfiguration();
            int BaseChannel = (structureID == EnigmaStructID.MissionsLogEContGroup1) ? 1 : (structureID == EnigmaStructID.MissionsLogEContGroup2) ? 5 : 9;
            mc.channelNumber = (byte)(channel + BaseChannel); // i canali sono numerati da 1 a 12 mentre channel va da 0 a 3
            mc.Enable = (logEnabled == 0) ? MissionEnable.Disabled : MissionEnable.Enabled;
            mc.MissionType = MissionType.Continuous;
            mc.activationDateTime = EnigmaProtocol.ConvertSecondsToDateTime(activationDateTime, deviceType);
            mc.reActivationHours = reActivationHours;
            mc.sampling = samplingSeconds;
            mc.numberOfSamples = numberOfSamples;
            if (deviceType == EnigmaDeviceType.DK)
            {
                mc.endRegistration = EnigmaProtocol.ConvertSecondsToDateTime(endRegistration, deviceType);
            }
            else
            {
                //31-05-2018 Nel caso in cui endRegistration == 0xFFFFFFFF non posso fare la moltiplicazione dei numero di pagine per il periodo 
                //di campionamento perchè sarebbe sbagliato e perchè mi darebbe eccezione. (Bug scoperto il 31-05-2018 in un collaudo).
                //Per risolvere, in questo caso metto mc.endRegistration = null per omogeneità con quanto fatto nel metodo convertSecondsToDateTime.
                //Anzi, sempre per omogeneità con quanto fatto nel metodo convertSecondsToDateTime uso la stessa condizione che compare nel metodo, 
                //pertanto, nel caso in cui endRegistration valga 0xFFFFFFFF o 0x00 metto mc.endRegistration = null.
                //Potrei anche mettere DateTime.MaxValue, anche perchè nei metodi getConfigData di ReadExtendedLogsDK e di ReadContLogsStructNXT,
                //se trovo un valore di mc.endRegistration == null uso DateTime.MaxValue coma valore di dataEnd della CTC. 
                //Anche questo valore tuttavia viene poi sovrascritto con il timestamp dell'ultimo campione della CTC. 
                //In realtà addirittura nel caso di log continui la lettura delle configurazione non viene più fatta, quindi di qui non ci si pasa proprio.
                //Anche se la configurazione dei log potrebbe essere letta per altri motivi.
                if ((endRegistration == 0xFFFFFFFF) || (endRegistration == 0x00) || !(mc.activationDateTime.HasValue))
                {
                    mc.endRegistration = null;
                }
                else
                {
                    //Nel caso del Next il campo contiene il numero di pagine. Ogni pagina contiene "numberOfSamples" campioni
                    //Per ottenere la durata della missione dobbiamo moltiplicare il numero di campioni per l'intervallo di campionamento.
                    //Ossia dobbiamo moltiplicare il numero di campioni per pagina per il numero di pagine per l'intervallo di campionamento.
                    //ossia dovrebbe essere totalSeconds = numberOfSamples * endRegistration * samplingSeconds;
                    //Per ottenere la data di fine missione dobbiamo aggiungere la durata della missione alla data di inizio missione.
                    uint totalSeconds = numberOfSamples * endRegistration * samplingSeconds;
                    mc.endRegistration = mc.activationDateTime.Value.AddSeconds(totalSeconds);
                }
            }
            (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).Missions.Add(mc);

            return true;
        }
    }
}
