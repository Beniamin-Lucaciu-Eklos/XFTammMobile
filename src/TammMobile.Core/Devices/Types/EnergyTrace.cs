using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices.Types
{
    public class EnergyTrace
    {
        public string timestamp;
        Dictionary<int, EnergyTraceSample> channels;

        public EnergyTrace()
        {
            timestamp = null;
        }

        public EnergyTrace(string timestamp)
        {
            setTimestamp(timestamp);
            channels = new Dictionary<int, EnergyTraceSample>();
        }

        public string getTimestamp()
        {
            return timestamp;
        }

        public Dictionary<int, EnergyTraceSample> getChannels()
        {
            return channels;
        }

        public void setTimestamp(string timestamp)
        {
            this.timestamp = timestamp;
        }

        public void addLog(int channel, EnergyTraceSample data)
        {
            channels.Add(channel, data);
        }

        public string toString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(String.Format("EnergyTrace : timestamp=%s ", timestamp));

                if (channels is not null)
                {
                    foreach (KeyValuePair<int, EnergyTraceSample> channel in channels)
                    {
                        sb.Append(String.Format(" , key=%s; value=%s", channel.Key, channel.Value));
                    }
                }

                return sb.ToString();

            }
            catch (Exception)
            {
                //intentionally not rethrown
                return this.GetType().Name + " ToString FAILED";
            }
        }
    }
}
