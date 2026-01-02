using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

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

        public virtual PhysicalChannelBaudRate GetChannelBaudRate(PhysicalChannel channel)
        {
            switch (channel)
            {
                case PhysicalChannel.Channel1a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel1a2400Bps, PhysicalChannelInformationPlanFlags.Channel1a4800Bps);

                case PhysicalChannel.Channel1b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel1b2400Bps, PhysicalChannelInformationPlanFlags.Channel1b4800Bps);

                case PhysicalChannel.Channel2a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel2a2400Bps, PhysicalChannelInformationPlanFlags.Channel2a4800Bps);

                case PhysicalChannel.Channel2b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel2b2400Bps, PhysicalChannelInformationPlanFlags.Channel2b4800Bps);

                case PhysicalChannel.Channel3a:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel3a2400Bps, PhysicalChannelInformationPlanFlags.Channel3a4800Bps);

                case PhysicalChannel.Channel3b:
                    return BaudRateFromContent(PhysicalChannelInformationPlanFlags.Channel3b2400Bps, PhysicalChannelInformationPlanFlags.Channel3b4800Bps);

                default:
                    throw new ArgumentException("Channel");
            }
        }

        public virtual void SetChannelBaudRate(PhysicalChannel channel, PhysicalChannelBaudRate baudRate)
        {
            switch (channel)
            {
                case PhysicalChannel.Channel1a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel1a2400Bps, PhysicalChannelInformationPlanFlags.Channel1a4800Bps);
                    break;

                case PhysicalChannel.Channel1b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel1b2400Bps, PhysicalChannelInformationPlanFlags.Channel1b4800Bps);
                    break;

                case PhysicalChannel.Channel2a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel2a2400Bps, PhysicalChannelInformationPlanFlags.Channel2a4800Bps);
                    break;

                case PhysicalChannel.Channel2b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel2b2400Bps, PhysicalChannelInformationPlanFlags.Channel2b4800Bps);
                    break;

                case PhysicalChannel.Channel3a:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel3a2400Bps, PhysicalChannelInformationPlanFlags.Channel3a4800Bps);
                    break;

                case PhysicalChannel.Channel3b:
                    SetContentFlagsByBaudRate(baudRate, PhysicalChannelInformationPlanFlags.Channel3b2400Bps, PhysicalChannelInformationPlanFlags.Channel3b4800Bps);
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
                    return channel == PhysicalChannel.Channel2a || channel == PhysicalChannel.Channel2b;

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
                                            GetChannelBaudRate(PhysicalChannel.Channel1a),
                                            GetChannelBaudRate(PhysicalChannel.Channel2a),
                                            GetChannelBaudRate(PhysicalChannel.Channel3a));

            string channelB = string.Format("{0}, {1}, {2}",
                                            GetChannelBaudRate(PhysicalChannel.Channel1b),
                                            GetChannelBaudRate(PhysicalChannel.Channel2b),
                                            GetChannelBaudRate(PhysicalChannel.Channel3b));

            return string.Format("{0},{1}", channelA, channelB);
        }
    }
}
