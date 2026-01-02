using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using Tsm.Comm;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ChannelConfigStruct : IReadable, IWriteable
    {
        public TShieldFieldQualifier qualifier;
        public byte activation;
        public ushort samplingInterval;
        public ushort millisBeforeSampling;
        public DkSamplingRate dkSamplingRate;
        public ushort nxtSamplingRate;
        public ushort samplesForAverage;
        public AlarmActivation alarmActivation;
        public ushort alarmDelay;
        public bool minThresholdActivation;
        public float minThresholdValue;
        public bool minThresholdHistActivation;
        public float minThresholdHisteresys;
        public bool maxThresholdActivation;
        public float maxThresholdValue;
        public bool maxThresholdHistActivation;
        public float maxThresholdHisteresys;
        public byte alarmDeletionDelay;

        public EnigmaDeviceType deviceType;


        public void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();

            if (!(((byte[])(Enum.GetValues(typeof(TShieldFieldQualifier)))).ToList().Contains((byte)temp)))
                throw new Exception("Invalid value for qualifier");
            qualifier = (TShieldFieldQualifier)temp;

            //Leggo l'activation
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            activation = (byte)temp;

            //Leggo il samplingInterval
            samplingInterval = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo il millisBeforeSampling
            millisBeforeSampling = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo il samplingRate
            ushort tmpUs = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
            if (deviceType == EnigmaDeviceType.NXT)
            {
                nxtSamplingRate = tmpUs;
            }
            else
            {
                if (!(((ushort[])(Enum.GetValues(typeof(DkSamplingRate)))).ToList().Contains(tmpUs)))
                    throw new Exception("Invalid value for sampling rate");
                dkSamplingRate = (DkSamplingRate)tmpUs;
            }

            //Leggo il samplesForAverage
            samplesForAverage = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo l' alarmActivation
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();

            if (!(((byte[])(Enum.GetValues(typeof(AlarmActivation)))).ToList().Contains((byte)temp)))
                throw new Exception("Invalid value for alarm activation");
            alarmActivation = (AlarmActivation)temp;

            //Leggo l' alarmDelay
            alarmDelay = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Leggo la minThresholdActivation e la minThresholdValue
            minThresholdValue = 0;
            minThresholdActivation = false;
            tmpUs = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
            SetActivationAndMinifloatValue(tmpUs, ref minThresholdActivation, ref minThresholdValue);


            //Leggo la minThresholdHistActivation e la minThresholdHisteresys
            minThresholdHisteresys = 0;
            minThresholdHistActivation = false;
            tmpUs = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
            SetActivationAndMinifloatValue(tmpUs, ref minThresholdHistActivation, ref minThresholdHisteresys);


            //Leggo la maxThresholdActivation e la maxThresholdValue
            maxThresholdValue = 0;
            maxThresholdActivation = false;
            tmpUs = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
            SetActivationAndMinifloatValue(tmpUs, ref maxThresholdActivation, ref maxThresholdValue);


            //Leggo la maxThresholdHistActivation e la maxThresholdHisteresys
            maxThresholdHisteresys = 0;
            maxThresholdHistActivation = false;
            tmpUs = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
            SetActivationAndMinifloatValue(tmpUs, ref maxThresholdHistActivation, ref maxThresholdHisteresys);


            //Leggo l'alarmDeletionDelay
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            alarmDeletionDelay = (byte)temp;
        }

        public void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte((byte)qualifier);

            //Scrivo l'activation 
            dst.WriteByte(activation);

            //Scrivo il samplingInterval
            dst.WriteUShort(samplingInterval, Endianess.Big); //Era WriteBEUShort

            //Scrivo il millisBeforeSampling
            dst.WriteUShort(millisBeforeSampling, Endianess.Big); //Era WriteBEUShort

            //Scrivo il samplingRate
            if (deviceType == EnigmaDeviceType.NXT)
                dst.WriteUShort((byte)nxtSamplingRate, Endianess.Big); //Era WriteBEUShort
            else
                dst.WriteUShort((byte)dkSamplingRate, Endianess.Big); //Era WriteBEUShort

            //Scrivo il samplesForAverage
            dst.WriteUShort(samplesForAverage, Endianess.Big); //Era WriteBEUShort

            //Scrivo l'alarmActivation
            dst.WriteByte((byte)alarmActivation);

            //Scrivo l'alarmDelay
            dst.WriteUShort(alarmDelay, Endianess.Big); //Era WriteBEUShort

            //Scrivo la minThresholdActivation e la minThresholdValue
            ushort tmpUs = 0xFFFF;
            if (minThresholdActivation)
            {
                tmpUs = MinifloatHelper.SingleToHalfPrecisionUshort(minThresholdValue);
            }
            dst.WriteUShort(tmpUs, Endianess.Big); //Era WriteBEUShort

            //Scrivo la minThresholdHistActivation e la minThresholdHisteresys
            tmpUs = 0xFFFF;
            if (minThresholdHistActivation)
            {
                tmpUs = MinifloatHelper.SingleToHalfPrecisionUshort(minThresholdHisteresys);
            }
            dst.WriteUShort(tmpUs, Endianess.Big); //Era WriteBEUShort

            //Scrivo la maxThresholdActivation e la maxThresholdValue
            tmpUs = 0xFFFF;
            if (maxThresholdActivation)
            {
                tmpUs = MinifloatHelper.SingleToHalfPrecisionUshort(maxThresholdValue);
            }
            dst.WriteUShort(tmpUs, Endianess.Big); //Era WriteBEUShort

            //Scrivo la maxThresholdHistActivation e la maxThresholdHisteresys
            tmpUs = 0xFFFF;
            if (maxThresholdHistActivation)
            {
                tmpUs = MinifloatHelper.SingleToHalfPrecisionUshort(maxThresholdHisteresys);
            }
            dst.WriteUShort(tmpUs, Endianess.Big); //Era WriteBEUShort

            //Scrivo l'alarmDeletionDelay 
            dst.WriteByte(alarmDeletionDelay);
        }


        public bool ExtractData(ChannelConfiguration chan)
        {
            chan.activation = activation;
            chan.samplingInterval = samplingInterval;
            chan.millisBeforeSampling = millisBeforeSampling;
            chan.samplingRate = dkSamplingRate;
            chan.samplesForAverage = samplesForAverage;
            chan.alarmActivation = alarmActivation;
            chan.alarmDelay = alarmDelay;
            chan.minThresholdActivation = minThresholdActivation;
            chan.minThresholdValue = minThresholdValue;
            chan.minThresholdHistActivation = minThresholdHistActivation;
            chan.minThresholdHisteresys = minThresholdHisteresys;
            chan.maxThresholdActivation = maxThresholdActivation;
            chan.maxThresholdValue = maxThresholdValue;
            chan.maxThresholdHistActivation = maxThresholdHistActivation;
            chan.maxThresholdHisteresys = maxThresholdHisteresys;
            chan.alarmDelay = alarmDelay;
            return true;
        }

        #region Metodi di utilità

        private void SetActivationAndMinifloatValue(ushort usValue, ref bool activation, ref float fValue)
        {
            if (usValue != 0xFFFF)
            {
                float tmpF = MinifloatHelper.HalfToSinglePrecision((int)usValue);
                if (!Single.IsNaN(tmpF))
                {
                    fValue = tmpF;
                    activation = true;
                }
            }
        }
        #endregion
    }
}
