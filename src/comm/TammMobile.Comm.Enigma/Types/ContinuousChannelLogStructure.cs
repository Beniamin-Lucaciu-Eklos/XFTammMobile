using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.TShield.DataType;

namespace TammMobile.Comm.Enigma.Types
{
    public class ContinuousChannelLogStructure : IEnigmaStructure<ContinuousChannelLogStructure>
    {
        public readonly QualifiedByteArray QChannelConfiguration = new QualifiedByteArray(15);

        public byte Enabled { get; private set; }

        public uint ActivationDateTime { get; private set; }

        public byte SamplesNumberPerPage { get; private set; }

        public uint ReActivationHours { get; private set; }

        public ushort NumberOfReadingsBeforeNewLog { get; private set; }

        public uint EndRecordedDateTime { get; private set; }

        public void Disable()
        {
            Enabled = 0;
            ActivationDateTime = 0xFFFFFFFF;
            SamplesNumberPerPage = 0;
            ReActivationHours = 0xFFFFFF;
            NumberOfReadingsBeforeNewLog = 0;
            EndRecordedDateTime = 0;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void Enable()
        {
            Enabled = 1;
            ActivationDateTime = System.DateTime.Now.ToUnixSeconds();
            SamplesNumberPerPage = 60;
            ReActivationHours = 0xFFFFFF;
            NumberOfReadingsBeforeNewLog = 1;
            EndRecordedDateTime = 0xFFFFFFFF;

            QChannelConfiguration.Value = SimpleValues2Bytes();
        }

        public void GetValuesFrom(ContinuousChannelLogStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(ContinuousChannelLogStructure other, bool modifiedOnly)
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
                SamplesNumberPerPage = (byte)ds.ReadByte();
                // ReActivationHours = ds.ReadBEU24();
                //NumberOfReadingsBeforeNewLog = ds.ReadBEUShort();
                //EndRecordedDateTime = ds.ReadBEUInt();
            }
        }

        private byte[] SimpleValues2Bytes()
        {
            using (Stream ds = new MemoryStream())
            {
                ds.WriteByte(Enabled);
                //  ds.WriteBEUInt(ActivationDateTime);
                ds.WriteByte(SamplesNumberPerPage);
                //  ds.WriteBEU24(ReActivationHours);
                // ds.WriteBEUShort(NumberOfReadingsBeforeNewLog);
                // ds.WriteBEUInt(EndRecordedDateTime);
                return ds.ToArray();
            }
        }

        public override string ToString()
        {
            try
            {
                return string.Format("QChannelConfiguration = {0}, Enabled = {1}, ActivationDateTime = {2}, SamplesNumberPerPage = {3},"
                                    + " ReActivationHours = {4}, NumberOfReadingsBeforeNewLog = {5}, EndRecordedDateTime = {6}",
                                      QChannelConfiguration.Value.ValueToString(),
                                      Enabled.ValueToString(),
                                      ActivationDateTime.ValueToString(),
                                      SamplesNumberPerPage.ValueToString(),
                                      ReActivationHours.ValueToString(),
                                      NumberOfReadingsBeforeNewLog.ValueToString(),
                                      EndRecordedDateTime.ValueToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}