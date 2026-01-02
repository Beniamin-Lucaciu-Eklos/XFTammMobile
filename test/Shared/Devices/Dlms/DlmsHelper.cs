using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms;
using Tsm.Dlms.Type;

namespace TammMobile.Tests.Core.Devices.Dlms
{
    public static class DlmsHelper
    {
        public static readonly DlmsAttributeDescriptor LdnAttribute = new DlmsAttributeDescriptor(1, 2, 0, 0, 42, 0, 0, 255);
        public static readonly DlmsAttributeDescriptor IMFrameCounterAttribute = new DlmsAttributeDescriptor(1, 2, 0, 0, 43, 1, 3, 255);
        public static readonly DlmsAttributeDescriptor MGFrameCounterAttribute = new DlmsAttributeDescriptor(1, 2, 0, 1, 43, 1, 1, 255);
        public static readonly DlmsAttributeDescriptor ClockAttribute = new DlmsAttributeDescriptor(8, 2, 0, 0, 1, 0, 0, 255);
        public static readonly DlmsAttributeDescriptor PdrAttribute = new DlmsAttributeDescriptor(1, 2, 0, 0, 96, 1, 10, 255);
        
        public static async Task<DlmsInfo> ReadInfoAsync(DlmsChannel channel, CancellationToken cancellationToken)
        {
            var info = new DlmsInfo();

            info.Ldn = await ReadLdnAsync(channel, cancellationToken).ConfigureAwait(false);
            info.ImFrameCounter = await ReadImFrameCounterAsync(channel, cancellationToken).ConfigureAwait(false);
            info.MgFrameCounter = await ReadMgFrameCounterAsync(channel, cancellationToken).ConfigureAwait(false);
            info.Pdr = await ReadPdrAsync(channel, cancellationToken).ConfigureAwait(false);
            return info;
        }

        public static async Task<string> ReadLdnAsync(DlmsChannel channel, CancellationToken cancellationToken)
        {
            DlmsData ldn = await channel.GetAsync(LdnAttribute, cancellationToken).ConfigureAwait(false);
            string ldnValue;
            if (ldn is DlmsVisibleString ldnText)
            {
                ldnValue = ldnText.Value;
            }
            else
            {
                ldnValue = Encoding.ASCII.GetString((byte[])ldn.Value);
            }

            return ldnValue;
        }

        public static async Task<uint> ReadImFrameCounterAsync(DlmsChannel channel, CancellationToken cancellationToken)
        {
            DlmsData frameCounter = await channel.GetAsync(IMFrameCounterAttribute, cancellationToken).ConfigureAwait(false);
            uint frameCounterValue = (uint)frameCounter.Value;
            return frameCounterValue;
        }

        public static async Task<uint> ReadMgFrameCounterAsync(DlmsChannel channel, CancellationToken cancellationToken)
        {
            DlmsData frameCounter = await channel.GetAsync(MGFrameCounterAttribute, cancellationToken).ConfigureAwait(false);
            uint frameCounterValue = (uint)frameCounter.Value;
            return frameCounterValue;
        }

        public static async Task<string> ReadPdrAsync(DlmsChannel channel, CancellationToken cancellationToken)
        {
            DlmsData pdr = await channel.GetAsync(PdrAttribute, cancellationToken).ConfigureAwait(false);

            string pdrValue;

            if (pdr.Value is byte[])
                pdrValue = ((byte[])pdr.Value).ToASCIIDecodedStringEmptyIfNull();
            else
                pdrValue = (string)pdr.Value;

            return pdrValue;
        }
    }
}
