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
    public class ChannelConfigurationStructure : IEnigmaStructure<ChannelConfigurationStructure>
    {
        private const int ExtraInformations1Length = 5;
        public byte[] ExtraInformations1 { get; private set; }
        public readonly QualifiedByteArray QChannelConfiguration = new QualifiedByteArray(21);
        public readonly QualifiedByte QChannelAdcGain = new QualifiedByte();
        private const int ExtraInformations2Length = 2;
        public byte[] ExtraInformations2 { get; private set; }

        public ChannelConfigurationStructure()
        {
            ExtraInformations1 = new byte[ExtraInformations1Length];
            ExtraInformations2 = new byte[ExtraInformations2Length];
        }

        public void ReadFrom(Stream src)
        {
            try
            {
                // ExtraInformations1 = src.ReadBytes(ExtraInformations1Length);
                QChannelConfiguration.ReadFrom(src);
                QChannelAdcGain.ReadFrom(src);
                // ExtraInformations2 = src.ReadBytes(ExtraInformations2Length);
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
                //    dst.WriteBytes(ExtraInformations1, ExtraInformations1Length);
                QChannelConfiguration.WriteTo(dst);
                QChannelAdcGain.WriteTo(dst);
                //  dst.WriteBytes(ExtraInformations2, ExtraInformations2Length);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(ChannelConfigurationStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(ChannelConfigurationStructure other, bool modifiedOnly)
        {
            ExtraInformations1 = new List<byte>(other.ExtraInformations1).ToArray();
            QChannelConfiguration.GetValuesFrom(other.QChannelConfiguration, modifiedOnly);
            QChannelAdcGain.GetValuesFrom(other.QChannelAdcGain, modifiedOnly);
            ExtraInformations2 = new List<byte>(other.ExtraInformations2).ToArray();
        }

        public override string ToString()
        {
            try
            {
                return string.Format("ExtraInformations1 = {0}, ChannelConfiguration = {1}, ChannelAdcGain = {2}, ExtraInformations2 = {3}",
                                        ExtraInformations1.ValueToString(),
                                        QChannelConfiguration.Value.ValueToString(),
                                        QChannelAdcGain.Value.ValueToString(),
                                        ExtraInformations2.ValueToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}