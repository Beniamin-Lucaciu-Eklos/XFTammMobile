using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public class PhysicalChannelInformationPlan
    {
        public PhysicalChannelInformationPlan()
        {
        }

        public PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags content)
        {
            Content = content;
        }

        public PhysicalChannelInformationPlanFlags Content { get; set; }

        public virtual PhysicalChannelBaudRates GetChannelBaudRate(PhysicalChannels channel)
        {
            switch (channel)
            {
                case PhysicalChannels.Channel_1a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_1a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_1a_4800Bps);

                case PhysicalChannels.Channel_1b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_1b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_1b_4800Bps);

                case PhysicalChannels.Channel_2a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_2a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_2a_4800Bps);

                case PhysicalChannels.Channel_2b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_2b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_2b_4800Bps);

                case PhysicalChannels.Channel_3a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_3a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_3a_4800Bps);

                case PhysicalChannels.Channel_3b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_3b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_3b_4800Bps);

                default:
                    throw new ArgumentException("Channel");
            }
        }

        public virtual void SetChannelBaudRate(PhysicalChannels channel, PhysicalChannelBaudRates baudRate)
        {
            switch (channel)
            {
                case PhysicalChannels.Channel_1a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_1a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_1a_4800Bps);
                    break;

                case PhysicalChannels.Channel_1b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_1b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_1b_4800Bps);
                    break;

                case PhysicalChannels.Channel_2a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_2a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_2a_4800Bps);
                    break;

                case PhysicalChannels.Channel_2b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_2b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_2b_4800Bps);
                    break;

                case PhysicalChannels.Channel_3a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_3a_2400Bps, PhysicalChannelInformationPlanFlags.Channel_3a_4800Bps);
                    break;

                case PhysicalChannels.Channel_3b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_3b_2400Bps, PhysicalChannelInformationPlanFlags.Channel_3b_4800Bps);
                    break;

                default:
                    throw new ArgumentException("Channel");
            }
        }

        public static bool CanChannelHaveBaudRate(PhysicalChannels channel, PhysicalChannelBaudRates baudRate)
        {
            switch (baudRate)
            {
                case PhysicalChannelBaudRates.Disabled:
                case PhysicalChannelBaudRates.BaudRate4800:
                    return true;

                case PhysicalChannelBaudRates.BaudRate2400:
                case PhysicalChannelBaudRates.BaudRate2400Or4800:
                    return channel == PhysicalChannels.Channel_2a || channel == PhysicalChannels.Channel_2b;

                default:
                    throw new ArgumentException("Physical Channel Baud Rate");
            }
        }

        private PhysicalChannelBaudRates BaudRateFromContent(PhysicalChannelInformationPlanFlags flag2400Bps, PhysicalChannelInformationPlanFlags flag4800Bps)
        {
            if (Content.HasFlag(flag2400Bps) && Content.HasFlag(flag4800Bps))
                return PhysicalChannelBaudRates.BaudRate2400Or4800;
            else if (Content.HasFlag(flag2400Bps))
                return PhysicalChannelBaudRates.BaudRate2400;
            else if (Content.HasFlag(flag4800Bps))
                return PhysicalChannelBaudRates.BaudRate4800;
            else
                return PhysicalChannelBaudRates.Disabled;
        }

        private void SetContentFlagsByBaudRate(PhysicalChannelBaudRates baudRate, PhysicalChannelInformationPlanFlags flag2400Bps, PhysicalChannelInformationPlanFlags flag4800Bps)
        {
            if (baudRate == PhysicalChannelBaudRates.BaudRate2400)
            {
                SetContentFlag(flag2400Bps, true);
                SetContentFlag(flag4800Bps, false);
            }
            else if (baudRate == PhysicalChannelBaudRates.BaudRate4800)
            {
                SetContentFlag(flag2400Bps, false);
                SetContentFlag(flag4800Bps, true);
            }
            else if (baudRate == PhysicalChannelBaudRates.BaudRate2400Or4800)
            {
                SetContentFlag(flag2400Bps, true);
                SetContentFlag(flag4800Bps, true);
            }
            else
            {
                SetContentFlag(flag2400Bps, false);
                SetContentFlag(flag4800Bps, false);
            }
        }

        private void SetContentFlag(PhysicalChannelInformationPlanFlags flag, bool unsetOrSet)
        {
            if (unsetOrSet)
                Content |= flag;
            else
                Content &= ~flag;
        }

        public string ComputeDescriptiveValue()
        {
            string channelA = string.Format("{0}, {1}, {2}",
                                            GetChannelBaudRate(PhysicalChannels.Channel_1a),
                                            GetChannelBaudRate(PhysicalChannels.Channel_2a),
                                            GetChannelBaudRate(PhysicalChannels.Channel_3a));

            string channelB = string.Format("{0}, {1}, {2}",
                                            GetChannelBaudRate(PhysicalChannels.Channel_1b),
                                            GetChannelBaudRate(PhysicalChannels.Channel_2b),
                                            GetChannelBaudRate(PhysicalChannels.Channel_3b));

            return string.Format("{0},{1}", channelA, channelB);
        }
    }
}
