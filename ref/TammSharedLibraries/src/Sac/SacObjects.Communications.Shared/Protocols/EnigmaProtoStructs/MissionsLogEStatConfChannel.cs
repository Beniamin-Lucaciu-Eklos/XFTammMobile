using SharedDataStore;
using System.IO;
using Tsm.Comm;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class MissionsLogEStatConfChannel : IReadable, IWriteable
    {
        public byte qualifier;
        public byte logEnabled; //0-1 sostituire con boolean
        public uint activationDateTime;
        public uint reActivationHours;
        public ushort samplingMinutes;
        public uint endRegistration;

        private EnigmaDeviceType deviceType;

        public MissionsLogEStatConfChannel(EnigmaDeviceType devType)
        {
            deviceType = devType;
        }


        public MissionsLogEStatConfChannel Clone()
        {
            MissionsLogEStatConfChannel retVal = new MissionsLogEStatConfChannel(deviceType);
            retVal.qualifier = this.qualifier;
            retVal.logEnabled = this.logEnabled;
            retVal.activationDateTime = this.activationDateTime;
            retVal.reActivationHours = this.reActivationHours;
            retVal.samplingMinutes = this.samplingMinutes;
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

            //Leggo il date time per la riattivazione
            reActivationHours = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo i minuti di durata del campionamento
            samplingMinutes = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Assume due significati diversi per Drone e Next: 
            //Nel Drone è il dateTime di fine registrazione, nel NEXT è il numero di pagine da riempire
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

            //Scrivo il date time per la riattivazione
            dst.WriteUInt(reActivationHours, Endianess.Big); //Era WriteBEUInt

            //Scrivo i minuti di durata del campionamento
            dst.WriteUShort(samplingMinutes, Endianess.Big); //Era WriteBEUShort

            //Scrivo il date time di fine registrazione
            dst.WriteUInt(endRegistration, Endianess.Big); //Era WriteBEUInt
        }

        public void SetValue(EnigmaObject dkObject, object value)
        {
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.EStatLogEnabling:
                    logEnabled = (byte)value;
                    break;

                case EnigmaObject.EStatLogActivationDateTime:
                    activationDateTime = (uint)value;
                    break;

                case EnigmaObject.EStatLogReActivationDateTime:
                    reActivationHours = (uint)value;
                    break;

                case EnigmaObject.EStatLogSamplingMinutes:
                    samplingMinutes = (ushort)value;
                    break;

                case EnigmaObject.EStatLogEndRegistrationDateTime:
                    endRegistration = (uint)value;
                    break;
            }
        }

        public bool ExtractData(IStrategyResult sr, int channel, EnigmaStructID structureID)
        {
            MissionConfiguration mc = new MissionConfiguration();
            int BaseChannel = (structureID == EnigmaStructID.MissionsLogEStatGroup1) ? 1 : (structureID == EnigmaStructID.MissionsLogEStatGroup2) ? 5 : 9;
            mc.channelNumber = (byte)(channel + BaseChannel); // i canali sono numerati da 1 a 12 mentre channel va da 0 a 3
            mc.Enable = (logEnabled == 0) ? MissionEnable.Disabled : MissionEnable.Enabled;
            mc.MissionType = MissionType.Statistic;
            mc.activationDateTime = EnigmaProtocol.ConvertSecondsToDateTime(activationDateTime, deviceType);
            mc.reActivationHours = reActivationHours;
            mc.sampling = samplingMinutes;

            if (deviceType == EnigmaDeviceType.DK)
            {
                //Nel caso del Drone il campo contiene lo UnixTime
                mc.endRegistration = EnigmaProtocol.ConvertSecondsToDateTime(endRegistration, deviceType);
            }
            else
            {
                //31-05-2018 Nel caso in cui endRegistration == 0xFFFFFFFF non posso fare la moltiplicazione dei numero di pagine per il periodo 
                //di campionamento perchè sarebbe sbagliato e perchè mi darebbe eccezione. (Bug scoperto il 31-05-2018 in un collaudo).
                //Per risolvere, in questo caso metto mc.endRegistration = null per omogeneità con quanto fatto nel metodo convertSecondsToDateTime.
                //Anzi, sempre per omogeneità con quanto fatto nel metodo convertSecondsToDateTime uso la stessa condizione che compare nel metodo, 
                //pertanto, nel caso in cui endRegistration valga 0xFFFFFFFF o 0x00 metto mc.endRegistration = null.
                //Se poi, lo start time è null allora deve essere null anche l'end time perchè è dato dallo start time più la durata della campagna
                //Potrei anche mettere DateTime.MaxValue, anche perchè nei metodi getConfigData di ReadExtendedLogsDK e di ReadContLogsStructNXT,
                //se trovo un valore di mc.endRegistration == null uso DateTime.MaxValue coma valore di dataEnd della CTC. 
                //Anche questo valore tuttavia viene poi sovrascritto con il timestamp dell'ultimo campione della CTC. 
                if ((endRegistration == 0xFFFFFFFF) || (endRegistration == 0x00) || !(mc.activationDateTime.HasValue))
                {
                    mc.endRegistration = null;
                }
                else
                {
                    //Nel caso del Next il campo contiene il numero di pagine. In una pagina c'è un solo record.
                    //Per ottenere la durata della missione dobbiamo moltiplicare il numero di pagine per l'intervallo di campionamento.
                    //Per ottenere la data di fine missione dobbiamo aggiungere la durata della missione alla data di inizio missione.
                    uint totalMinutes = endRegistration * samplingMinutes;
                    mc.endRegistration = mc.activationDateTime.Value.AddMinutes(totalMinutes);
                }
            }
            (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).Missions.Add(mc);
            return true;
        }
    }
}
