using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.TShield.DataType;

namespace TammMobile.Comm.Enigma.Types
{
    public class StatisticChannelLogStructure : IEnigmaStructure<StatisticChannelLogStructure>
    {
        public readonly QualifiedByteArray QChannelConfiguration = new QualifiedByteArray(15);

        public byte Enabled { get; private set; }

        public uint ActivationDateTime { get; private set; }

        public uint ReActivationHours { get; private set; }

        public ushort SamplingMinutes { get; private set; }

        public uint EndRegistration { get; private set; }

        public void Disable()
        {
            Enabled = 0;
            ActivationDateTime = 0xFFFFFFFF;
            ReActivationHours = 0xFFFFFFFF;
            SamplingMinutes = 0;
            EndRegistration = 0;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void Enable()
        {
            Enabled = 1;
            ActivationDateTime = DateTime.Now.ToUnixSeconds();
            ReActivationHours = 0xFFFFFF;
            SamplingMinutes = 1;
            EndRegistration = 0xFFFFFFFF;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void GetValuesFrom(StatisticChannelLogStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(StatisticChannelLogStructure other, bool modifiedOnly)
        {
            QChannelConfiguration.GetValuesFrom(other.QChannelConfiguration, modifiedOnly);
            Bytes2SimpleValues(QChannelConfiguration.Value);
        }

        public void ReadFrom(Stream src)
        {
            try
            {
                QChannelConfiguration.ReadFrom(src);
                Bytes2SimpleValues(QChannelConfiguration.Value);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void WriteTo(Stream dst)
        {
            try
            {
                QChannelConfiguration.Value = SimpleValues2Bytes();
                QChannelConfiguration.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void Bytes2SimpleValues(byte[] bytes)
        {
            using (Stream ds = new MemoryStream(bytes))
            {
                Enabled = (byte)ds.ReadByte();
                //ActivationDateTime = ds.ReadBEUInt();
                //ReActivationHours = ds.ReadBEUInt();
                //SamplingMinutes = ds.ReadBEUShort();
                //EndRegistration = ds.ReadBEUInt();
            }
        }

        private byte[] SimpleValues2Bytes()
        {
            using (Stream ds = new MemoryStream())
            {
                ds.WriteByte(Enabled);
                //ds.WriteBEUInt(ActivationDateTime);
                //ds.WriteBEUInt(ReActivationHours);
                //ds.WriteBEUShort(SamplingMinutes);
                //ds.WriteBEUInt(EndRegistration);
                return ds.ToArray();
            }
        }

        public override string ToString()
        {
            try
            {
                return string.Format("QChannelConfiguration = {0}, Enabled = {1}, ActivationDateTime = {2}, ReActivationHours = {3},"
                                    + " SamplingMinutes = {4}, EndRegistration = {5}",
                                      QChannelConfiguration.Value.ValueToString(),
                                      Enabled.ValueToString(),
                                      ActivationDateTime.ValueToString(),
                                      ReActivationHours.ValueToString(),
                                      SamplingMinutes.ValueToString(),
                                      EndRegistration.ValueToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}