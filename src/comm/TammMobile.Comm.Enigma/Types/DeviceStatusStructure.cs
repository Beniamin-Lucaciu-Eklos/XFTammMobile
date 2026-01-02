using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.TShield.DataType;

namespace TammMobile.Comm.Enigma.Types
{
    public class DeviceStatusStructure : IEnigmaStructure<DeviceStatusStructure>
    {
        public readonly QualifiedByteArray QDateTime = new QualifiedByteArray(14);
        public float? LastReadingOnChannel1 { get; private set; }
        public float? LastReadingOnChannel2 { get; private set; }
        public float? LastReadingOnChannel3 { get; private set; }
        public float? LastReadingOnChannel4 { get; private set; }
        public float? LastReadingOnChannel5 { get; private set; }
        public float? LastReadingOnChannel6 { get; private set; }
        public float? LastReadingOnChannel7 { get; private set; }
        public float? LastReadingOnChannel8 { get; private set; }
        public float? LastReadingOnChannel9 { get; private set; }
        public float? LastReadingOnChannel10 { get; private set; }
        public float? LastReadingOnChannel11 { get; private set; }
        public float? LastReadingOnChannel12 { get; private set; }
        public readonly QualifiedByteArray QModemStatus = new QualifiedByteArray(11);
        private const int UnusedDataLengthWithoutQualifier = 6 - 1;
        public readonly QualifiedByteArray QUnused = new QualifiedByteArray(UnusedDataLengthWithoutQualifier);

        public void ReadFrom(Stream src)
        {
            try
            {
                QDateTime.ReadFrom(src);
                ReadChannelsFrom(src);
                QModemStatus.ReadFrom(src);
                QUnused.ReadFrom(src);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private void ReadChannelsFrom(Stream src)
        {
            int qualifier = src.ReadByte();

            LastReadingOnChannel1 = DecodeChannelValue(src);
            LastReadingOnChannel2 = DecodeChannelValue(src);
            LastReadingOnChannel3 = DecodeChannelValue(src);
            LastReadingOnChannel4 = DecodeChannelValue(src);
            LastReadingOnChannel5 = DecodeChannelValue(src);
            LastReadingOnChannel6 = DecodeChannelValue(src);
            LastReadingOnChannel7 = DecodeChannelValue(src);
            LastReadingOnChannel8 = DecodeChannelValue(src);
            LastReadingOnChannel9 = DecodeChannelValue(src);
            LastReadingOnChannel10 = DecodeChannelValue(src);
            LastReadingOnChannel11 = DecodeChannelValue(src);
            LastReadingOnChannel12 = DecodeChannelValue(src);
        }

        private float? DecodeChannelValue(Stream src)
        {
            float? channelValue = null;

            //byte[] byValue = src.ReadBytes(2);

            //if (byValue[0] == 0xFF && byValue[1] == 0xFF)
            //    channelValue = null;
            //else
            //    using (Stream dsValue = new MemoryStream(byValue))
            //        channelValue = dsValue.ReadBEMiniFloat();

            return channelValue;
        }

        public void WriteTo(Stream dst)
        {
            try
            {
                throw new InvalidOperationException();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(DeviceStatusStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(DeviceStatusStructure other, bool modifiedOnly)
        {
            QDateTime.GetValuesFrom(other.QDateTime, modifiedOnly);

            LastReadingOnChannel1 = other.LastReadingOnChannel1;
            LastReadingOnChannel2 = other.LastReadingOnChannel2;
            LastReadingOnChannel3 = other.LastReadingOnChannel3;
            LastReadingOnChannel4 = other.LastReadingOnChannel4;
            LastReadingOnChannel5 = other.LastReadingOnChannel5;
            LastReadingOnChannel6 = other.LastReadingOnChannel6;
            LastReadingOnChannel7 = other.LastReadingOnChannel7;
            LastReadingOnChannel8 = other.LastReadingOnChannel8;
            LastReadingOnChannel9 = other.LastReadingOnChannel9;
            LastReadingOnChannel10 = other.LastReadingOnChannel10;
            LastReadingOnChannel11 = other.LastReadingOnChannel11;
            LastReadingOnChannel12 = other.LastReadingOnChannel12;

            QModemStatus.GetValuesFrom(other.QModemStatus, modifiedOnly);
            QUnused.GetValuesFrom(other.QUnused, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("QDateTime = {0}", QDateTime.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel1 = {0}", LastReadingOnChannel1)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel2 = {0}", LastReadingOnChannel2)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel3 = {0}", LastReadingOnChannel3)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel4 = {0}", LastReadingOnChannel4)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel5 = {0}", LastReadingOnChannel5)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel6 = {0}", LastReadingOnChannel6)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel7 = {0}", LastReadingOnChannel7)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel8 = {0}", LastReadingOnChannel8)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel9 = {0}", LastReadingOnChannel9)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel10 = {0}", LastReadingOnChannel10)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel11 = {0}", LastReadingOnChannel11)
                  .Append(", ")
                  .AppendFormat("LastReadingOnChannel12 = {0}", LastReadingOnChannel12)
                  .Append(", ")
                  .AppendFormat("ModemStatus = {0}", QModemStatus.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("Unused = {0}", QUnused.Value.ValueToString());

                return sb.ToString();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}