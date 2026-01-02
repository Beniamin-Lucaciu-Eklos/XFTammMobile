using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Protocols.Abstractions.MeterBus.Water;
using Terranova.Tamm.Protocols.MeterBus.Water;
using Tsm.Oms;

namespace TammMobile.Comm.Oms
{
    public class OmsFrameSimulator : IOmsChannel, IOmsParser, IDisposable
    {
        private byte[] _rawFrame1 = "4E4409078049410510077A5610400552B323EFB32F2762B779362DBCF5A4049DB67577A82794659498714E80A98294318F91616153CE8AEEC37940E322F7C2B6CF1D6F5A78C4C6C3C375883EF6300D".ParseHexStringAsByteArray();
        private byte[] _rawFrame2 = "3E44A511830140017B077ABF2B3005BAF052A84C76AEEE196DD679E4A6ECE539D7EB4AD36CF3CC1C5CD2B010C918F947D111124A93690A9DCADF78916135B7".ParseHexStringAsByteArray();
        private byte[] _rawFrame3 = "1E44AE4C3466692068077A6B301005E9B5D9674FD981C38835806506F5FB29".ParseHexStringAsByteArray();

        private byte[] _clearFrame1 = "4E4409078049410510077A561040052F2F046D150DA32604131400000004933C00000000023B00000259F0D8446D0000A12644131400000044933C0000000001FD74622F2F2F2F2F2F2F2F2F2F2F2F".ParseHexStringAsByteArray();
        private byte[] _clearFrame2 = "3E44A511830140017B077ABF2B30052F2F0413D90300000FA5110100010100000000000031A11BBF250000000000000000000000000E0000003500FB008E01".ParseHexStringAsByteArray();
        private byte[] _clearFrame3 = "1E44AE4C3466692068077A6B3010052F2F04130DDF0300023B00002F2F2F2F".ParseHexStringAsByteArray();

        private static readonly Dictionary<string, string> _deviceSecurityKeys = new Dictionary<string, string>()
        {
            { "AXIR071005414980", "AACA24104A4E2582C704B8DE09FF6010"},
            { "SENR076820696634", "69AC01B2ACA82FC320AD77587A47B795"},
            { "DMER077B01400183", "768D328F2C658EBDE4666BB8BB7C69F7"},
            { "DMER077;01400183", "768D328F2C658EBDE4666BB8BB7C69F7"}
         };

        public IEnumerable<KeyValuePair<string, string>> DeviceSecurityKeys;

        private static System.Timers.Timer publishTimer;
        private int counter;
        private CancellationTokenSource _tokenSource;
        private Channel<byte[]> _channel;

        public OmsFrameSimulator()
        {
            _channel = Channel.CreateUnbounded<byte[]>();
            publishTimer = new System.Timers.Timer(5000);
            publishTimer.Elapsed += PublishTimer_Elapsed;
            publishTimer.AutoReset = true;
            publishTimer.Enabled = true;
            _tokenSource = new CancellationTokenSource();
        }

        private async void PublishTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (counter % 3 == 0)
                await _channel.Writer.WriteAsync(_rawFrame1, _tokenSource.Token).ConfigureAwait(false);
            else if (counter % 3 == 1)
                await _channel.Writer.WriteAsync(_rawFrame2, _tokenSource.Token).ConfigureAwait(false);
            else
                await _channel.Writer.WriteAsync(_rawFrame3, _tokenSource.Token).ConfigureAwait(false);
            counter++;
        }

        public ChannelReader<byte[]> Reader => _channel?.Reader;

        public byte[] Decrypt(byte[] rawFrame, string key)
        {
            if (rawFrame.AreEqual(_rawFrame1))
                return _clearFrame1;
            else if (rawFrame.AreEqual(_rawFrame2))
                return _clearFrame2;
            else if (rawFrame.AreEqual(_rawFrame3))
                return _clearFrame3;
            return null;
        }

        public WaterMeterBusData GetWaterData(string serialNumber, DateTime? receivedTimestamp, byte[] clearOmsFrame)
        {
            if (clearOmsFrame.AreEqual(_clearFrame1))
            {
                return new WaterMeterBusData()
                {
                    Totalizer = 0.02F,
                    DeviceSerialNumber = serialNumber,
                    ReceivedTimestamp = receivedTimestamp,
                    Timestamp = DateTime.Parse("2021-07-20 11:57:33")
                };
            }
            else if (clearOmsFrame.AreEqual(_clearFrame2))
            {
                return new WaterMeterBusData()
                {
                    Totalizer = 0.985F,
                    DeviceSerialNumber = serialNumber,
                    ReceivedTimestamp = receivedTimestamp,
                    Timestamp = DateTime.Parse("2021-07-20 11:57:45"),
                };
            }
            else if (clearOmsFrame.AreEqual(_clearFrame3))
            {
                return new WaterMeterBusData()
                {
                    Totalizer = 253.709F,
                    DeviceSerialNumber = serialNumber,
                    ReceivedTimestamp = receivedTimestamp,
                    Timestamp = DateTime.Parse("2021-07-20 11:58:00")
                };
            }
            return null;
        }

        public OmsData ExtractOmsInfo(byte[] rawOmsFrame)
        {;
            var clearFrame = Decrypt(rawOmsFrame,null);
            if (rawOmsFrame.AreEqual(_rawFrame1))
            {
                return new OmsData
                {
                    Ldn = "AXIR071005414980",
                    OmsFrame=clearFrame,
                    IsClearFrame = true,
                };
            }
            else if (rawOmsFrame.AreEqual(_rawFrame2))
            {
                return new OmsData
                {
                    Ldn = "DMER077B01400183",
                    OmsFrame = clearFrame,
                    IsClearFrame = true,
                };
            }
            else if (rawOmsFrame.AreEqual(_rawFrame3))
            {
                return new OmsData
                {
                    Ldn = "SENR076820696634",
                    OmsFrame = clearFrame,
                    IsClearFrame = true,
                };
            }
            return null;
        }

        public MbusFrameData ExtractDataFromDecryptedFrame(byte[] clearOmsFrame)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    publishTimer.Enabled = false;
                    publishTimer.Dispose();
                    _tokenSource.Cancel();
                    _tokenSource.Dispose();
                    _channel?.Writer.Complete();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}
