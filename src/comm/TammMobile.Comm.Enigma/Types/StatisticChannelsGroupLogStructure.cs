using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Types
{
    public class StatisticChannelsGroupLogStructure : IEnigmaStructure<StatisticChannelsGroupLogStructure>
    {
        public StatisticChannelLogStructure SECLChannel1 { get; private set; }
        public StatisticChannelLogStructure SECLChannel2 { get; private set; }
        public StatisticChannelLogStructure SECLChannel3 { get; private set; }
        public StatisticChannelLogStructure SECLChannel4 { get; private set; }

        public StatisticChannelsGroupLogStructure()
        {
            SECLChannel1 = new StatisticChannelLogStructure();
            SECLChannel2 = new StatisticChannelLogStructure();
            SECLChannel3 = new StatisticChannelLogStructure();
            SECLChannel4 = new StatisticChannelLogStructure();
        }

        public void GetValuesFrom(StatisticChannelsGroupLogStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(StatisticChannelsGroupLogStructure other, bool modifiedOnly)
        {
            SECLChannel1.GetValuesFrom(other.SECLChannel1, modifiedOnly);
            SECLChannel2.GetValuesFrom(other.SECLChannel2, modifiedOnly);
            SECLChannel3.GetValuesFrom(other.SECLChannel3, modifiedOnly);
            SECLChannel4.GetValuesFrom(other.SECLChannel4, modifiedOnly);
        }

        public void ReadFrom(Stream src)
        {
            try
            {
                SECLChannel1.ReadFrom(src);
                SECLChannel2.ReadFrom(src);
                SECLChannel3.ReadFrom(src);
                SECLChannel4.ReadFrom(src);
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
                SECLChannel1.WriteTo(dst);
                SECLChannel2.WriteTo(dst);
                SECLChannel3.WriteTo(dst);
                SECLChannel4.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public override string ToString()
        {
            try
            {
                return string.Format("Channel1 = {0}, Channel2 = {1}, Channel3 = {2}, Channel4 = {3}",
                                      SECLChannel1.ToString(),
                                      SECLChannel2.ToString(),
                                      SECLChannel3.ToString(),
                                      SECLChannel4.ToString());
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}