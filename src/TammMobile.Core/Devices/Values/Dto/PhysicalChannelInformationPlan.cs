using System;

namespace TammMobile.Core.Devices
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

        public virtual PhysicalChannelBaudRate GetChannelBaudRate(PhysicalChannel channel)
        {
            switch (channel)
            {
                case PhysicalChannel.Channel_1a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_1a2400Bps, PhysicalChannelInformationPlanFlags.Channel_1a4800Bps);

                case PhysicalChannel.Channel_1b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_1b2400Bps, PhysicalChannelInformationPlanFlags.Channel_1b4800Bps);

                case PhysicalChannel.Channel_2a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_2a2400Bps, PhysicalChannelInformationPlanFlags.Channel_2a4800Bps);

                case PhysicalChannel.Channel_2b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_2b2400Bps, PhysicalChannelInformationPlanFlags.Channel_2b4800Bps);

                case PhysicalChannel.Channel_3a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_3a2400Bps, PhysicalChannelInformationPlanFlags.Channel_3a4800Bps);

                case PhysicalChannel.Channel_3b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel_3b2400Bps, PhysicalChannelInformationPlanFlags.Channel_3b4800Bps);

                default:
                    throw new ArgumentException("Channel");
            }
        }

        public virtual void SetChannelBaudRate(PhysicalChannel channel, PhysicalChannelBaudRate baudRate)
        {
            switch (channel)
            {
                case PhysicalChannel.Channel_1a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_1a2400Bps, PhysicalChannelInformationPlanFlags.Channel_1a4800Bps);
                    break;

                case PhysicalChannel.Channel_1b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_1b2400Bps, PhysicalChannelInformationPlanFlags.Channel_1b4800Bps);
                    break;

                case PhysicalChannel.Channel_2a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_2a2400Bps, PhysicalChannelInformationPlanFlags.Channel_2a4800Bps);
                    break;

                case PhysicalChannel.Channel_2b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_2b2400Bps, PhysicalChannelInformationPlanFlags.Channel_2b4800Bps);
                    break;

                case PhysicalChannel.Channel_3a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_3a2400Bps, PhysicalChannelInformationPlanFlags.Channel_3a4800Bps);
                    break;

                case PhysicalChannel.Channel_3b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel_3b2400Bps, PhysicalChannelInformationPlanFlags.Channel_3b4800Bps);
                    break;

                default:
                    throw new ArgumentException("Channel");
            }
        }

        public static bool CanChannelHaveBaudRate(PhysicalChannel channel, PhysicalChannelBaudRate baudRate)
        {
            switch (baudRate)
            {
                case PhysicalChannelBaudRate.Disabled:
                case PhysicalChannelBaudRate.BaudRate4800:
                    return true;

                case PhysicalChannelBaudRate.BaudRate2400:
                case PhysicalChannelBaudRate.BaudRate2400Or4800:
                    return channel == PhysicalChannel.Channel_2a || channel == PhysicalChannel.Channel_2b;

                default:
                    throw new ArgumentException("Physical Channel Baud Rate");
            }
        }

        private PhysicalChannelBaudRate BaudRateFromContent(PhysicalChannelInformationPlanFlags flag2400Bps, PhysicalChannelInformationPlanFlags flag4800Bps)
        {
            if (Content.HasFlag(flag2400Bps) && Content.HasFlag(flag4800Bps))
                return PhysicalChannelBaudRate.BaudRate2400Or4800;
            else if (Content.HasFlag(flag2400Bps))
                return PhysicalChannelBaudRate.BaudRate2400;
            else if (Content.HasFlag(flag4800Bps))
                return PhysicalChannelBaudRate.BaudRate4800;
            else
                return PhysicalChannelBaudRate.Disabled;
        }

        private void SetContentFlagsByBaudRate(PhysicalChannelBaudRate baudRate, PhysicalChannelInformationPlanFlags flag2400Bps, PhysicalChannelInformationPlanFlags flag4800Bps)
        {
            if (baudRate == PhysicalChannelBaudRate.BaudRate2400)
            {
                SetContentFlag(flag2400Bps, true);
                SetContentFlag(flag4800Bps, false);
            }
            else if (baudRate == PhysicalChannelBaudRate.BaudRate4800)
            {
                SetContentFlag(flag2400Bps, false);
                SetContentFlag(flag4800Bps, true);
            }
            else if (baudRate == PhysicalChannelBaudRate.BaudRate2400Or4800)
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
                                            GetChannelBaudRate(PhysicalChannel.Channel_1a),
                                            GetChannelBaudRate(PhysicalChannel.Channel_2a),
                                            GetChannelBaudRate(PhysicalChannel.Channel_3a));

            string channelB = string.Format("{0}, {1}, {2}",
                                            GetChannelBaudRate(PhysicalChannel.Channel_1b),
                                            GetChannelBaudRate(PhysicalChannel.Channel_2b),
                                            GetChannelBaudRate(PhysicalChannel.Channel_3b));

            return string.Format("{0},{1}", channelA, channelB);
        }
    }
}
